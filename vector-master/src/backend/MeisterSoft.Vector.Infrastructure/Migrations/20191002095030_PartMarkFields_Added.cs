using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class PartMarkFields_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Index",
                table: "Marks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentMarkId",
                table: "Marks",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Marks_ParentMarkId",
                table: "Marks",
                column: "ParentMarkId");

            migrationBuilder.AddForeignKey(
                name: "FK_Marks_Marks_ParentMarkId",
                table: "Marks",
                column: "ParentMarkId",
                principalTable: "Marks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Marks_Marks_ParentMarkId",
                table: "Marks");

            migrationBuilder.DropIndex(
                name: "IX_Marks_ParentMarkId",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "Index",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "ParentMarkId",
                table: "Marks");
        }
    }
}
