namespace Insights.Observability.Options;

public sealed class InsightsOptions
{
    public string ServiceName { get; set; } = "unknown-service";
    public string? ServiceVersion { get; set; }
    public string EnvironmentName { get; set; } = "Development";

    public bool EnableMetrics { get; set; } = true;
    public bool EnableTracing { get; set; } = true;

    // ✅ OTLP (Recommended) - works with Jaeger OTLP ingestion or Collector
    public string OtlpEndpoint { get; set; } = "http://localhost:4317";

    // Optional: allow legacy Jaeger exporter if user insists later
    public bool UseLegacyJaegerExporter { get; set; } = false;
    public string JaegerAgentHost { get; set; } = "localhost";
    public int JaegerAgentPort { get; set; } = 6831;

    // Prometheus scraping path
    public string PrometheusEndpointPath { get; set; } = "/metrics";
}