using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class Income_Extended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "StageIncomes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "StageIncomes",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Prepayment",
                table: "StageIncomes",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "StageIncomes");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "StageIncomes");

            migrationBuilder.DropColumn(
                name: "Prepayment",
                table: "StageIncomes");
        }
    }
}
