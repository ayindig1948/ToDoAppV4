using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace TodoApi.services;

public static class HealthService
{
    public static void AddHealthCheckServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks().AddSqlServer(builder.Configuration.GetConnectionString("SqlDb")!);
        builder.Services.AddHealthChecksUI(opts =>
        {
            opts.AddHealthCheckEndpoint("v4.0", "/Health");
            opts.SetEvaluationTimeInSeconds(10);
            opts.SetMinimumSecondsBetweenFailureNotifications(6);
        }
        ).AddInMemoryStorage();
    }
    public static void MapHealthChecksUIRout(this WebApplication app)
    {
        app.MapHealthChecks("/Health", new HealthCheckOptions()
        {

            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        }
    );
        app.MapHealthChecksUI();
    }
}