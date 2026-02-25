using SessionPlane.Application.Abstractions;

namespace SessionPlane.Infrastructure.Workday;

public sealed class MockWorkdayClient : IWorkdayClient
{
    internal static readonly IReadOnlyList<WorkdayWorker> Workers =
    [
        new("W-10021", "Amina Rahman", "amina.rahman@contoso.com", "People Operations", "HR Business Partner", "Jordan Lee"),
        new("W-10044", "Chris Okonkwo", "chris.okonkwo@contoso.com", "Clinical Operations", "Clinic Manager", "Jordan Lee"),
        new("W-10087", "Priya Shah", "priya.shah@contoso.com", "Oncology", "Nurse Navigator", "Dr. Elena Brooks"),
        new("W-10102", "Samir Haddad", "samir.haddad@contoso.com", "IT Support", "Support Engineer", "Taylor Nguyen"),
        new("W-10155", "Morgan Blake", "morgan.blake@contoso.com", "Revenue Cycle", "Billing Specialist", "Taylor Nguyen")
    ];

    public Task<WorkdayWorker?> FindWorkerByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var match = Workers.FirstOrDefault(w => w.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(match);
    }

    public Task<IReadOnlyList<WorkdayWorker>> SearchWorkersAsync(string query, CancellationToken cancellationToken = default)
    {
        var q = query.Trim();
        IReadOnlyList<WorkdayWorker> hits = string.IsNullOrWhiteSpace(q)
            ? Workers
            : Workers.Where(w =>
                w.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                w.Email.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                w.Department.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                w.Title.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        return Task.FromResult(hits);
    }
}
