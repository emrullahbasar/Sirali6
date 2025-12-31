using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sıralı6.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddSocialMediasUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SocialMediaUrl",
                table: "SocialMedias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SocialMediaUrl",
                table: "SocialMedias");
        }
    }
}
