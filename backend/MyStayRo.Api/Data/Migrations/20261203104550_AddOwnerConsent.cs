using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStayRo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerConsent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OwnerConsents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ConsentVersion = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConsentTextSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WithdrawalRequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerConsents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwnerConsents_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OwnerConsents_OwnerId",
                table: "OwnerConsents",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerConsents_OwnerUserId",
                table: "OwnerConsents",
                column: "OwnerUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OwnerConsents");
        }
    }
}
