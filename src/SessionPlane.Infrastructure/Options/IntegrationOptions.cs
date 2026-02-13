namespace SessionPlane.Infrastructure.Options;

public sealed class WorkdayOptions
{
    public const string SectionName = "Workday";
    public string Mode { get; set; } = "Mock";
    public string TenantUrl { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string RefreshToken { get; set; } = "";
}

public sealed class AzureAiOptions
{
    public const string SectionName = "AzureAi";
    public string Mode { get; set; } = "Local";
    public string Endpoint { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public string DeploymentName { get; set; } = "gpt-4o-mini";
    public string DocumentEndpoint { get; set; } = "";
    public string DocumentApiKey { get; set; } = "";
}

public sealed class PaymentsOptions
{
    public const string SectionName = "Payments";
    public string Mode { get; set; } = "Mock";
    public string StripeSecretKey { get; set; } = "";
    public string StripePublishableKey { get; set; } = "";
    public string Currency { get; set; } = "usd";
}
