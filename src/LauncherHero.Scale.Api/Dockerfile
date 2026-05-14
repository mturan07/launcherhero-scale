FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ENV NUGET_FALLBACK_PACKAGES=""
WORKDIR /src
COPY ["NuGet.Config", "."]
COPY ["src/LauncherHero.Scale.Api/LauncherHero.Scale.Api.csproj", "src/LauncherHero.Scale.Api/"]
COPY ["src/LauncherHero.Scale.Application/LauncherHero.Scale.Application.csproj", "src/LauncherHero.Scale.Application/"]
COPY ["src/LauncherHero.Scale.Domain/LauncherHero.Scale.Domain.csproj", "src/LauncherHero.Scale.Domain/"]
COPY ["src/LauncherHero.Scale.Infrastructure/LauncherHero.Scale.Infrastructure.csproj", "src/LauncherHero.Scale.Infrastructure/"]
RUN dotnet restore "src/LauncherHero.Scale.Api/LauncherHero.Scale.Api.csproj" --configfile NuGet.Config
COPY . .
RUN dotnet publish "src/LauncherHero.Scale.Api/LauncherHero.Scale.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LauncherHero.Scale.Api.dll"]
