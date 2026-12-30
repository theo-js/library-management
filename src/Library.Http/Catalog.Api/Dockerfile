
# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src


COPY . .

RUN dotnet restore "src/Library.Http/Catalog.Api/Library.Http.Catalog.Api.csproj"

RUN dotnet publish "src/Library.Http/Catalog.Api/Library.Http.Catalog.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Library.Http.Catalog.Api.dll"]
