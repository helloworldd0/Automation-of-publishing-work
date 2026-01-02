using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Automation_of_publishing_work.Migrations
{
    /// <inheritdoc />
    public partial class AddRejectReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "AuthorWorks",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "AGmx2OUi1bmI9s04syB5ctRhg4Vs46WuMdkjPHI+gA1HYUIH+0a2AreY8J02VIq0vQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "AuthorWorks");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "ALr2938PUmZNnlmLWbrUi2WecA4osuZh9HmpAokhNQKYsaHFjqSPch5hJcuzF9j/3w==");
        }
    }
}
