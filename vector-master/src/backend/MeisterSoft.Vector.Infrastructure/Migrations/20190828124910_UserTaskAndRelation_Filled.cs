using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class UserTaskAndRelation_Filled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");

            migrationBuilder.Sql("INSERT INTO \"UserTasks\" (\"Id\", \"UserId\", \"TaskId\", \"CreatedById\", \"CreatedDate\", \"IsDeleted\") " +
                "SELECT uuid_generate_v4(), \"UserId\", \"TaskId\", CAST('00000000-0000-0000-0000-000000000000' AS uuid), MIN(\"CreatedDate\"), FALSE " +
                "FROM \"UserTaskRelations\" GROUP BY \"UserId\", \"TaskId\";");

            migrationBuilder.Sql("UPDATE \"UserTaskRelations\" AS utr " +
                "SET \"UserTaskId\"=(SELECT \"Id\" FROM \"UserTasks\" AS ut WHERE ut.\"UserId\"=utr.\"UserId\" AND ut.\"TaskId\"=utr.\"TaskId\" LIMIT 1);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
