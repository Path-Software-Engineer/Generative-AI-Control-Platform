FROM mcr.microsoft.com/dotnet/sdk:10.0.302 AS build
WORKDIR /workspace
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY apps/web/GenerativeAI.Control.Web/ apps/web/GenerativeAI.Control.Web/
RUN dotnet restore -m:1 apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj
RUN dotnet publish -m:1 apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj --no-restore -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.10 AS runtime
RUN apt-get update \
    && apt-get install --no-install-recommends -y curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GenerativeAI.Control.Web.dll"]
