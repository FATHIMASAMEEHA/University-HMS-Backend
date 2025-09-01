using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HMSProject.Migrations
{
    /// <inheritdoc />
    public partial class AddEventPlaceToNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Place",
                table: "Notifications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Time",
                table: "Notifications",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Place",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "Notifications");
        }
    }
}
