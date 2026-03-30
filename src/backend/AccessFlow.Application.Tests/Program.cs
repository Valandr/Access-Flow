using AccessFlow.Application.Abstractions;
using AccessFlow.Application.AccessRequests;
using AccessFlow.Application.Auth;
using AccessFlow.Application.Common;
using AccessFlow.Application.Contracts;
using AccessFlow.Application.Resources;
using AccessFlow.Domain.Entities;
using AccessFlow.Domain.Enums;
using System.Security;

var failures = new List<string>();

Run("AuthService returns user summary for valid credentials", async () =>
{
    var hasher = new FakePasswordHasher();
    var user = new UserAccount("admin@accessflow.local", "Alice Admin", UserRole.Admin, hasher.Hash("Admin123!"));
    var service = new AuthService(new FakeUserRepository([user]), hasher);

    var result = await service.LoginAsync(new LoginCommand("admin@accessflow.local", "Admin123!"), CancellationToken.None);

    Assert(result.User.Email == "admin@accessflow.local", "The user email should match the repository.");
    Assert(result.User.Role == UserRole.Admin, "The user role should match the repository.");
});

Run("AuthService rejects invalid credentials", async () =>
{
    var hasher = new FakePasswordHasher();
    var user = new UserAccount("admin@accessflow.local", "Alice Admin", UserRole.Admin, hasher.Hash("Admin123!"));
    var service = new AuthService(new FakeUserRepository([user]), hasher);

    await ExpectThrowsAsync<UnauthorizedAccessException>(() =>
        service.LoginAsync(new LoginCommand("admin@accessflow.local", "wrong-password"), CancellationToken.None));
});

Run("ResourceService reuses cached list and invalidates on mutation", async () =>
{
    var cache = new FakeResourceCatalogCache();
    var auditRepository = new FakeAuditLogRepository();
    var clock = new FakeClock();
    var currentUser = FakeCurrentUser.Admin();
    var repository = new FakeResourceRepository([
        new Resource("CRM", "Sales CRM", "Customer lifecycle and contract visibility.", clock.UtcNow.UtcDateTime),
        new Resource("PAYROLL", "Payroll", "Payroll processing and supporting controls.", clock.UtcNow.UtcDateTime)
    ]);

    var service = new ResourceService(repository, auditRepository, cache, clock, currentUser);

    var first = await service.ListAsync(new PageQuery(1, 10), CancellationToken.None);
    var second = await service.ListAsync(new PageQuery(1, 10), CancellationToken.None);

    Assert(first.TotalCount == 2, "The initial list should contain two resources.");
    Assert(repository.ListCalls == 1, "The second list call should be served from cache.");

    await service.CreateAsync(new CreateResourceCommand("BI", "Analytics", "Business analytics workspace for reporting."), CancellationToken.None);

    Assert(cache.InvalidateCalls == 1, "Mutations should invalidate the cache.");
    Assert(auditRepository.Items.Count == 1, "Resource creation should be audited.");
});

Run("ResourceService requires an admin actor for writes", async () =>
{
    var service = new ResourceService(
        new FakeResourceRepository([]),
        new FakeAuditLogRepository(),
        new FakeResourceCatalogCache(),
        new FakeClock(),
        FakeCurrentUser.Employee());

    await ExpectThrowsAsync<SecurityException>(() =>
        service.CreateAsync(new CreateResourceCommand("ERP", "ERP", "Enterprise platform used for finance operations."), CancellationToken.None));
});

Run("AccessRequestService loads related resources without assuming a 100-item catalog page", async () =>
{
    var employee = new UserAccount("employee@accessflow.local", "Ethan Employee", UserRole.Employee, "hash");
    var targetResource = new Resource("TARGET", "Target resource", "Resource linked to the request under test.", DateTime.UtcNow);
    var resources = Enumerable.Range(0, 150)
        .Select(index => new Resource($"CODE{index:D3}", $"Resource {index}", "Catalog entry used for pagination coverage.", DateTime.UtcNow))
        .Append(targetResource)
        .ToArray();
    var resourceRepository = new FakeResourceRepository(resources);

    var request = new AccessRequest("AR-000150", employee.Id, targetResource.Id, "Need access to the target resource for reconciliation.", DateTime.UtcNow, UserRole.Employee);
    request.FlushHistory();

    var service = new AccessRequestService(
        new FakeAccessRequestRepository([request]),
        new FakeUserRepository([employee]),
        resourceRepository,
        new FakeAuditLogRepository(),
        new FakeClock(),
        new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = employee.Id.ToString(),
            Email = employee.Email,
            FullName = employee.FullName,
            Role = employee.Role
        });

    var result = await service.ListAsync(new ListAccessRequestsQuery(new PageQuery(1, 10), null), CancellationToken.None);

    Assert(result.Items.Single().ResourceId == targetResource.Id, "The related resource should be resolved by id.");
    Assert(result.Items.Single().ResourceCode == targetResource.Code, "The DTO should include the requested resource.");
    Assert(resourceRepository.ListCalls == 0, "Listing requests should not depend on a paged resource catalog fetch.");
    Assert(resourceRepository.ListByIdsCalls == 1, "Listing requests should load only the related resources by id.");
});

if (failures.Count > 0)
{
    Console.Error.WriteLine("Application tests failed:");

    foreach (var failure in failures)
    {
        Console.Error.WriteLine($" - {failure}");
    }

    return 1;
}

Console.WriteLine("Application tests passed.");
return 0;

void Run(string name, Func<Task> test)
{
    try
    {
        test().GetAwaiter().GetResult();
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

static async Task ExpectThrowsAsync<TException>(Func<Task> action) where TException : Exception
{
    try
    {
        await action();
        throw new Exception($"Expected {typeof(TException).Name} to be thrown.");
    }
    catch (TException)
    {
    }
}

file sealed class FakeUserRepository(IEnumerable<UserAccount> users) : IUserRepository
{
    private readonly List<UserAccount> _users = users.ToList();

    public Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return Task.FromResult(_users.SingleOrDefault(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_users.SingleOrDefault(user => user.Id == id));
    }

    public Task<IReadOnlyCollection<UserAccount>> ListAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyCollection<UserAccount>>(_users.ToArray());
    }
}

file sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string plainTextPassword) => $"hash::{plainTextPassword}";

    public bool Verify(string plainTextPassword, string passwordHash) => Hash(plainTextPassword) == passwordHash;
}

file sealed class FakeResourceRepository(IEnumerable<Resource> resources) : IResourceRepository
{
    private readonly List<Resource> _resources = resources.ToList();

    public int ListCalls { get; private set; }

    public int ListByIdsCalls { get; private set; }

    public Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken)
    {
        _resources.Add(resource);
        return Task.FromResult(resource);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        _resources.RemoveAll(resource => resource.Id == id);
        return Task.CompletedTask;
    }

    public Task<Resource?> FindByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return Task.FromResult(_resources.SingleOrDefault(resource => string.Equals(resource.Code, code, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_resources.SingleOrDefault(resource => resource.Id == id));
    }

    public Task<PagedResult<Resource>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        ListCalls++;
        var ordered = _resources.OrderBy(resource => resource.Code).ToArray();
        return Task.FromResult(new PagedResult<Resource>(ordered, pageQuery.Page, pageQuery.PageSize, ordered.Length));
    }

    public Task<IReadOnlyCollection<Resource>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ListByIdsCalls++;
        IReadOnlyCollection<Resource> items = _resources
            .Where(resource => ids.Contains(resource.Id))
            .OrderBy(resource => resource.Code)
            .ToArray();
        return Task.FromResult(items);
    }

    public Task UpdateAsync(Resource resource, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

file sealed class FakeAccessRequestRepository(IEnumerable<AccessRequest> requests) : IAccessRequestRepository
{
    private readonly List<AccessRequest> _requests = requests.ToList();

    public Task<AccessRequest> AddAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        _requests.Add(accessRequest);
        return Task.FromResult(accessRequest);
    }

    public Task<AccessRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_requests.SingleOrDefault(request => request.Id == id));
    }

    public Task<PagedResult<AccessRequest>> ListAsync(Guid? employeeId, bool reviewQueueOnly, AccessRequestStatus? status, PageQuery pageQuery, CancellationToken cancellationToken)
    {
        IEnumerable<AccessRequest> query = _requests;

        if (employeeId.HasValue)
        {
            query = query.Where(request => request.EmployeeId == employeeId.Value);
        }

        if (reviewQueueOnly)
        {
            query = query.Where(request => request.Status == AccessRequestStatus.Submitted);
        }

        if (status.HasValue)
        {
            query = query.Where(request => request.Status == status.Value);
        }

        var totalCount = query.Count();
        var items = query
            .Skip((pageQuery.Page - 1) * pageQuery.PageSize)
            .Take(pageQuery.PageSize)
            .ToArray();
        return Task.FromResult(new PagedResult<AccessRequest>(items, pageQuery.Page, pageQuery.PageSize, totalCount));
    }

    public Task<string> NextRequestNumberAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult("AR-TEST");
    }

    public Task SaveHistoryAsync(IReadOnlyCollection<AccessRequestHistoryEntry> historyEntries, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task UpdateAsync(AccessRequest accessRequest, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

file sealed class FakeAuditLogRepository : IAuditLogRepository
{
    public List<AuditLogEntry> Items { get; } = [];

    public Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken)
    {
        Items.Add(entry);
        return Task.CompletedTask;
    }

    public Task<PagedResult<AuditLogEntry>> ListAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        return Task.FromResult(new PagedResult<AuditLogEntry>(Items.ToArray(), pageQuery.Page, pageQuery.PageSize, Items.Count));
    }

    public Task<IReadOnlyCollection<AuditLogEntry>> RecentAsync(int count, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyCollection<AuditLogEntry>>(Items.Take(count).ToArray());
    }
}

file sealed class FakeResourceCatalogCache : IResourceCatalogCache
{
    private readonly Dictionary<string, PagedResult<ResourceDto>> _items = [];

    public int InvalidateCalls { get; private set; }

    public Task<PagedResult<ResourceDto>?> GetAsync(PageQuery pageQuery, CancellationToken cancellationToken)
    {
        _items.TryGetValue(GetKey(pageQuery), out var result);
        return Task.FromResult(result);
    }

    public Task SetAsync(PagedResult<ResourceDto> resources, CancellationToken cancellationToken)
    {
        _items[GetKey(new PageQuery(resources.Page, resources.PageSize))] = resources;
        return Task.CompletedTask;
    }

    public Task InvalidateAsync(CancellationToken cancellationToken)
    {
        InvalidateCalls++;
        _items.Clear();
        return Task.CompletedTask;
    }

    private static string GetKey(PageQuery pageQuery) => $"{pageQuery.Page}:{pageQuery.PageSize}";
}

file sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; } = new(2026, 3, 30, 12, 0, 0, TimeSpan.Zero);
}

file sealed class FakeCurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; init; }

    public string? UserId { get; init; }

    public string? Email { get; init; }

    public string? FullName { get; init; }

    public UserRole? Role { get; init; }

    public static FakeCurrentUser Admin()
    {
        return new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = Guid.NewGuid().ToString(),
            Email = "admin@accessflow.local",
            FullName = "Alice Admin",
            Role = UserRole.Admin
        };
    }

    public static FakeCurrentUser Employee()
    {
        return new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = Guid.NewGuid().ToString(),
            Email = "employee@accessflow.local",
            FullName = "Ethan Employee",
            Role = UserRole.Employee
        };
    }
}
