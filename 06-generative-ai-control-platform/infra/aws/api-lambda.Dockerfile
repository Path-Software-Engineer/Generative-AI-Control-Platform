FROM public.ecr.aws/awsguru/aws-lambda-adapter:1.0.0 AS lambda-adapter

FROM mcr.microsoft.com/dotnet/sdk:10.0.302 AS build
WORKDIR /workspace

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY .config/ .config/
COPY services/control-api/src/GenerativeAI.Control.Domain/ services/control-api/src/GenerativeAI.Control.Domain/
COPY services/control-api/src/GenerativeAI.Control.Application/ services/control-api/src/GenerativeAI.Control.Application/
COPY services/control-api/src/GenerativeAI.Control.Infrastructure/ services/control-api/src/GenerativeAI.Control.Infrastructure/
COPY services/control-api/src/GenerativeAI.Control.Api/ services/control-api/src/GenerativeAI.Control.Api/

RUN dotnet tool restore \
    && dotnet restore -m:1 services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj
RUN dotnet build -m:1 services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj \
    --no-restore -c Release
RUN dotnet tool run dotnet-ef migrations has-pending-model-changes \
    --project services/control-api/src/GenerativeAI.Control.Infrastructure/GenerativeAI.Control.Infrastructure.csproj \
    --startup-project services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj \
    --configuration Release \
    --no-build
RUN dotnet publish -m:1 services/control-api/src/GenerativeAI.Control.Api/GenerativeAI.Control.Api.csproj \
    --no-restore --no-build -c Release -o /release/api /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.10
COPY --from=lambda-adapter /lambda-adapter /opt/extensions/lambda-adapter
WORKDIR /app
COPY --from=build /release/api .
USER $APP_UID
ENV ASPNETCORE_URLS=http://+:8080 \
    AWS_LWA_PORT=8080 \
    AWS_LWA_READINESS_CHECK_PATH=/health/live \
    AWS_LWA_READINESS_CHECK_HEALTHY_STATUS=200-399 \
    AWS_LWA_ASYNC_INIT=true \
    AWS_LWA_INVOKE_MODE=buffered
EXPOSE 8080
CMD ["dotnet", "GenerativeAI.Control.Api.dll"]
