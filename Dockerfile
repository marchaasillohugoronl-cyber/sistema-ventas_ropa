# Dockerfile raíz — Render lo usa con build context = repo root
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

# Render inyecta PORT en runtime (default 10000)
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restaurar dependencias primero (capa cacheada)
COPY src/VentaRopa.Domain/VentaRopa.Domain.csproj               src/VentaRopa.Domain/
COPY src/VentaRopa.Application/VentaRopa.Application.csproj     src/VentaRopa.Application/
COPY src/VentaRopa.Infrastructure/VentaRopa.Infrastructure.csproj src/VentaRopa.Infrastructure/
COPY src/VentaRopa.API/VentaRopa.API.csproj                     src/VentaRopa.API/

RUN dotnet restore src/VentaRopa.API/VentaRopa.API.csproj

# Copiar todo el código y publicar
COPY src/ src/
RUN dotnet publish src/VentaRopa.API/VentaRopa.API.csproj \
    -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VentaRopa.API.dll"]
