using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class CreatedCustomerCardsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermsTabTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneralTabTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FeatureIcon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FeatureText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermsContentTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TermsItems = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneralContentTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneralItems = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerCards", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerCards");
        }
    }
}
