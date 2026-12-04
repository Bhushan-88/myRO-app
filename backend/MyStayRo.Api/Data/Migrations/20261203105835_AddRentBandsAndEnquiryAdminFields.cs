using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStayRo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRentBandsAndEnquiryAdminFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminRemarks",
                table: "Enquiries",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusUpdatedAtUtc",
                table: "Enquiries",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RentBands",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    UnitType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    MinSizeSqFt = table.Column<int>(type: "int", nullable: true),
                    MaxSizeSqFt = table.Column<int>(type: "int", nullable: true),
                    Furnishing = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    MinRent = table.Column<int>(type: "int", nullable: false),
                    MaxRent = table.Column<int>(type: "int", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentBands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RentBands_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RentBands_ProjectId",
                table: "RentBands",
                column: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RentBands");

            migrationBuilder.DropColumn(
                name: "AdminRemarks",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedAtUtc",
                table: "Enquiries");
        }
    }
}
