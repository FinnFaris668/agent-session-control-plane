namespace SessionPlane.Application.Abstractions;

public sealed record WorkdayWorker(
    string WorkerId,
    string FullName,
    string Email,
    string Department,
    string Title,
    string ManagerName);

public interface IWorkdayClient
{
    Task<WorkdayWorker?> FindWorkerByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkdayWorker>> SearchWorkersAsync(string query, CancellationToken cancellationToken = default);
}
