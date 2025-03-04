using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class Expense_Extended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CounterpartyId",
                table: "StageExpenses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StageExpenses_CounterpartyId",
                table: "StageExpenses",
                column: "CounterpartyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StageExpenses_Counterparties_CounterpartyId",
                table: "StageExpenses",
                column: "CounterpartyId",
                principalTable: "Counterparties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StageExpenses_Counterparties_CounterpartyId",
                table: "StageExpenses");

            migrationBuilder.DropIndex(
                name: "IX_StageExpenses_CounterpartyId",
                table: "StageExpenses");

            migrationBuilder.DropColumn(
                name: "CounterpartyId",
                table: "StageExpenses");
        }
    }
}
