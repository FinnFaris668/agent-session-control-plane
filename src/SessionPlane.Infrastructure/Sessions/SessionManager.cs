using System.Collections.Concurrent;
using SessionPlane.Application.Abstractions;
using SessionPlane.Domain.Entities;

namespace SessionPlane.Infrastructure.Sessions;

public sealed class SessionManager
{
    private readonly ConcurrentDictionary<Guid, AgentSession> _sessions = new();
    private readonly IWorkdayClient _workday;
    private readonly IAzureAiClient _ai;
    private readonly IPaymentGateway _payments;

    public SessionManager(IWorkdayClient workday, IAzureAiClient ai, IPaymentGateway payments)
    {
        _workday = workday; _ai = ai; _payments = payments;
    }

    public IReadOnlyList<AgentSession> List() => _sessions.Values.OrderByDescending(s => s.CreatedAt).ToList();
    public AgentSession? Get(Guid id) => _sessions.TryGetValue(id, out var s) ? s : null;

    public async Task<AgentSession> StartAsync(string operatorEmail, string goal, CancellationToken ct = default)
    {
        var worker = await _workday.FindWorkerByEmailAsync(operatorEmail, ct);
        var session = new AgentSession
        {
            OperatorEmail = operatorEmail.Trim(),
            WorkerId = worker?.WorkerId,
            WorkerName = worker?.FullName,
            Goal = goal.Trim(),
            State = SessionState.Running
        };
        session.Events.Add(worker is null
            ? "Operator not found in Workday mock directory; starting as guest."
            : $"Provisioned operator {worker.FullName} from Workday ({worker.Department}).");
        session.Events.Add("Virtual display allocated (simulated).");
        var reply = await _ai.CompleteAsync("computer-use session agent", $"Goal: {goal}", ct);
        session.LastAgentReply = reply.Text;
        session.Events.Add("Agent acknowledged goal via Azure AI adapter.");
        _sessions[session.Id] = session;
        return session;
    }

    public async Task<AgentSession> StepAsync(Guid id, string instruction, CancellationToken ct = default)
    {
        var session = Get(id) ?? throw new InvalidOperationException("Session not found.");
        session.Events.Add($"Operator: {instruction}");
        var reply = await _ai.CompleteAsync("computer-use session agent", instruction, ct);
        session.LastAgentReply = reply.Text;
        session.Events.Add("Tool trace: screenshot → plan → act (simulated).");
        _sessions[id] = session;
        return session;
    }

    public async Task<object> CheckoutAsync(Guid id, CancellationToken ct = default)
    {
        var session = Get(id) ?? throw new InvalidOperationException("Session not found.");
        var intent = await _payments.CreatePaymentIntentAsync(4000, "usd", $"Agent session {id}", ct);
        session.PaymentId = intent.PaymentId;
        session.State = SessionState.AwaitingPayment;
        session.Events.Add("Billing checkout created (mock/Stripe test).");
        return new { session.Id, session.State, payment = intent };
    }

    public async Task<AgentSession> ConfirmAsync(Guid id, CancellationToken ct = default)
    {
        var session = Get(id) ?? throw new InvalidOperationException("Session not found.");
        if (string.IsNullOrWhiteSpace(session.PaymentId)) throw new InvalidOperationException("No payment.");
        await _payments.ConfirmTestPaymentAsync(session.PaymentId, ct);
        session.State = SessionState.Completed;
        session.Events.Add("Payment succeeded; session closed.");
        return session;
    }
}
