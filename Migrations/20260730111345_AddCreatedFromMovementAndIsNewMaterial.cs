using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedFromMovementAndIsNewMaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedFromMovementId",
                table: "MaterialVariants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsNewMaterial",
                table: "MaterialMovements",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialVariants_CreatedFromMovementId",
                table: "MaterialVariants",
                column: "CreatedFromMovementId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialVariants_MaterialMovements_CreatedFromMovementId",
                table: "MaterialVariants",
                column: "CreatedFromMovementId",
                principalTable: "MaterialMovements",
                principalColumn: "MaterialMovementId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialVariants_MaterialMovements_CreatedFromMovementId",
                table: "MaterialVariants");

            migrationBuilder.DropIndex(
                name: "IX_MaterialVariants_CreatedFromMovementId",
                table: "MaterialVariants");

            migrationBuilder.DropColumn(
                name: "CreatedFromMovementId",
                table: "MaterialVariants");

            migrationBuilder.DropColumn(
                name: "IsNewMaterial",
                table: "MaterialMovements");
        }
    }
}
