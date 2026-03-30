using AccessFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow.Infrastructure.Persistence;

public sealed class AccessFlowDbContext(DbContextOptions<AccessFlowDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();

    public DbSet<Resource> Resources => Set<Resource>();

    public DbSet<AccessRequest> AccessRequests => Set<AccessRequest>();

    public DbSet<AccessRequestHistoryEntry> AccessRequestHistory => Set<AccessRequestHistoryEntry>();

    public DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();

    public DbSet<RequestNumberSequence> RequestNumberSequences => Set<RequestNumberSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(builder =>
        {
            builder.HasKey(user => user.Id);
            builder.HasIndex(user => user.Email).IsUnique();
            builder.Property(user => user.Email).HasMaxLength(200);
            builder.Property(user => user.FullName).HasMaxLength(200);
            builder.Property(user => user.PasswordHash).HasMaxLength(500);
        });

        modelBuilder.Entity<Resource>(builder =>
        {
            builder.HasKey(resource => resource.Id);
            builder.HasIndex(resource => resource.Code).IsUnique();
            builder.HasIndex(resource => new { resource.IsActive, resource.Code });
            builder.Property(resource => resource.Code).HasMaxLength(50);
            builder.Property(resource => resource.Name).HasMaxLength(120);
            builder.Property(resource => resource.Description).HasMaxLength(400);
        });

        modelBuilder.Entity<AccessRequest>(builder =>
        {
            builder.HasKey(request => request.Id);
            builder.HasIndex(request => request.RequestNumber).IsUnique();
            builder.HasIndex(request => new { request.EmployeeId, request.Status, request.UpdatedAtUtc });
            builder.HasIndex(request => new { request.ResourceId, request.Status });
            builder.Ignore(request => request.History);
            builder.Property(request => request.RequestNumber).HasMaxLength(30);
            builder.Property(request => request.BusinessJustification).HasMaxLength(500);
            builder.Property(request => request.ReviewComment).HasMaxLength(500);
        });

        modelBuilder.Entity<AccessRequestHistoryEntry>(builder =>
        {
            builder.HasKey(entry => entry.Id);
            builder.HasIndex(entry => new { entry.AccessRequestId, entry.OccurredAtUtc });
            builder.Property(entry => entry.Action).HasMaxLength(100);
            builder.Property(entry => entry.Comment).HasMaxLength(500);
            builder.HasOne<AccessRequest>()
                .WithMany()
                .HasForeignKey(entry => entry.AccessRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLogEntry>(builder =>
        {
            builder.HasKey(entry => entry.Id);
            builder.HasIndex(entry => entry.OccurredAtUtc);
            builder.HasIndex(entry => new { entry.EntityType, entry.EntityId, entry.OccurredAtUtc });
            builder.Property(entry => entry.Action).HasMaxLength(100);
            builder.Property(entry => entry.EntityType).HasMaxLength(100);
            builder.Property(entry => entry.Details).HasMaxLength(1000);
        });

        modelBuilder.Entity<RequestNumberSequence>(builder =>
        {
            builder.HasKey(entry => entry.Name);
            builder.Property(entry => entry.Name).HasMaxLength(100);
        });
    }
}
