# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Copy solution/project files and restore dependencies
COPY *.slnx .
COPY src/Varify.Domain/Varify.Domain.csproj src/Varify.Domain/
COPY src/Varify.Application/Varify.Application.csproj src/Varify.Application/
COPY src/Varify.Infrastructure/Varify.Infrastructure.csproj src/Varify.Infrastructure/
COPY src/Varify.Web/Varify.Web.csproj src/Varify.Web/

# Restore dependencies
RUN dotnet restore src/Varify.Web/Varify.Web.csproj

# Copy remaining source code and publish
COPY . .
RUN dotnet publish src/Varify.Web/Varify.Web.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=build /source/services/scout-api /app/scout-api-bundle

# Expose port (Render will override via PORT env var, but this is a fallback / metadata)
EXPOSE 8080

ENTRYPOINT ["dotnet", "Varify.Web.dll"]
