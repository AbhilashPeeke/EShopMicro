# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file first so the restore step is cached
COPY src/EShop.Contracts/EShop.Contracts.csproj src/EShop.Contracts/
COPY src/Catalog.API/Catalog.API.csproj src/Catalog.API/
RUN dotnet restore src/Catalog.API/Catalog.API.csproj

# Copy the rest and publish
COPY src/EShop.Contracts/ src/EShop.Contracts/
COPY src/Catalog.API/ src/Catalog.API/
RUN dotnet publish src/Catalog.API/Catalog.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Catalog.API.dll"]