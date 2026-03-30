using System;
using AccessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace AccessFlow.Infrastructure.Migrations;

[DbContext(typeof(AccessFlowDbContext))]
partial class AccessFlowDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("AccessFlow.Domain.Entities.AccessRequest", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("BusinessJustification")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<DateTime>("CreatedAtUtc")
                    .HasColumnType("datetime2");

                b.Property<Guid>("EmployeeId")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("RequestNumber")
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnType("nvarchar(30)");

                b.Property<Guid>("ResourceId")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("ReviewComment")
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<DateTime?>("ReviewedAtUtc")
                    .HasColumnType("datetime2");

                b.Property<int>("Status")
                    .HasColumnType("int");

                b.Property<DateTime?>("SubmittedAtUtc")
                    .HasColumnType("datetime2");

                b.Property<DateTime>("UpdatedAtUtc")
                    .HasColumnType("datetime2");

                b.HasKey("Id");

                b.HasIndex("EmployeeId", "Status", "UpdatedAtUtc");

                b.HasIndex("RequestNumber")
                    .IsUnique();

                b.HasIndex("ResourceId", "Status");

                b.ToTable("AccessRequests");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.AccessRequestHistoryEntry", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                b.Property<Guid>("AccessRequestId")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Action")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<string>("Comment")
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<int>("FromStatus")
                    .HasColumnType("int");

                b.Property<DateTime>("OccurredAtUtc")
                    .HasColumnType("datetime2");

                b.Property<int>("PerformedByRole")
                    .HasColumnType("int");

                b.Property<Guid>("PerformedByUserId")
                    .HasColumnType("uniqueidentifier");

                b.Property<int>("ToStatus")
                    .HasColumnType("int");

                b.HasKey("Id");

                b.HasIndex("AccessRequestId", "OccurredAtUtc");

                b.ToTable("AccessRequestHistory");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.AuditLogEntry", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Action")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<int>("ActorRole")
                    .HasColumnType("int");

                b.Property<Guid>("ActorUserId")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Details")
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnType("nvarchar(1000)");

                b.Property<Guid>("EntityId")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("EntityType")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<DateTime>("OccurredAtUtc")
                    .HasColumnType("datetime2");

                b.HasKey("Id");

                b.HasIndex("EntityType", "EntityId", "OccurredAtUtc");

                b.HasIndex("OccurredAtUtc");

                b.ToTable("AuditLogs");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.Resource", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Code")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("nvarchar(50)");

                b.Property<DateTime>("CreatedAtUtc")
                    .HasColumnType("datetime2");

                b.Property<string>("Description")
                    .IsRequired()
                    .HasMaxLength(400)
                    .HasColumnType("nvarchar(400)");

                b.Property<bool>("IsActive")
                    .HasColumnType("bit");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(120)
                    .HasColumnType("nvarchar(120)");

                b.Property<DateTime>("UpdatedAtUtc")
                    .HasColumnType("datetime2");

                b.HasKey("Id");

                b.HasIndex("Code")
                    .IsUnique();

                b.HasIndex("IsActive", "Code");

                b.ToTable("Resources");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.UserAccount", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("FullName")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<string>("PasswordHash")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<int>("Role")
                    .HasColumnType("int");

                b.HasKey("Id");

                b.HasIndex("Email")
                    .IsUnique();

                b.ToTable("Users");
            });

        modelBuilder.Entity("AccessFlow.Infrastructure.Persistence.RequestNumberSequence", b =>
            {
                b.Property<string>("Name")
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<int>("NextValue")
                    .HasColumnType("int");

                b.HasKey("Name");

                b.ToTable("RequestNumberSequences");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.AccessRequestHistoryEntry", b =>
            {
                b.HasOne("AccessFlow.Domain.Entities.AccessRequest", null)
                    .WithMany()
                    .HasForeignKey("AccessRequestId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
#pragma warning restore 612, 618
    }
}
