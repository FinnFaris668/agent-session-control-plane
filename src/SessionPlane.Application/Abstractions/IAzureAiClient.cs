namespace SessionPlane.Application.Abstractions;

public sealed record AzureAiCompletion(
    string Text,
    string Provider,
    double Confidence,
    IReadOnlyList<string> Citations);

public sealed record AzureDocExtraction(
    string DocumentType,
    IReadOnlyDictionary<string, string> Fields,
    double Confidence,
    string Provider);

public interface IAzureAiClient
{
    Task<AzureAiCompletion> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
    Task<AzureDocExtraction> ExtractFormAsync(string formType, string imageBase64OrText, CancellationToken cancellationToken = default);
}
