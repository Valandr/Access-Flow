using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;

var failures = new List<string>();

Run("Submit transitions draft to submitted", () =>
{
    var request = new AccessRequest("AR-000001", Guid.NewGuid(), Guid.NewGuid(), "Need payroll access for month-end reconciliation.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();

    request.Submit(request.EmployeeId, UserRole.Employee, DateTime.UtcNow);

    Assert(request.Status == AccessRequestStatus.Submitted, "Request should be submitted.");
    Assert(request.History.Single().Action == "Submitted", "History should record submission.");
});

Run("Approve transitions submitted request to approved", () =>
{
    var employeeId = Guid.NewGuid();
    var request = new AccessRequest("AR-000002", employeeId, Guid.NewGuid(), "Need CRM access for account updates.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();
    request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
    request.FlushHistory();

    request.Approve(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Approved for quarterly reporting.");

    Assert(request.Status == AccessRequestStatus.Approved, "Request should be approved.");
    Assert(request.ReviewComment == "Approved for quarterly reporting.", "Approve comment should be stored.");
});

Run("Reject requires reviewer role and comment", () =>
{
    var employeeId = Guid.NewGuid();
    var request = new AccessRequest("AR-000003", employeeId, Guid.NewGuid(), "Need BI access for reporting.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();
    request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
    request.FlushHistory();

    request.Reject(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Segregation of duties conflict.");

    Assert(request.Status == AccessRequestStatus.Rejected, "Request should be rejected.");
    Assert(request.ReviewComment == "Segregation of duties conflict.", "Reject comment should be stored.");
});

Run("Requester cannot review own request", () =>
{
    var employeeId = Guid.NewGuid();
    var request = new AccessRequest("AR-000004", employeeId, Guid.NewGuid(), "Need BI access for reporting.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();
    request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
    request.FlushHistory();

    try
    {
        request.Approve(employeeId, UserRole.Manager, DateTime.UtcNow, "Self approval");
        throw new Exception("Expected exception was not thrown.");
    }
    catch (DomainRuleViolationException)
    {
    }
});

Run("Cancel is blocked after approval", () =>
{
    var employeeId = Guid.NewGuid();
    var request = new AccessRequest("AR-000005", employeeId, Guid.NewGuid(), "Need ERP access for monthly close.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();
    request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
    request.FlushHistory();
    request.Approve(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Approved");
    request.FlushHistory();

    try
    {
        request.Cancel(employeeId, UserRole.Employee, DateTime.UtcNow, "Too late");
        throw new Exception("Expected exception was not thrown.");
    }
    catch (DomainRuleViolationException)
    {
    }
});

Run("Draft update keeps request in draft and records history", () =>
{
    var employeeId = Guid.NewGuid();
    var request = new AccessRequest("AR-000006", employeeId, Guid.NewGuid(), "Need initial access.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();

    request.UpdateDraft(employeeId, "Need updated access scope for finance closing.", DateTime.UtcNow);

    Assert(request.Status == AccessRequestStatus.Draft, "Updating a draft must keep the draft status.");
    Assert(request.BusinessJustification == "Need updated access scope for finance closing.", "The justification should be replaced.");
    Assert(request.History.Single().Action == "Draft updated", "Draft updates should be tracked in history.");
});

if (failures.Count > 0)
{
    Console.Error.WriteLine("Domain tests failed:");

    foreach (var failure in failures)
    {
        Console.Error.WriteLine($" - {failure}");
    }

    return 1;
}

Console.WriteLine("Domain tests passed.");
return 0;

void Run(string name, Action test)
{
    try
    {
        test();
    }
    catch (Exception exception)
    {
        failures.Add($"{name}: {exception.Message}");
    }
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new Exception(message);
    }
}
