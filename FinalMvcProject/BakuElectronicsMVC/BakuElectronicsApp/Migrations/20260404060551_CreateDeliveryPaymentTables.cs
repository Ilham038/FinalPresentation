using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateDeliveryPaymentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeliveryPaymentPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryPaymentPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryPaymentItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsImageLeft = table.Column<bool>(type: "bit", nullable: false),
                    ShowReadMore = table.Column<bool>(type: "bit", nullable: false),
                    LinkText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tab = table.Column<int>(type: "int", nullable: false),
                    DeliveryPaymentPageId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryPaymentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeliveryPaymentItems_DeliveryPaymentPages_DeliveryPaymentPageId",
                        column: x => x.DeliveryPaymentPageId,
                        principalTable: "DeliveryPaymentPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryPaymentItems_DeliveryPaymentPageId",
                table: "DeliveryPaymentItems",
                column: "DeliveryPaymentPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryPaymentItems");

            migrationBuilder.DropTable(
                name: "DeliveryPaymentPages");
        }
    }
}
