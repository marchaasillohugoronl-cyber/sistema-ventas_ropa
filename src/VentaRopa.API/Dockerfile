FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/VentaRopa.API/VentaRopa.API.csproj", "VentaRopa.API/"]
COPY ["src/VentaRopa.Infrastructure/VentaRopa.Infrastructure.csproj", "VentaRopa.Infrastructure/"]
COPY ["src/VentaRopa.Application/VentaRopa.Application.csproj", "VentaRopa.Application/"]
COPY ["src/VentaRopa.Domain/VentaRopa.Domain.csproj", "VentaRopa.Domain/"]
RUN dotnet restore "VentaRopa.API/VentaRopa.API.csproj"
COPY src/ .
RUN dotnet publish "VentaRopa.API/VentaRopa.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VentaRopa.API.dll"]
