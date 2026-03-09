using System.Text.RegularExpressions;
using SessionPlane.Application.Abstractions;

namespace SessionPlane.Infrastructure.AzureAi;

public sealed class LocalAzureAiClient : IAzureAiClient
{
    public Task<AzureAiCompletion> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        var text = userPrompt.Trim();
        var lower = text.ToLowerInvariant();
        string answer;
        var citations = new List<string>();

        if (lower.Contains("password") || lower.Contains("reset"))
        {
            answer = "To reset your password, open the Contoso SSO portal, choose Forgot password, and verify with your work email. If MFA fails, escalate to IT Support.";
            citations.Add("KB-214: Password reset");
        }
        else if (lower.Contains("leave") || lower.Contains("pto") || lower.Contains("time off"))
        {
            answer = "PTO requests are submitted in Workday under Time > Request Absence. Managers receive an approval task within one business day.";
            citations.Add("KB-118: Leave policy");
            citations.Add("Workday: Absence");
        }
        else if (lower.Contains("cancer") || lower.Contains("ng12") || lower.Contains("risk") || lower.Contains("oncology"))
        {
            answer = "NG12 guidance emphasizes family history, age, and lifestyle factors. Recommend confirmatory clinical evaluation; this assistant does not replace a physician.";
            citations.Add("NG12 §3 Risk factors");
        }
        else if (lower.Contains("session") || lower.Contains("agent") || lower.Contains("computer use"))
        {
            answer = "Session is healthy. Continue the operator instruction; tool events will stream as the agent progresses.";
            citations.Add("Control plane: session runtime");
        }
        else if (lower.Contains("form") || lower.Contains("clinic") || lower.Contains("outreach"))
        {
            answer = "Form fields look complete. Validate money collected vs distributed before posting to the ledger.";
            citations.Add("Form ops checklist");
        }
        else
        {
            answer = $"Acknowledged. Local Azure AI fallback reply for: {Truncate(text, 120)}";
            citations.Add("Local Azure AI adapter");
        }

        if (!string.IsNullOrWhiteSpace(systemPrompt) && systemPrompt.Contains("oncology", StringComparison.OrdinalIgnoreCase))
        {
            citations.Add("Oncology knowledge base");
        }

        return Task.FromResult(new AzureAiCompletion(answer, "Local", 0.74, citations));
    }

    public Task<AzureDocExtraction> ExtractFormAsync(string formType, string imageBase64OrText, CancellationToken cancellationToken = default)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["FormType"] = formType,
            ["PatientName"] = Guess(imageBase64OrText, "patient", "Alex Morgan"),
            ["Clinic"] = Guess(imageBase64OrText, "clinic", "North Outreach Clinic"),
            ["VisitDate"] = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            ["TotalPatients"] = "42",
            ["MoneyCollected"] = "1250.00",
            ["MoneyDistributed"] = "980.00",
            ["Notes"] = "Extracted by local Document Intelligence fallback (no Azure key required)."
        };
        return Task.FromResult(new AzureDocExtraction(formType, fields, 0.81, "LocalDocumentIntelligence"));
    }

    private static string Guess(string source, string key, string fallback)
    {
        if (string.IsNullOrWhiteSpace(source)) return fallback;
        var pattern = key + @"\s*[:=]\s*([^\n,;]+)";
        var m = Regex.Match(source, pattern, RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value.Trim() : fallback;
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max] + "…";
}
