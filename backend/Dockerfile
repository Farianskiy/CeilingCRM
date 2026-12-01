FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["backend/src/CeilingCRM.Domain/CeilingCRM.Domain.csproj", "backend/src/CeilingCRM.Domain/"]
COPY ["backend/src/CeilingCRM.Application/CeilingCRM.Application.csproj", "backend/src/CeilingCRM.Application/"]
COPY ["backend/src/CeilingCRM.Engine/CeilingCRM.Engine.csproj", "backend/src/CeilingCRM.Engine/"]
COPY ["backend/src/CeilingCRM.Infrastructure/CeilingCRM.Infrastructure.csproj", "backend/src/CeilingCRM.Infrastructure/"]
COPY ["backend/src/CeilingCRM.Infrastructure.Postgres/CeilingCRM.Infrastructure.Postgres.csproj", "backend/src/CeilingCRM.Infrastructure.Postgres/"]
COPY ["backend/src/CeilingCRM.Web/CeilingCRM.Web.csproj", "backend/src/CeilingCRM.Web/"]
RUN dotnet restore "backend/src/CeilingCRM.Web/CeilingCRM.Web.csproj"

COPY . .
RUN dotnet publish "backend/src/CeilingCRM.Web/CeilingCRM.Web.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "CeilingCRM.Web.dll"]

