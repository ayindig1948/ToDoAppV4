namespace TodoApi.services;

public class AiOptions
{
    public const string SectionName = "AI";

    /// <summary>AI is opt-in: nothing is sent to Anthropic unless this is true.</summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Optional. When empty, the Anthropic SDK finds credentials itself (ANTHROPIC_API_KEY, for example).
    /// Keep it in user secrets or an environment variable, never in appsettings.json.
    /// </summary>
    public string? ApiKey { get; set; }

    public string Model { get; set; } = "claude-opus-5-6";

    /// <summary>Limit shared by all callers, because every request costs money.</summary>
    public int RequestsPerMinute { get; set; } = 10;
}
