using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kds1.Migrations
{
    /// <inheritdoc />
    public partial class WeeklyDaysUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeeklyHours",
                table: "UserPreferences",
                newName: "WeeklyDays");

            migrationBuilder.RenameColumn(
                name: "WeeklyHours",
                table: "FitnessPrograms",
                newName: "WeeklyDays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeeklyDays",
                table: "UserPreferences",
                newName: "WeeklyHours");

            migrationBuilder.RenameColumn(
                name: "WeeklyDays",
                table: "FitnessPrograms",
                newName: "WeeklyHours");
        }
    }
}
