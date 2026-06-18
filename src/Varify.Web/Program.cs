using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Varify.Application.Validators.Auth;
using Varify.Infrastructure;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Seed;
using Varify.Web.Middlewares;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting ZINK Futbol Web application.");

    var builder = WebApplication.CreateBuilder(args);

    ConfigureRenderPort(builder);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext();
    });

    builder.Services
        .AddControllersWithViews()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

    builder.Services.AddFluentValidationAutoValidation();

    builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();

    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto;

        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    });

    builder.Services.AddInfrastructureServices(builder.Configuration);

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var serviceProvider = scope.ServiceProvider;

        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var dbContext = serviceProvider.GetRequiredService<VarifyDbContext>();

        if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            await dbContext.Database.MigrateAsync();
        }

        await IdentitySeeder.SeedAsync(
            userManager,
            roleManager,
            app.Configuration);

        await FootballDataSeeder.SeedAsync(dbContext);
    }

    app.UseGlobalExceptionHandling();

    app.UseForwardedHeaders();

    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseRouting();

    app.UseJwtCookieAuthentication();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "ZINK Futbol Web application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}

static void ConfigureRenderPort(WebApplicationBuilder builder)
{
    var port = Environment.GetEnvironmentVariable("PORT");
    var urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");

    if (!string.IsNullOrWhiteSpace(port) &&
        string.IsNullOrWhiteSpace(urls))
    {
        builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
    }
}
