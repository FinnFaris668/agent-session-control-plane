namespace SessionPlane.Domain.Entities;

public enum SessionState { Queued, Running, AwaitingPayment, Completed, Failed }

public sealed class AgentSession
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string OperatorEmail { get; set; } = "";
    public string? WorkerId { get; set; }
    public string? WorkerName { get; set; }
    public string Goal { get; set; } = "";
    public SessionState State { get; set; } = SessionState.Queued;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public List<string> Events { get; } = [];
    public string? LastAgentReply { get; set; }
    public string? PaymentId { get; set; }
}
