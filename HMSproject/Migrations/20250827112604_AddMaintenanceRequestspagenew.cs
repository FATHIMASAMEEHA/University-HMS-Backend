using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HMSProject.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceRequestspagenew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HelpdeskContact",
                table: "MaintenanceRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HelpdeskContact",
                table: "MaintenanceRequests");
        }
    }
}
