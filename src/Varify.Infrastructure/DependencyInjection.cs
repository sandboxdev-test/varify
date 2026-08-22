using System.Text;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Varify.Application.Abstractions.Services;
using Varify.Infrastructure.Authentication;
using Varify.Infrastructure.Email;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.FileStorage;
using Varify.Infrastructure.Integrations.Scout;
using Varify.Infrastructure.Integrations.SportApi7;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Push;
using Varify.Infrastructure.Services;

namespace Varify.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = GetDatabaseConnectionString(configuration);

        services.AddDbContext<VarifyDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null);
                });
        });

        services.AddMemoryCache();

        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddEntityFrameworkStores<VarifyDbContext>()
            .AddDefaultTokenProviders();

        var jwtOptions = GetJwtOptions(configuration);

        services.Configure<JwtOptions>(options =>
        {
            options.Issuer = jwtOptions.Issuer;
            options.Audience = jwtOptions.Audience;
            options.SecretKey = jwtOptions.SecretKey;
            options.ExpirationMinutes = jwtOptions.ExpirationMinutes;
        });

        var googleAuthOptions = configuration.GetSection("Authentication:Google").Get<GoogleAuthOptions>() ?? new GoogleAuthOptions();

        services.Configure<GoogleAuthOptions>(options =>
        {
            options.ClientId = googleAuthOptions.ClientId;
            options.ClientSecret = googleAuthOptions.ClientSecret;
        });

        var authenticationBuilder = services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var secretKeyBytes = Encoding.UTF8.GetBytes(jwtOptions.SecretKey);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secretKeyBytes),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        if (googleAuthOptions.IsConfigured)
        {
            authenticationBuilder
                .AddGoogle(options =>
                {
                    options.ClientId = googleAuthOptions.ClientId;
                    options.ClientSecret = googleAuthOptions.ClientSecret;
                    options.SignInScheme = IdentityConstants.ExternalScheme;
                    options.CallbackPath = "/signin-google";
                });
        }

        var smtpOptions = configuration.GetSection("Smtp").Get<SmtpOptions>() ?? new SmtpOptions();

        services.Configure<SmtpOptions>(options =>
        {
            options.Host = smtpOptions.Host;
            options.Port = smtpOptions.Port;
            options.EnableStartTls = smtpOptions.EnableStartTls;
            options.User = smtpOptions.User;
            options.Password = smtpOptions.Password;
            options.FromAddress = smtpOptions.FromAddress;
            options.FromName = smtpOptions.FromName;
            options.PublicBaseUrl = smtpOptions.PublicBaseUrl;
        });

        services.AddScoped<IEmailSender, MailKitEmailSender>();

        services.AddScoped<JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<ILeagueService, LeagueService>();
        services.AddScoped<ISeasonService, SeasonService>();
        services.AddScoped<IMatchService, MatchService>();
        services.AddScoped<IMatchOfficialService, MatchOfficialService>();
        services.AddScoped<IVoteService, VoteService>();
        services.AddScoped<ICommentService, CommentService>();
        services.Configure<FileUploadOptions>(options =>
        {
            options.RootPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot");
        });

        var r2Options = configuration.GetSection("R2").Get<R2Options>() ?? new R2Options();

        services.Configure<R2Options>(options =>
        {
            options.AccountId = r2Options.AccountId;
            options.AccessKeyId = r2Options.AccessKeyId;
            options.SecretAccessKey = r2Options.SecretAccessKey;
            options.BucketName = r2Options.BucketName;
            options.PublicBaseUrl = r2Options.PublicBaseUrl;
        });

        if (r2Options.IsConfigured)
        {
            services.AddScoped<IFileStorageService, R2FileStorageService>();
        }
        else
        {
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
        }

        services.AddScoped<IMediaService, MediaService>();
        services.AddScoped<IMatchIncidentService, MatchIncidentService>();
        services.AddScoped<IHomeFeedService, HomeFeedService>();
        services.AddScoped<IStatsService, StatsService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IUserAdminService, UserAdminService>();

        var vapidOptions = configuration.GetSection("Vapid").Get<VapidOptions>() ?? new VapidOptions();

        services.Configure<VapidOptions>(options =>
        {
            options.PublicKey = vapidOptions.PublicKey;
            options.PrivateKey = vapidOptions.PrivateKey;
            options.Subject = vapidOptions.Subject;
        });

        services.AddScoped<IPushNotificationService, PushNotificationService>();

        var sportApi7Options = configuration.GetSection("SportApi7").Get<SportApi7Options>() ?? new SportApi7Options();

        services.Configure<SportApi7Options>(options =>
        {
            options.ApiKey = sportApi7Options.ApiKey;
            options.Host = sportApi7Options.Host;
            options.BaseUrl = sportApi7Options.BaseUrl;
            options.SuperLigTournamentId = sportApi7Options.SuperLigTournamentId;
        });

        services.AddScoped<ISportApiUsageService, SportApiUsageService>();

        services.AddHttpClient<ISportApi7Client, SportApi7Client>(client =>
        {
            client.BaseAddress = new Uri(sportApi7Options.BaseUrl);

            if (!string.IsNullOrWhiteSpace(sportApi7Options.ApiKey))
            {
                client.DefaultRequestHeaders.Add("X-RapidAPI-Key", sportApi7Options.ApiKey);
            }

            if (!string.IsNullOrWhiteSpace(sportApi7Options.Host))
            {
                client.DefaultRequestHeaders.Add("X-RapidAPI-Host", sportApi7Options.Host);
            }
        });

        services.AddScoped<IFixtureImportService, FixtureImportService>();
        services.AddScoped<IStandingsService, StandingsService>();

        var scoutApiOptions = configuration.GetSection("Scout").Get<ScoutApiOptions>() ?? new ScoutApiOptions();

        services.Configure<ScoutApiOptions>(options =>
        {
            options.ApiBaseUrl = scoutApiOptions.ApiBaseUrl;
            options.ApiKey = scoutApiOptions.ApiKey;
            options.DesktopAppUrl = scoutApiOptions.DesktopAppUrl;
        });

        services.AddHttpClient<IScoutApiClient, ScoutApiClient>(client =>
        {
            if (!string.IsNullOrWhiteSpace(scoutApiOptions.ApiBaseUrl))
            {
                client.BaseAddress = new Uri(scoutApiOptions.ApiBaseUrl);
            }

            if (!string.IsNullOrWhiteSpace(scoutApiOptions.ApiKey))
            {
                client.DefaultRequestHeaders.Add("X-Api-Key", scoutApiOptions.ApiKey);
            }

            client.Timeout = TimeSpan.FromSeconds(90);
        });

        services.AddScoped<IScoutService, ScoutService>();

        return services;
    }

    private static string GetDatabaseConnectionString(IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"];

        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            return ConvertDatabaseUrlToConnectionString(databaseUrl);
        }

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is missing. Set DATABASE_URL or ConnectionStrings:DefaultConnection.");
        }

        return connectionString;
    }

    private static string ConvertDatabaseUrlToConnectionString(string databaseUrl)
    {
        if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException("DATABASE_URL is not a valid absolute URL.");
        }

        if (!string.Equals(uri.Scheme, "postgres", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(uri.Scheme, "postgresql", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("DATABASE_URL must use the postgres or postgresql scheme.");
        }

        var userInfoParts = uri.UserInfo.Split(':', 2);

        if (userInfoParts.Length != 2)
        {
            throw new InvalidOperationException("DATABASE_URL must include username and password.");
        }

        var databaseName = uri.AbsolutePath.TrimStart('/');

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("DATABASE_URL must include a database name.");
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(databaseName),
            Username = Uri.UnescapeDataString(userInfoParts[0]),
            Password = Uri.UnescapeDataString(userInfoParts[1]),
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }

    private static JwtOptions GetJwtOptions(IConfiguration configuration)
    {
        var jwtOptions = configuration
            .GetSection("Jwt")
            .Get<JwtOptions>() ?? new JwtOptions();

        jwtOptions.SecretKey =
            configuration["JWT_SECRET"] ??
            jwtOptions.SecretKey;

        jwtOptions.Issuer =
            configuration["JWT_ISSUER"] ??
            jwtOptions.Issuer;

        jwtOptions.Audience =
            configuration["JWT_AUDIENCE"] ??
            jwtOptions.Audience;

        var expirationMinutes =
            configuration["JWT_EXPIRATION_MINUTES"] ??
            configuration["Jwt:ExpiresInMinutes"];

        if (int.TryParse(expirationMinutes, out var parsedExpirationMinutes))
        {
            jwtOptions.ExpirationMinutes = parsedExpirationMinutes;
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
        {
            throw new InvalidOperationException("Jwt SecretKey is missing. Set JWT_SECRET or Jwt:SecretKey.");
        }

        if (jwtOptions.SecretKey.Length < 32)
        {
            throw new InvalidOperationException("Jwt SecretKey must be at least 32 characters long.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
        {
            throw new InvalidOperationException("Jwt Issuer is missing. Set JWT_ISSUER or Jwt:Issuer.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            throw new InvalidOperationException("Jwt Audience is missing. Set JWT_AUDIENCE or Jwt:Audience.");
        }

        if (jwtOptions.ExpirationMinutes <= 0)
        {
            jwtOptions.ExpirationMinutes = 120;
        }

        return jwtOptions;
    }
}
