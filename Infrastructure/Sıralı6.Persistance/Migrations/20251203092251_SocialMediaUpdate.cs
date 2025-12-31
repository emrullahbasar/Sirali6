using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sıralı6.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class SocialMediaUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SocialMediaIconUrl",
                table: "SocialMedias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SocialMediaIconUrl",
                table: "SocialMedias");
        }
    }
}
