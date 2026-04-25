using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class CreatedCorporateSalesCorporateSalesPhonesCorporateSalesEmailsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CorporateSales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BannerImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainHighlightText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdvantagesTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstAdvantage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondAdvantage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdAdvantage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BottomDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FooterHighlightText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorporateSales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CorporateSalesEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorporateSalesId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorporateSalesEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorporateSalesEmails_CorporateSales_CorporateSalesId",
                        column: x => x.CorporateSalesId,
                        principalTable: "CorporateSales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CorporateSalesPhones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorporateSalesId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorporateSalesPhones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorporateSalesPhones_CorporateSales_CorporateSalesId",
                        column: x => x.CorporateSalesId,
                        principalTable: "CorporateSales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CorporateSalesEmails_CorporateSalesId",
                table: "CorporateSalesEmails",
                column: "CorporateSalesId");

            migrationBuilder.CreateIndex(
                name: "IX_CorporateSalesPhones_CorporateSalesId",
                table: "CorporateSalesPhones",
                column: "CorporateSalesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CorporateSalesEmails");

            migrationBuilder.DropTable(
                name: "CorporateSalesPhones");

            migrationBuilder.DropTable(
                name: "CorporateSales");
        }
    }
}
