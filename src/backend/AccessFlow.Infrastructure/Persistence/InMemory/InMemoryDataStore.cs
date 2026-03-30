using AccessFlow.Application.Abstractions;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;

namespace AccessFlow.Infrastructure.Persistence.InMemory;

public sealed class InMemoryDataStore
{
    private int _requestSequence = 1000;

    public InMemoryDataStore(IPasswordHasher passwordHasher)
    {
        Seed(passwordHasher);
    }

    public object SyncRoot { get; } = new();

    public Dictionary<Guid, UserAccount> Users { get; } = [];

    public Dictionary<Guid, Resource> Resources { get; } = [];

    public Dictionary<Guid, AccessRequest> AccessRequests { get; } = [];

    public List<AccessRequestHistoryEntry> AccessRequestHistory { get; } = [];

    public List<AuditLogEntry> AuditLogs { get; } = [];

    public string NextRequestNumber()
    {
        var next = Interlocked.Increment(ref _requestSequence);
        return $"AR-{next:000000}";
    }

    private void Seed(IPasswordHasher passwordHasher)
    {
        var now = DateTime.UtcNow;

        var admin = new UserAccount("admin@accessflow.local", "Alice Admin", UserRole.Admin, passwordHasher.Hash("Admin123!"));
        var manager = new UserAccount("manager@accessflow.local", "Mona Manager", UserRole.Manager, passwordHasher.Hash("Manager123!"));
        var employee = new UserAccount("employee@accessflow.local", "Ethan Employee", UserRole.Employee, passwordHasher.Hash("Employee123!"));

        Users[admin.Id] = admin;
        Users[manager.Id] = manager;
        Users[employee.Id] = employee;

        var payroll = new Resource("PAYROLL", "Payroll Platform", "Salary processing and employee compensation records.", now);
        var crm = new Resource("CRM", "Sales CRM", "Customer lifecycle and contract visibility.", now);
        var bi = new Resource("BI", "Business Analytics", "Cross-functional reporting workspace.", now);

        Resources[payroll.Id] = payroll;
        Resources[crm.Id] = crm;
        Resources[bi.Id] = bi;
    }
}
