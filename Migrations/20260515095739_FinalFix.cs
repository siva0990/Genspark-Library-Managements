using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    public partial class FinalFix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "Members",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Email", "FullName", "JoinedDate", "MembershipType", "Password", "PhoneNumber", "Role", "Status", "Username" },
                values: new object[] { 999, "", "System Administrator", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "361c4b7899663d917833503f9f38f4d9f67a6d8995574585141f0212f43d043c", "", 0, 0, "admin" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 999);

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Members");
        }
    }
}
