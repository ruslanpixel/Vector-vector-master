using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class DocumentSizeAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Size",
                table: "Documents",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql("UPDATE \"Documents\" SET \"Size\"=L.len FROM (SELECT LENGTH(\"Content\") AS len, \"Id\" FROM \"Documents\") AS L WHERE L.\"Id\" = \"Documents\".\"Id\"");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Size",
                table: "Documents");
        }
    }
}
