using System.Threading.RateLimiting;
using Anthropic;
using Anthropic.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using TodoApi.Models;

namespace TodoApi.services;

public static class AiService
{
    private const string RateLimitPolicy = "ai";

    public static void AddAiServices(this WebApplicationBuilder builder)
    {
        var section = builder.Configuration.GetSection(AiOptions.SectionName);
        builder.Services.AddOptions<AiOptions>()
            .Bind(section)
            .Validate(o => o.RequestsPerMinute > 0, "AI:RequestsPerMinute must be greater than 0.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Model), "AI:Model must not be empty.")
            .ValidateOnStart();

        builder.Services.AddSingleton(sp =>
        {
            var apiKey = sp.GetRequiredService<IOptions<AiOptions>>().Value.ApiKey;
            // Timeouts are retried, so a caller waits at most about a minute.
            var timeout = TimeSpan.FromSeconds(30);
            const int maxRetries = 1;
            // Setting ApiKey, even to null, stops the SDK from looking for other credentials.
            return string.IsNullOrWhiteSpace(apiKey)
                ? new AnthropicClient { Timeout = timeout, MaxRetries = maxRetries }
                : new AnthropicClient { Timeout = timeout, MaxRetries = maxRetries, ApiKey = apiKey };
        });
        builder.Services.AddSingleton<ITaskSuggester, ClaudeTaskSuggester>();

        builder.Services.AddRateLimiter(opts =>
        {
            opts.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            opts.AddPolicy(RateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter("all", _ => new()
            {
                PermitLimit = context.RequestServices.GetRequiredService<IOptions<AiOptions>>().Value.RequestsPerMinute,
                Window = TimeSpan.FromMinutes(1),
            }));
        });
    }

    public static void MapAiEndPoints(this WebApplication app)
    {
        app.MapGet("/api/ai/status", ([FromServices] IOptions<AiOptions> options) =>
            Results.Ok(new { options.Value.Enabled }));

        // Only suggests. The client saves the tasks the user accepts with POST /api/tasks.
        app.MapPost("/api/ai/tasks/suggest", async (
            [FromBody] SuggestTasksRequest request,
            [FromServices] IOptions<AiOptions> options,
            [FromServices] IServiceProvider services,
            [FromServices] ILogger<ClaudeTaskSuggester> logger,
            CancellationToken cancellationToken) =>
        {
            if (!options.Value.Enabled)
            {
                return Results.Problem("AI features are turned off. Set AI:Enabled to true to use them.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            try
            {
                var suggester = services.GetRequiredService<ITaskSuggester>();
                return Results.Ok(new SuggestTasksResponse(await suggester.SuggestAsync(request.Goal, cancellationToken)));
            }
            catch (AnthropicUnauthorizedException ex)
            {
                logger.LogError(ex, "Anthropic rejected the credentials");
                return Results.Problem("The AI service is not configured correctly.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            catch (AnthropicRateLimitException ex)
            {
                logger.LogWarning(ex, "Anthropic rate limit reached");
                return Results.Problem("The AI service is busy. Try again later.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            // The SDK reports a timeout as a cancellation; a caller that hung up has no TimeoutException inside.
            catch (Exception ex) when (ex is AnthropicException or AiResponseException
                or OperationCanceledException { InnerException: TimeoutException })
            {
                logger.LogError(ex, "Task suggestion failed");
                return Results.Problem("The AI service could not suggest tasks.",
                    statusCode: StatusCodes.Status502BadGateway);
            }
        })
        .RequireRateLimiting(RateLimitPolicy)
        .Produces<SuggestTasksResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status429TooManyRequests)
        .ProducesProblem(StatusCodes.Status502BadGateway)
        .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }
}
