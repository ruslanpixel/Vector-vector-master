using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class IndirectCostsRatioDefaultInDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldDefaultValue: 1.2);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "IndirectCostsRatio_Ratio",
                table: "Projects",
                nullable: false,
                defaultValue: 1.2,
                oldClrType: typeof(double),
                oldDefaultValue: 0.0);
        }
    }
}
