using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MeisterSoft.Vector.Infrastructure.Migrations
{
    public partial class ProjectContactsRelation_Added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomerManagerContactId",
                table: "Projects",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProjectContactRelations",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedById = table.Column<Guid>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ProjectId = table.Column<Guid>(nullable: false),
                    ContactId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectContactRelations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectContactRelations_Contact_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contact",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectContactRelations_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CustomerManagerContactId",
                table: "Projects",
                column: "CustomerManagerContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectContactRelations_ContactId",
                table: "ProjectContactRelations",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectContactRelations_ProjectId",
                table: "ProjectContactRelations",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Contact_CustomerManagerContactId",
                table: "Projects",
                column: "CustomerManagerContactId",
                principalTable: "Contact",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Contact_CustomerManagerContactId",
                table: "Projects");

            migrationBuilder.DropTable(
                name: "ProjectContactRelations");

            migrationBuilder.DropIndex(
                name: "IX_Projects_CustomerManagerContactId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CustomerManagerContactId",
                table: "Projects");
        }
    }
}
