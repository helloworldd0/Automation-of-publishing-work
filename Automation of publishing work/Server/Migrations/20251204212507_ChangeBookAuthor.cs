using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Automation_of_publishing_work.Migrations
{
    /// <inheritdoc />
    public partial class ChangeBookAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Books");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Books",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "ALr2938PUmZNnlmLWbrUi2WecA4osuZh9HmpAokhNQKYsaHFjqSPch5hJcuzF9j/3w==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Author",
                table: "Books");

            migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "AIaUVC0BVGFqXKklE7TikEeT8AZwHj81mRo2ZsQhoDsi/NHsbkwil6lY5KY8mU4YxQ==");
        }
    }
}
