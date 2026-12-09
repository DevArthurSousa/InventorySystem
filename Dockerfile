FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY InventorySystem.sln .
COPY src/ src/
RUN dotnet restore InventorySystem.sln
RUN dotnet build InventorySystem.sln -c Release --no-restore

FROM build AS migrations
COPY .config/ .config/
RUN dotnet tool restore
ENTRYPOINT ["dotnet", "ef", "database", "update", "--no-build", "--configuration", "Release", "--project", "src/InventorySystem.Infrastructure", "--startup-project", "src/InventorySystem.Web"]

FROM build AS publish
RUN dotnet publish src/InventorySystem.Web -c Release --no-build -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS web
WORKDIR /app
COPY --from=publish /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "InventorySystem.Web.dll"]
