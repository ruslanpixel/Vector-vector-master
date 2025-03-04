using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class ProjectUsers_Filled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");
            migrationBuilder.Sql(
                "INSERT INTO \"ProjectUsers\" (\"Id\", \"CreatedById\", \"CreatedDate\", \"IsDeleted\", \"ProjectId\", \"UserId\", \"LastModifiedDate\", \"LastModifiedById\") " +
                "SELECT " +
                "uuid_generate_v4(), " +
                "CAST('00000000-0000-0000-0000-000000000000' AS uuid), " +
                "current_timestamp, " +
                "false, " +
                "\"Id\", " +
                "\"ManagerId\", " +
                "current_timestamp, " +
                "CAST('00000000-0000-0000-0000-000000000000' AS uuid) " +
                "FROM \"Projects\" WHERE \"ManagerId\" IS NOT NULL;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
