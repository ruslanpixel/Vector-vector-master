using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class IndirectCostsRatioRequiredDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects",
                nullable: false,
                defaultValue: 1.2);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects");
        }
    }
}
