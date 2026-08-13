FROM mcr.microsoft.com/dotnet/sdk:10.0.302 AS build
WORKDIR /workspace

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY apps/web/GenerativeAI.Control.Web/ apps/web/GenerativeAI.Control.Web/

RUN dotnet restore -m:1 apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj
RUN dotnet publish -m:1 apps/web/GenerativeAI.Control.Web/GenerativeAI.Control.Web.csproj \
    --no-restore \
    --configuration Release \
    --output /app/publish

FROM scratch AS export
COPY --from=build /app/publish/wwwroot/ /
