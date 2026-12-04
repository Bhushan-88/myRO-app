using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStayRo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEnquiryAssignedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignedAdminId",
                table: "Enquiries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedAdminUserId",
                table: "Enquiries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enquiries_AssignedAdminId",
                table: "Enquiries",
                column: "AssignedAdminId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enquiries_Users_AssignedAdminId",
                table: "Enquiries",
                column: "AssignedAdminId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enquiries_Users_AssignedAdminId",
                table: "Enquiries");

            migrationBuilder.DropIndex(
                name: "IX_Enquiries_AssignedAdminId",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "AssignedAdminId",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "AssignedAdminUserId",
                table: "Enquiries");
        }
    }
}
