using Insights.Observability.Options;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Insights.Observability.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInsights(
        this IServiceCollection services,
        Action<InsightsOptions> configure)
    {
        var options = new InsightsOptions();
        configure(options);

        var resource = ResourceBuilder.CreateDefault()
            .AddService(
                serviceName: options.ServiceName,
                serviceVersion: options.ServiceVersion)
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = options.EnvironmentName
            });

        services.AddOpenTelemetry()
            .ConfigureResource(rb => rb.AddService(options.ServiceName, options.ServiceVersion))
            .WithMetrics(metrics =>
            {
                if (!options.EnableMetrics) return;

                metrics
                    .SetResourceBuilder(resource)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation()
                    // ✅ Prometheus exporter for ASP.NET Core scraping endpoint
                    .AddPrometheusExporter();
            })
            .WithTracing(tracing =>
            {
                if (!options.EnableTracing) return;

                tracing
                    .SetResourceBuilder(resource)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();

                // ✅ Recommended: OTLP Exporter (Jaeger supports OTLP, or use Collector)
                if (!options.UseLegacyJaegerExporter)
                {
                    tracing.AddOtlpExporter(otlp =>
                    {
                        otlp.Endpoint = new Uri(options.OtlpEndpoint);
                    });
                }
                else
                {
                    // Legacy option (if needed)
                    tracing.AddJaegerExporter(jaeger =>
                    {
                        jaeger.AgentHost = options.JaegerAgentHost;
                        jaeger.AgentPort = options.JaegerAgentPort;
                    });
                }
            });

        // expose options for UseInsights()
        services.AddSingleton(options);

        return services;
    }
}