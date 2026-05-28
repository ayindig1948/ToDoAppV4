using Scalar.AspNetCore;
using Microsoft.OpenApi;

namespace TodoApi.services
{
    public static class openApiConfig
    {
        public static void AddOpenApiConfig(this WebApplication app)
        {
            app.MapOpenApi();
            app.MapScalarApiReference(opts=>
            {
                opts.Title = "Todo API";
                opts.Theme = ScalarTheme.Default;
                opts.DarkMode = true;
               
            });
        }
    }
}
