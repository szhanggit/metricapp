FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY MetricApp/MetricApp.csproj MetricApp/
RUN dotnet restore MetricApp/MetricApp.csproj

COPY MetricApp/ MetricApp/
RUN dotnet publish MetricApp/MetricApp.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV OtelCollector__Host=http://otel-collector:4318/v1/metrics

EXPOSE 8080

ENTRYPOINT ["dotnet", "MetricApp.dll"]
