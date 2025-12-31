using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sıralı6.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class mig_update_author_columns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Authors",
                newName: "AuthorName");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Authors",
                newName: "AuthorImageUrl");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Authors",
                newName: "AuthorDescription");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuthorName",
                table: "Authors",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "AuthorImageUrl",
                table: "Authors",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "AuthorDescription",
                table: "Authors",
                newName: "Description");
        }
    }
}
