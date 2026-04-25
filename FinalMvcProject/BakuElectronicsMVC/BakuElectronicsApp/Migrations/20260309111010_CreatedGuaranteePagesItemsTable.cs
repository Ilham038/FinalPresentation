using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class CreatedGuaranteePagesItemsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GuaranteePages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuaranteePages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GuaranteeItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuaranteePageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contnent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuaranteeItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuaranteeItems_GuaranteePages_GuaranteePageId",
                        column: x => x.GuaranteePageId,
                        principalTable: "GuaranteePages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GuaranteeItems_GuaranteePageId",
                table: "GuaranteeItems",
                column: "GuaranteePageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GuaranteeItems");

            migrationBuilder.DropTable(
                name: "GuaranteePages");
        }
    }
}
