using Serilog;

namespace TodoApi.services;

public static class Logging
{
    public static void AddLoggingSer(this WebApplicationBuilder builder)
    {
        builder.Services.AddSerilog((services, lg) =>
       lg.ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services));


    }
}