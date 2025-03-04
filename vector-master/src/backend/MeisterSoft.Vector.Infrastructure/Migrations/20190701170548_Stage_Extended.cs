using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class Stage_Extended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TravelExpenses",
                table: "Stages",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkingGroupCosts",
                table: "Stages",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TravelExpenses",
                table: "Stages");

            migrationBuilder.DropColumn(
                name: "WorkingGroupCosts",
                table: "Stages");
        }
    }
}
