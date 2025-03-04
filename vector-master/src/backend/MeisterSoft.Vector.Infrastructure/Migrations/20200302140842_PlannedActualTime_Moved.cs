using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class PlannedActualTime_Moved : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE \"UserTaskRelations\" AS utr " +
                "SET \"PlannedMinutes\" = t.\"PlannedHours\" * 60, " +
                    "\"ActualMinutes\" = t.\"ActualHours\" * 60, " +
                    "\"Status\"=CASE " +
                        "WHEN t.\"Status\"=0 THEN 'New' " +
                        "WHEN t.\"Status\"=1 THEN 'Accepted' " +
                        "WHEN t.\"Status\"=2 THEN 'Declined' " +
                        "ELSE '' " +
                        "END " +
                "FROM \"Timesheets\" AS t " +
                "WHERE utr.\"TimesheetId\" = t.\"Id\" ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
