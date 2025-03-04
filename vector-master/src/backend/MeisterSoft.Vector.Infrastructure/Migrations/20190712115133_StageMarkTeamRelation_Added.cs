using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StageMarkTeamRelation_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StageMarkTeamRelations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedById = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    StageMarkId = table.Column<Guid>(nullable: false),
                    TeamId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StageMarkTeamRelations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StageMarkTeamRelations_StageMarks_StageMarkId",
                        column: x => x.StageMarkId,
                        principalTable: "StageMarks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StageMarkTeamRelations_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkTeamRelations_StageMarkId",
                table: "StageMarkTeamRelations",
                column: "StageMarkId");

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkTeamRelations_TeamId",
                table: "StageMarkTeamRelations",
                column: "TeamId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StageMarkTeamRelations");
        }
    }
}
