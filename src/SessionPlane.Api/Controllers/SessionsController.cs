using Microsoft.AspNetCore.Mvc;
using SessionPlane.Application.Abstractions;
using SessionPlane.Infrastructure.Sessions;

namespace SessionPlane.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class SessionsController : ControllerBase
{
    private readonly SessionManager _manager;
    private readonly IWorkdayClient _workday;
    public SessionsController(SessionManager manager, IWorkdayClient workday) { _manager = manager; _workday = workday; }

    [HttpGet("workers")] public async Task<IActionResult> Workers([FromQuery] string? q, CancellationToken ct) => Ok(await _workday.SearchWorkersAsync(q ?? "", ct));
    [HttpGet("sessions")] public IActionResult List() => Ok(_manager.List());
    [HttpGet("sessions/{id:guid}")] public IActionResult Get(Guid id) => _manager.Get(id) is { } s ? Ok(s) : NotFound();

    public sealed record StartRequest(string OperatorEmail, string Goal);
    [HttpPost("sessions")] public async Task<IActionResult> Start([FromBody] StartRequest req, CancellationToken ct) => Ok(await _manager.StartAsync(req.OperatorEmail, req.Goal, ct));

    public sealed record StepRequest(string Instruction);
    [HttpPost("sessions/{id:guid}/steps")] public async Task<IActionResult> Step(Guid id, [FromBody] StepRequest req, CancellationToken ct) => Ok(await _manager.StepAsync(id, req.Instruction, ct));

    [HttpPost("sessions/{id:guid}/checkout")] public async Task<IActionResult> Checkout(Guid id, CancellationToken ct) => Ok(await _manager.CheckoutAsync(id, ct));
    [HttpPost("sessions/{id:guid}/confirm-payment")] public async Task<IActionResult> Confirm(Guid id, CancellationToken ct) => Ok(await _manager.ConfirmAsync(id, ct));
}
