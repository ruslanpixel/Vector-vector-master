using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class ProjectPrimitives_Extended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChiefProjectEngineerFromCustomer",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractDate",
                table: "Projects",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ContractNumber",
                table: "Projects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerSupervisor",
                table: "Projects",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChiefProjectEngineerFromCustomer",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ContractDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ContractNumber",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CustomerSupervisor",
                table: "Projects");
        }
    }
}
