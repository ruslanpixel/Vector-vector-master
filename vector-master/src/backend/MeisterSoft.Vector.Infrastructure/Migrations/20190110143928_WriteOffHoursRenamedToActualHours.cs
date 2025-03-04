using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class WriteOffHoursRenamedToActualHours : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WriteOffHours",
                table: "UserTaskRelations",
                newName: "ActualHours");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActualHours",
                table: "UserTaskRelations",
                newName: "WriteOffHours");
        }
    }
}
