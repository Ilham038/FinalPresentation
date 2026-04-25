using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakuElectronicsApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveVideoPathFromYoutubeReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoPath",
                table: "YoutubeReviews");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoPath",
                table: "YoutubeReviews",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
