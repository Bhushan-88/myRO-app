using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStayRo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceTicketsAndRenewals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RenewalNotes",
                table: "Tenancies",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RenewalOutcome",
                table: "Tenancies",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RenewalOutcomeRecordedAtUtc",
                table: "Tenancies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ServiceTickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TenancyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RaisedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RaisedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RaisedByRole = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    AssignedAdminUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedAdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AdminRemarks = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceTickets_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ServiceTickets_Tenancies_TenancyId",
                        column: x => x.TenancyId,
                        principalTable: "Tenancies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ServiceTickets_Users_AssignedAdminId",
                        column: x => x.AssignedAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ServiceTickets_Users_RaisedById",
                        column: x => x.RaisedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_AssignedAdminId",
                table: "ServiceTickets",
                column: "AssignedAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_PropertyId",
                table: "ServiceTickets",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_RaisedById",
                table: "ServiceTickets",
                column: "RaisedById");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_TenancyId",
                table: "ServiceTickets",
                column: "TenancyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "RenewalNotes",
                table: "Tenancies");

            migrationBuilder.DropColumn(
                name: "RenewalOutcome",
                table: "Tenancies");

            migrationBuilder.DropColumn(
                name: "RenewalOutcomeRecordedAtUtc",
                table: "Tenancies");
        }
    }
}
