using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kds1.Migrations
{
    /// <inheritdoc />
    public partial class SelectedDaysScheduleUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedDays",
                table: "UserPreferences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DayName",
                table: "Sessions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SelectedDays",
                table: "FitnessPrograms",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedDays",
                table: "UserPreferences");

            migrationBuilder.DropColumn(
                name: "DayName",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "SelectedDays",
                table: "FitnessPrograms");
        }
    }
}
