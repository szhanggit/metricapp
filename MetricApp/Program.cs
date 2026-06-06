using System.Diagnostics.Metrics;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);
var collectorUrl = builder.Configuration["OtelCollector:Host"] ?? "http://localhost:4318/v1/metrics";

builder.Services
    .AddMetrics()
    .AddOpenTelemetry()
    .WithMetrics(m =>
    {
        m.SetResourceBuilder(ResourceBuilder.CreateDefault()
            .AddService("OrderService"))
            .AddMeter("OrderServiceMeter")
            .AddInstrumentation<HttpClient>()
            .AddOtlpExporter(o => {
                o.Protocol = OtlpExportProtocol.HttpProtobuf;
                o.Endpoint = new Uri(collectorUrl);
            })
            .AddConsoleExporter();
    });

var app = builder.Build();

var meterFactory = app.Services.GetRequiredService<IMeterFactory>();
var meter = meterFactory.Create(new MeterOptions("OrderServiceMeter"));
var otelOrderCount = meter.CreateCounter<int>("otel_order");

app.Use(async (context, next) =>
{
    await next();
    otelOrderCount.Add(1);
});

app.MapGet("/", () => "MetricApp is running.");

app.Run();
