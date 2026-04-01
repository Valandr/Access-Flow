FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/backend/AccessFlow.sln src/backend/Directory.Build.props ./src/backend/
COPY src/backend/AccessFlow.Domain/AccessFlow.Domain.csproj ./src/backend/AccessFlow.Domain/
COPY src/backend/AccessFlow.Application/AccessFlow.Application.csproj ./src/backend/AccessFlow.Application/
COPY src/backend/AccessFlow.Infrastructure/AccessFlow.Infrastructure.csproj ./src/backend/AccessFlow.Infrastructure/
COPY src/backend/AccessFlow.API/AccessFlow.API.csproj ./src/backend/AccessFlow.API/
COPY src/backend/AccessFlow.Domain.Tests/AccessFlow.Domain.Tests.csproj ./src/backend/AccessFlow.Domain.Tests/
COPY src/backend/AccessFlow.Application.Tests/AccessFlow.Application.Tests.csproj ./src/backend/AccessFlow.Application.Tests/
RUN dotnet restore src/backend/AccessFlow.sln

COPY src/backend ./src/backend
RUN dotnet publish src/backend/AccessFlow.API/AccessFlow.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 CMD curl --fail http://127.0.0.1:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "AccessFlow.API.dll"]
