using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitmino.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFK_To_DailyLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_DailyLog_User_UserId",
                table: "DailyLog",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyLog_User_UserId",
                table: "DailyLog");
        }
    }
}
