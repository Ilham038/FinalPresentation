using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class DeletedSecondDescProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SecondDescription",
                table: "CorporateSales");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SecondDescription",
                table: "CorporateSales",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
