# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file first so the restore step is cached
COPY src/Identity.API/Identity.API.csproj src/Identity.API/
RUN dotnet restore src/Identity.API/Identity.API.csproj

# Copy the rest and publish
COPY src/Identity.API/ src/Identity.API/
RUN dotnet publish src/Identity.API/Identity.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: run
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Identity.API.dll"]