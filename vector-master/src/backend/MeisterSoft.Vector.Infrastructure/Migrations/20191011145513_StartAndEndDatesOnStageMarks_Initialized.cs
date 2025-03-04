using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StartAndEndDatesOnStageMarks_Initialized : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
            "UPDATE \"StageMarks\" AS sm " + 
            "SET \"StartDate\" = s.\"StartDate\", \"EndDate\" = s.\"EndDate\" " +
            "FROM \"Stages\" AS s "+
            "WHERE sm.\"StageId\" = s.\"Id\";");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
