using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class TemplateTaskIdToStageTask_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TemplateTaskId",
                table: "StageTasks",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StageTasks_TemplateTaskId",
                table: "StageTasks",
                column: "TemplateTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_StageTasks_TemplateTasks_TemplateTaskId",
                table: "StageTasks",
                column: "TemplateTaskId",
                principalTable: "TemplateTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StageTasks_TemplateTasks_TemplateTaskId",
                table: "StageTasks");

            migrationBuilder.DropIndex(
                name: "IX_StageTasks_TemplateTaskId",
                table: "StageTasks");

            migrationBuilder.DropColumn(
                name: "TemplateTaskId",
                table: "StageTasks");
        }
    }
}
