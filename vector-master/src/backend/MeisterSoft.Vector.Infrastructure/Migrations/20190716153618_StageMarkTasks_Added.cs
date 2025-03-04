using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StageMarkTasks_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StageMarkId",
                table: "StageTasks",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StageTasks_StageMarkId",
                table: "StageTasks",
                column: "StageMarkId");

            migrationBuilder.AddForeignKey(
                name: "FK_StageTasks_StageMarks_StageMarkId",
                table: "StageTasks",
                column: "StageMarkId",
                principalTable: "StageMarks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StageTasks_StageMarks_StageMarkId",
                table: "StageTasks");

            migrationBuilder.DropIndex(
                name: "IX_StageTasks_StageMarkId",
                table: "StageTasks");

            migrationBuilder.DropColumn(
                name: "StageMarkId",
                table: "StageTasks");
        }
    }
}
