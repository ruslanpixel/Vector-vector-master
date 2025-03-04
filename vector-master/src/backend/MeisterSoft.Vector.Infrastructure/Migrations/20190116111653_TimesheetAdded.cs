using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class TimesheetAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TimesheetId",
                table: "UserTaskRelations",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Timesheets",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreateBy = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    PlannedHours = table.Column<int>(nullable: false),
                    ActualHours = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Timesheets", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTaskRelations_TimesheetId",
                table: "UserTaskRelations",
                column: "TimesheetId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserTaskRelations_Timesheets_TimesheetId",
                table: "UserTaskRelations",
                column: "TimesheetId",
                principalTable: "Timesheets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTaskRelations_Timesheets_TimesheetId",
                table: "UserTaskRelations");

            migrationBuilder.DropTable(
                name: "Timesheets");

            migrationBuilder.DropIndex(
                name: "IX_UserTaskRelations_TimesheetId",
                table: "UserTaskRelations");

            migrationBuilder.DropColumn(
                name: "TimesheetId",
                table: "UserTaskRelations");
        }
    }
}
