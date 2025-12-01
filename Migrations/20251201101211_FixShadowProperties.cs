using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MemLite.Migrations
{
    /// <inheritdoc />
    public partial class FixShadowProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewLogs_Users_UserId1",
                table: "ReviewLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewLogs_Words_WordId1",
                table: "ReviewLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_WordProgresses_Users_UserId1",
                table: "WordProgresses");

            migrationBuilder.DropIndex(
                name: "IX_WordProgresses_UserId1",
                table: "WordProgresses");

            migrationBuilder.DropIndex(
                name: "IX_ReviewLogs_UserId1",
                table: "ReviewLogs");

            migrationBuilder.DropIndex(
                name: "IX_ReviewLogs_WordId1",
                table: "ReviewLogs");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "WordProgresses");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "ReviewLogs");

            migrationBuilder.DropColumn(
                name: "WordId1",
                table: "ReviewLogs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId1",
                table: "WordProgresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId1",
                table: "ReviewLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WordId1",
                table: "ReviewLogs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WordProgresses_UserId1",
                table: "WordProgresses",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewLogs_UserId1",
                table: "ReviewLogs",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewLogs_WordId1",
                table: "ReviewLogs",
                column: "WordId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewLogs_Users_UserId1",
                table: "ReviewLogs",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewLogs_Words_WordId1",
                table: "ReviewLogs",
                column: "WordId1",
                principalTable: "Words",
                principalColumn: "WordId");

            migrationBuilder.AddForeignKey(
                name: "FK_WordProgresses_Users_UserId1",
                table: "WordProgresses",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
