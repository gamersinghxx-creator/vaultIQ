namespace VaultIQ.Application.Common.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
    public int RefreshExpiryDays { get; set; }
}

public class ClaudeSettings
{
    public const string SectionName = "Claude";
    public string ApiKey { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = string.Empty;
    public string FallbackModel { get; set; } = string.Empty;
    public int MaxTokens { get; set; }
    public int TimeoutSeconds { get; set; }
}

public class OpenAISettings
{
    public const string SectionName = "OpenAI";
    public string ApiKey { get; set; } = string.Empty;
    public string FallbackModel { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.groq.com/openai/v1/chat/completions";
}

public class RedisSettings
{
    public const string SectionName = "Redis";
    public string ConnectionString { get; set; } = string.Empty;
}

public class StripeSettings
{
    public const string SectionName = "Stripe";
    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public string ProPriceId { get; set; } = string.Empty;
    public string AgencyPriceId { get; set; } = string.Empty;
}

public class SendGridSettings
{
    public const string SectionName = "SendGrid";
    public string ApiKey { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
}

public class SerpApiSettings
{
    public const string SectionName = "SerpApi";
    public string ApiKey { get; set; } = string.Empty;
}

public class RateLimitSettings
{
    public const string SectionName = "RateLimit";
    public int FreeIdeasPerMonth { get; set; }
    public int ProIdeasPerMonth { get; set; }
    public int GenerationCooldownSeconds { get; set; }
}
