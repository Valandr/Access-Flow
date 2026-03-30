using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessFlow.Infrastructure.Migrations;

public partial class InitialSqlServerSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AccessRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BusinessJustification = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReviewComment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccessRequests", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ActorRole = table.Column<int>(type: "int", nullable: false),
                OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RequestNumberSequences",
            columns: table => new
            {
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NextValue = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RequestNumberSequences", x => x.Name);
            });

        migrationBuilder.CreateTable(
            name: "Resources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Resources", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Role = table.Column<int>(type: "int", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AccessRequestHistory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccessRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PerformedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PerformedByRole = table.Column<int>(type: "int", nullable: false),
                OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                FromStatus = table.Column<int>(type: "int", nullable: false),
                ToStatus = table.Column<int>(type: "int", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccessRequestHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccessRequestHistory_AccessRequests_AccessRequestId",
                    column: x => x.AccessRequestId,
                    principalTable: "AccessRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccessRequestHistory_AccessRequestId_OccurredAtUtc",
            table: "AccessRequestHistory",
            columns: new[] { "AccessRequestId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_AccessRequests_EmployeeId_Status_UpdatedAtUtc",
            table: "AccessRequests",
            columns: new[] { "EmployeeId", "Status", "UpdatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_AccessRequests_RequestNumber",
            table: "AccessRequests",
            column: "RequestNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AccessRequests_ResourceId_Status",
            table: "AccessRequests",
            columns: new[] { "ResourceId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_EntityType_EntityId_OccurredAtUtc",
            table: "AuditLogs",
            columns: new[] { "EntityType", "EntityId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_OccurredAtUtc",
            table: "AuditLogs",
            column: "OccurredAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Resources_Code",
            table: "Resources",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Resources_IsActive_Code",
            table: "Resources",
            columns: new[] { "IsActive", "Code" });

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AccessRequestHistory");

        migrationBuilder.DropTable(
            name: "AuditLogs");

        migrationBuilder.DropTable(
            name: "RequestNumberSequences");

        migrationBuilder.DropTable(
            name: "Resources");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "AccessRequests");
    }
}
