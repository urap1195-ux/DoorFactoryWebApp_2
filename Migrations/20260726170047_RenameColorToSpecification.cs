using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class RenameColorToSpecification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Color",
                table: "MaterialVariants",
                newName: "Specification");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialVariants_Color",
                table: "MaterialVariants",
                newName: "IX_MaterialVariants_Specification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Specification",
                table: "MaterialVariants",
                newName: "Color");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialVariants_Specification",
                table: "MaterialVariants",
                newName: "IX_MaterialVariants_Color");
        }
    }
}
