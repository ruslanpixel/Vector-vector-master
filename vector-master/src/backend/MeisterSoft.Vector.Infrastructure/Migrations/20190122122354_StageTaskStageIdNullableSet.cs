using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StageTaskStageIdNullableSet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StageTasks_Stages_StageId",
                table: "StageTasks");

            migrationBuilder.AlterColumn<Guid>(
                name: "StageId",
                table: "StageTasks",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddForeignKey(
                name: "FK_StageTasks_Stages_StageId",
                table: "StageTasks",
                column: "StageId",
                principalTable: "Stages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StageTasks_Stages_StageId",
                table: "StageTasks");

            migrationBuilder.AlterColumn<Guid>(
                name: "StageId",
                table: "StageTasks",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StageTasks_Stages_StageId",
                table: "StageTasks",
                column: "StageId",
                principalTable: "Stages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
