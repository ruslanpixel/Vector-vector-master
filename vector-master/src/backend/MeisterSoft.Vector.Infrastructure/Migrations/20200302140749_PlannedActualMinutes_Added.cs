using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class PlannedActualMinutes_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActualMinutes",
                table: "UserTaskRelations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlannedMinutes",
                table: "UserTaskRelations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "UserTaskRelations",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualMinutes",
                table: "UserTaskRelations");

            migrationBuilder.DropColumn(
                name: "PlannedMinutes",
                table: "UserTaskRelations");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserTaskRelations");
        }
    }
}
