using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Automation_of_publishing_work.Migrations
{
    /// <inheritdoc />
    public partial class AddAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FirstName", "LastName", "Login", "PasswordHash", "Patronymic", "Role" },
                values: new object[] { 1, "Главный", "Администратор", "admin", "AIaUVC0BVGFqXKklE7TikEeT8AZwHj81mRo2ZsQhoDsi/NHsbkwil6lY5KY8mU4YxQ==", "", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);
        }
    }
}
