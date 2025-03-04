using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class UserTaskRelationIdInComments_Filled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE \"Comments\" AS c SET \"UserTaskRelationId\"=(" +
                "SELECT utr.\"Id\" FROM \"UserTaskRelations\" AS utr " +
                "WHERE date_trunc('day', c.\"Date\")=date_trunc('day', utr.\"Date\") " +
                "AND c.\"CreatedForId\"=utr.\"UserId\" " +
                "AND c.\"TaskId\"=utr.\"TaskId\" " +
                "LIMIT 1);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
