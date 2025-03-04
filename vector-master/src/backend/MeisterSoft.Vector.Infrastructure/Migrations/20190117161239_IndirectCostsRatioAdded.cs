using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class IndirectCostsRatioAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IndirectCostsRatio_Description",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IndirectCostsRatio_Description",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects");
        }
    }
}
