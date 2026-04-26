using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Streamline.Api.Modules.Users.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameIsCreator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isCreator",
                table: "AspNetUsers",
                newName: "IsCreator");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsCreator",
                table: "AspNetUsers",
                newName: "isCreator");
        }
    }
}
