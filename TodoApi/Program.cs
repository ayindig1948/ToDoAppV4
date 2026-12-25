using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using TodoApi.services;
using AutoMapper;
using TodoApi.Models;
using Dataibrary.DataAcseass;
using Microsoft.Identity.Client;
var log=new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

try
{
    log.Information("Starting up the application");

    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();
    builder.Services.AddValidation();
    builder.Services.AddOutputCache(opts =>
    {
        opts.AddBasePolicy(p => p.Tag("All"));
        opts.AddPolicy("TaskPolicy", p => p.Tag("tasks").Expire(TimeSpan.FromMinutes(3)));
     
    });

    builder.AddHealthCheckServices();
    builder.Services.AddTransient<IConfig, DapparConfig>();
    builder.Services.AddTransient<ISqlDataAccess,SqlDataAccess>();
  
    builder.Services.AddAutoMapper((cfg => cfg.AddProfile<WorkerProfile>()));

    builder.AddLoggingSer(); 
    builder.AddAiServices();
    var app = builder.Build();  
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.AddOpenApiConfig();

    }
    app.UseSerilogRequestLogging(opts =>
    {
        opts.GetLevel = (httpContext, elapsed, ex) =>
        {
            if (httpContext.Request.Path.StartsWithSegments("/health"))
                return Serilog.Events.LogEventLevel.Verbose;

            if (ex != null)
                return Serilog.Events.LogEventLevel.Error;

            return Serilog.Events.LogEventLevel.Information;
        };
    });

    app.UseHttpsRedirection();
    app.UseRateLimiter();
    app.UseOutputCache();
   
    app.MapGet("/hello", getNumber).CacheOutput(cache =>
    {
        cache.Expire(TimeSpan.FromSeconds(15));

    });
    app.MapHealthChecksUIRout();
    app.MapDataEndPoints();
    app.MapAiEndPoints();

    app.Run();
    
}catch

    {
    log.Fatal("Application failed to start correctly");
}finally
{
    Log.CloseAndFlush();
}
  async Task<IResult> getNumber()
{
    var number = Random.Shared.Next(1, 100);
    var response = $"Hello! Your random number is: {number}";
    return Results.Ok(response);
}