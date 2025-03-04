using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class CreateByHardRemove : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "UserTeams");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "UserTaskRelations");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Timesheets");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "StageTeamRelations");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "StageTasks");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Stages");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "StageIncomes");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "StageExpenses");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "MethodPermissions");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "EnvironmentParameters");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "DocumentRelations");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "ControllerPermissions");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "CalendarDays");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "UserTeams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "UserTaskRelations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Timesheets",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Teams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "StageTeamRelations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "StageTasks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Stages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "StageIncomes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "StageExpenses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Roles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "RolePermissions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Permissions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "MethodPermissions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "EnvironmentParameters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Documents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "DocumentRelations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "ControllerPermissions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Comments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "CalendarDays",
                nullable: true);
        }
    }
}
