using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class Formula_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Formula",
                table: "Marks",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFormulaEnabled",
                table: "Marks",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Formula",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "IsFormulaEnabled",
                table: "Marks");
        }
    }
}
