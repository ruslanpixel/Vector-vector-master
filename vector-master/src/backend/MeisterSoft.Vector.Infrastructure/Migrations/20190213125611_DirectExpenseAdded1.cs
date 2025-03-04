using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class DirectExpenseAdded1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DirectExpense_Projects_ProjectId",
                table: "DirectExpense");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DirectExpense",
                table: "DirectExpense");

            migrationBuilder.RenameTable(
                name: "DirectExpense",
                newName: "DirectExpenses");

            migrationBuilder.RenameIndex(
                name: "IX_DirectExpense_ProjectId",
                table: "DirectExpenses",
                newName: "IX_DirectExpenses_ProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DirectExpenses",
                table: "DirectExpenses",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DirectExpenses_Projects_ProjectId",
                table: "DirectExpenses",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DirectExpenses_Projects_ProjectId",
                table: "DirectExpenses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DirectExpenses",
                table: "DirectExpenses");

            migrationBuilder.RenameTable(
                name: "DirectExpenses",
                newName: "DirectExpense");

            migrationBuilder.RenameIndex(
                name: "IX_DirectExpenses_ProjectId",
                table: "DirectExpense",
                newName: "IX_DirectExpense_ProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DirectExpense",
                table: "DirectExpense",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DirectExpense_Projects_ProjectId",
                table: "DirectExpense",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
