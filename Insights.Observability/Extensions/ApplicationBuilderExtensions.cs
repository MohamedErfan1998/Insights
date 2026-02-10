using Insights.Observability.Options;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Insights.Observability.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseInsights(this IApplicationBuilder app)
    {
        var options = app.ApplicationServices.GetRequiredService<InsightsOptions>();

        // expose Prometheus metrics endpoint
        app.UseOpenTelemetryPrometheusScrapingEndpoint(options.PrometheusEndpointPath);

        return app;
    }
}