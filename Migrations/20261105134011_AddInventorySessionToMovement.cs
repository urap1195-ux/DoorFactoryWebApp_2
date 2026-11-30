using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddInventorySessionToMovement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InventorySessionId",
                table: "MaterialMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_InventorySessionId",
                table: "MaterialMovements",
                column: "InventorySessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_InventorySessions_InventorySessionId",
                table: "MaterialMovements",
                column: "InventorySessionId",
                principalTable: "InventorySessions",
                principalColumn: "InventorySessionId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_InventorySessions_InventorySessionId",
                table: "MaterialMovements");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_InventorySessionId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "InventorySessionId",
                table: "MaterialMovements");
        }
    }
}
