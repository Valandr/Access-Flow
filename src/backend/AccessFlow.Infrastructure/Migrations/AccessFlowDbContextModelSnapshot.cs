using System;
using AccessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AccessFlow.Infrastructure.Migrations;

[DbContext(typeof(AccessFlowDbContext))]
partial class AccessFlowDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("AccessFlow.Domain.Entities.AccessRequest", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uuid");

                b.Property<string>("BusinessJustification")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("character varying(500)");

                b.Property<DateTime>("CreatedAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.Property<Guid>("EmployeeId")
                    .HasColumnType("uuid");

                b.Property<string>("RequestNumber")
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnType("character varying(30)");

                b.Property<Guid>("ResourceId")
                    .HasColumnType("uuid");

                b.Property<string>("ReviewComment")
                    .HasMaxLength(500)
                    .HasColumnType("character varying(500)");

                b.Property<DateTime?>("ReviewedAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.Property<int>("Status")
                    .HasColumnType("integer");

                b.Property<DateTime?>("SubmittedAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.Property<DateTime>("UpdatedAtUtc")
                    .HasColumnType("timestamp with time zone");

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
                    .HasColumnType("uuid");

                b.Property<Guid>("AccessRequestId")
                    .HasColumnType("uuid");

                b.Property<string>("Action")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)");

                b.Property<string>("Comment")
                    .HasMaxLength(500)
                    .HasColumnType("character varying(500)");

                b.Property<int>("FromStatus")
                    .HasColumnType("integer");

                b.Property<DateTime>("OccurredAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.Property<int>("PerformedByRole")
                    .HasColumnType("integer");

                b.Property<Guid>("PerformedByUserId")
                    .HasColumnType("uuid");

                b.Property<int>("ToStatus")
                    .HasColumnType("integer");

                b.HasKey("Id");

                b.HasIndex("AccessRequestId", "OccurredAtUtc");

                b.ToTable("AccessRequestHistory");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.AuditLogEntry", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uuid");

                b.Property<string>("Action")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)");

                b.Property<int>("ActorRole")
                    .HasColumnType("integer");

                b.Property<Guid>("ActorUserId")
                    .HasColumnType("uuid");

                b.Property<string>("Details")
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnType("character varying(1000)");

                b.Property<Guid>("EntityId")
                    .HasColumnType("uuid");

                b.Property<string>("EntityType")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)");

                b.Property<DateTime>("OccurredAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.HasKey("Id");

                b.HasIndex("EntityType", "EntityId", "OccurredAtUtc");

                b.HasIndex("OccurredAtUtc");

                b.ToTable("AuditLogs");
            });

        modelBuilder.Entity("AccessFlow.Domain.Entities.Resource", b =>
            {
                b.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uuid");

                b.Property<string>("Code")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("character varying(50)");

                b.Property<DateTime>("CreatedAtUtc")
                    .HasColumnType("timestamp with time zone");

                b.Property<string>("Description")
                    .IsRequired()
                    .HasMaxLength(400)
                    .HasColumnType("character varying(400)");

                b.Property<bool>("IsActive")
                    .HasColumnType("boolean");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(120)
                    .HasColumnType("character varying(120)");

                b.Property<DateTime>("UpdatedAtUtc")
                    .HasColumnType("timestamp with time zone");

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
                    .HasColumnType("uuid");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("character varying(200)");

                b.Property<string>("FullName")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("character varying(200)");

                b.Property<string>("PasswordHash")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("character varying(500)");

                b.Property<int>("Role")
                    .HasColumnType("integer");

                b.HasKey("Id");

                b.HasIndex("Email")
                    .IsUnique();

                b.ToTable("Users");
            });

        modelBuilder.Entity("AccessFlow.Infrastructure.Persistence.RequestNumberSequence", b =>
            {
                b.Property<string>("Name")
                    .HasMaxLength(100)
                    .HasColumnType("character varying(100)");

                b.Property<int>("NextValue")
                    .HasColumnType("integer");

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
