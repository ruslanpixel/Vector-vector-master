using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StageMarkParameterValue_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StageMarkParameterValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedById = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    StageMarkId = table.Column<Guid>(nullable: false),
                    MarkParameterId = table.Column<Guid>(nullable: false),
                    Value = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StageMarkParameterValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StageMarkParameterValues_MarkParameters_MarkParameterId",
                        column: x => x.MarkParameterId,
                        principalTable: "MarkParameters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StageMarkParameterValues_StageMarks_StageMarkId",
                        column: x => x.StageMarkId,
                        principalTable: "StageMarks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkParameterValues_MarkParameterId",
                table: "StageMarkParameterValues",
                column: "MarkParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkParameterValues_StageMarkId",
                table: "StageMarkParameterValues",
                column: "StageMarkId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StageMarkParameterValues");
        }
    }
}
