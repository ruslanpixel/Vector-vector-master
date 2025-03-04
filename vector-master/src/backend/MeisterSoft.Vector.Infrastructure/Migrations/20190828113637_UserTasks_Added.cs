using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class UserTasks_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserTaskId",
                table: "UserTaskRelations",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedById = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    TaskId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTasks_StageTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "StageTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTaskRelations_UserTaskId",
                table: "UserTaskRelations",
                column: "UserTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTasks_TaskId",
                table: "UserTasks",
                column: "TaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTaskRelations_UserTasks_UserTaskId",
                table: "UserTaskRelations",
                column: "UserTaskId",
                principalTable: "UserTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTaskRelations_UserTasks_UserTaskId",
                table: "UserTaskRelations");

            migrationBuilder.DropTable(
                name: "UserTasks");

            migrationBuilder.DropIndex(
                name: "IX_UserTaskRelations_UserTaskId",
                table: "UserTaskRelations");

            migrationBuilder.DropColumn(
                name: "UserTaskId",
                table: "UserTaskRelations");
        }
    }
}
