using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class UserTaskRelationIdToComment_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserTaskRelationId",
                table: "Comments",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserTaskRelationId",
                table: "Comments",
                column: "UserTaskRelationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_UserTaskRelations_UserTaskRelationId",
                table: "Comments",
                column: "UserTaskRelationId",
                principalTable: "UserTaskRelations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_UserTaskRelations_UserTaskRelationId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_UserTaskRelationId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "UserTaskRelationId",
                table: "Comments");
        }
    }
}
