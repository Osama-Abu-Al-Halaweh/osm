# Image of the Laqeetha web application (multi-stage build). The same image runs locally
# (docker-compose.yml, Development) and in production. Passwords and connection strings are never
# stored in the image: they come from environment variables when the container starts.

# Stage 1 "build": the full .NET SDK restores the packages and publishes the application in Release.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore packages first, so this layer is cached while only the code changes.
COPY Laqeetha.Web.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish --no-restore -c Release -o /app

# Stage 2 "final": only the ASP.NET Core runtime and the published files. No SDK and no source code.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Run as the non-root user that the .NET image already contains.
USER $APP_UID

ENTRYPOINT ["dotnet", "Laqeetha.Web.dll"]
