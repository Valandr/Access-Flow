using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using AccessFlow.Domain.Exceptions;
using Xunit;

namespace AccessFlow.Domain.Tests;

public sealed class AccessRequestTests
{
    [Fact]
    public void Submit_TransitionsDraftToSubmitted()
    {
        var request = new AccessRequest("AR-000001", Guid.NewGuid(), Guid.NewGuid(), "Need payroll access for month-end reconciliation.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();

        request.Submit(request.EmployeeId, UserRole.Employee, DateTime.UtcNow);

        Assert.Equal(AccessRequestStatus.Submitted, request.Status);
        Assert.Equal("Submitted", request.History.Last().Action);
    }

    [Fact]
    public void Approve_TransitionsSubmittedRequestToApproved()
    {
        var employeeId = Guid.NewGuid();
        var request = new AccessRequest("AR-000002", employeeId, Guid.NewGuid(), "Need CRM access for account updates.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();
        request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
        request.FlushHistory();

        request.Approve(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Approved for quarterly reporting.");

        Assert.Equal(AccessRequestStatus.Approved, request.Status);
        Assert.Equal("Approved for quarterly reporting.", request.ReviewComment);
    }

    [Fact]
    public void Reject_RequiresReviewerRoleAndComment()
    {
        var employeeId = Guid.NewGuid();
        var request = new AccessRequest("AR-000003", employeeId, Guid.NewGuid(), "Need BI access for reporting.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();
        request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
        request.FlushHistory();

        request.Reject(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Segregation of duties conflict.");

        Assert.Equal(AccessRequestStatus.Rejected, request.Status);
        Assert.Equal("Segregation of duties conflict.", request.ReviewComment);
    }

    [Fact]
    public void Requester_CannotReviewOwnRequest()
    {
        var employeeId = Guid.NewGuid();
        var request = new AccessRequest("AR-000004", employeeId, Guid.NewGuid(), "Need BI access for reporting.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();
        request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
        request.FlushHistory();

        Assert.Throws<DomainRuleViolationException>(() =>
            request.Approve(employeeId, UserRole.Manager, DateTime.UtcNow, "Self approval"));
    }

    [Fact]
    public void Cancel_IsBlockedAfterApproval()
    {
        var employeeId = Guid.NewGuid();
        var request = new AccessRequest("AR-000005", employeeId, Guid.NewGuid(), "Need ERP access for monthly close.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();
        request.Submit(employeeId, UserRole.Employee, DateTime.UtcNow);
        request.FlushHistory();
        request.Approve(Guid.NewGuid(), UserRole.Manager, DateTime.UtcNow, "Approved");
        request.FlushHistory();

        Assert.Throws<DomainRuleViolationException>(() =>
            request.Cancel(employeeId, UserRole.Employee, DateTime.UtcNow, "Too late"));
    }

    [Fact]
    public void DraftUpdate_KeepsRequestInDraftAndRecordsHistory()
    {
        var employeeId = Guid.NewGuid();
        var request = new AccessRequest("AR-000006", employeeId, Guid.NewGuid(), "Need initial access.", DateTime.UtcNow, UserRole.Employee);
        request.FlushHistory();

        request.UpdateDraft(employeeId, "Need updated access scope for finance closing.", DateTime.UtcNow);

        Assert.Equal(AccessRequestStatus.Draft, request.Status);
        Assert.Equal("Need updated access scope for finance closing.", request.BusinessJustification);
        Assert.Equal("Draft updated", request.History.Last().Action);
    }
}
