using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStayRo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPoliceVerificationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PoliceVerificationStatus",
                table: "Enquiries",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PoliceVerificationStatus",
                table: "Enquiries");
        }
    }
}
