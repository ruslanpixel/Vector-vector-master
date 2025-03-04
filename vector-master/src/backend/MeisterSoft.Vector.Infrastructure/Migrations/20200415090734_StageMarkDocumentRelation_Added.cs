using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class StageMarkDocumentRelation_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StageMarkDocumentRelation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedById = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DocumentId = table.Column<Guid>(nullable: false),
                    StageMarkId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StageMarkDocumentRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StageMarkDocumentRelation_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StageMarkDocumentRelation_StageMarks_StageMarkId",
                        column: x => x.StageMarkId,
                        principalTable: "StageMarks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkDocumentRelation_DocumentId",
                table: "StageMarkDocumentRelation",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_StageMarkDocumentRelation_StageMarkId",
                table: "StageMarkDocumentRelation",
                column: "StageMarkId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StageMarkDocumentRelation");
        }
    }
}
