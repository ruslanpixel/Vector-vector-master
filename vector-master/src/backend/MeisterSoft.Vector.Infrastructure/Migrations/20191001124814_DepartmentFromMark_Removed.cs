using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class DepartmentFromMark_Removed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "Marks");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Marks",
                nullable: true);
        }
    }
}
