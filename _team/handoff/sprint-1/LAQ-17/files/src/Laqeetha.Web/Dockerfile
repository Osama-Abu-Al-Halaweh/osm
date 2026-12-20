# Development image of the Laqeetha web application (used by docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /src

# Restore packages first, so this layer is cached while only the code changes.
COPY Laqeetha.Web.csproj ./
RUN dotnet restore

# Copy the code and publish it to /app.
COPY . ./
RUN dotnet publish --no-restore -c Debug -o /app

WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Laqeetha.Web.dll"]
