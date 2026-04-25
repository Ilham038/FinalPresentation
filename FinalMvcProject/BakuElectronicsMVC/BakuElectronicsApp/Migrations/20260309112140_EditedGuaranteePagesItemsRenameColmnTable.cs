using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class EditedGuaranteePagesItemsRenameColmnTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Contnent",
                table: "GuaranteeItems",
                newName: "Content");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Content",
                table: "GuaranteeItems",
                newName: "Contnent");
        }
    }
}
