using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddManufacturerAndMaterialMovementExtensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderMaterials_MaterialVariants_MaterialVariantId",
                table: "OrderMaterials");

            migrationBuilder.DropIndex(
                name: "IX_Units_ShortName",
                table: "Units");

            migrationBuilder.AlterColumn<decimal>(
                name: "StockQuantity",
                table: "MaterialVariants",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "MaterialVariants",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCost",
                table: "MaterialVariants",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "MaterialMovements",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "MaterialMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceivedByEmployeeId",
                table: "MaterialMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReleasedByEmployeeId",
                table: "MaterialMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestedByEmployeeId",
                table: "MaterialMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCost",
                table: "MaterialMovements",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "MaterialMovements",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    ManufacturerId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Country = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.ManufacturerId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Units_Name",
                table: "Units",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialVariants_ManufacturerId",
                table: "MaterialVariants",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_ManufacturerId",
                table: "MaterialMovements",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_OrderId",
                table: "MaterialMovements",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_ReceivedByEmployeeId",
                table: "MaterialMovements",
                column: "ReceivedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_ReleasedByEmployeeId",
                table: "MaterialMovements",
                column: "ReleasedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialMovements_RequestedByEmployeeId",
                table: "MaterialMovements",
                column: "RequestedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Manufacturers_Name",
                table: "Manufacturers",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_Employees_ReceivedByEmployeeId",
                table: "MaterialMovements",
                column: "ReceivedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_Employees_ReleasedByEmployeeId",
                table: "MaterialMovements",
                column: "ReleasedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_Employees_RequestedByEmployeeId",
                table: "MaterialMovements",
                column: "RequestedByEmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_Manufacturers_ManufacturerId",
                table: "MaterialMovements",
                column: "ManufacturerId",
                principalTable: "Manufacturers",
                principalColumn: "ManufacturerId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialMovements_Orders_OrderId",
                table: "MaterialMovements",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialVariants_Manufacturers_ManufacturerId",
                table: "MaterialVariants",
                column: "ManufacturerId",
                principalTable: "Manufacturers",
                principalColumn: "ManufacturerId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderMaterials_MaterialVariants_MaterialVariantId",
                table: "OrderMaterials",
                column: "MaterialVariantId",
                principalTable: "MaterialVariants",
                principalColumn: "MaterialVariantId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_Employees_ReceivedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_Employees_ReleasedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_Employees_RequestedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_Manufacturers_ManufacturerId",
                table: "MaterialMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialMovements_Orders_OrderId",
                table: "MaterialMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialVariants_Manufacturers_ManufacturerId",
                table: "MaterialVariants");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderMaterials_MaterialVariants_MaterialVariantId",
                table: "OrderMaterials");

            migrationBuilder.DropTable(
                name: "Manufacturers");

            migrationBuilder.DropIndex(
                name: "IX_Units_Name",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Name",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_MaterialVariants_ManufacturerId",
                table: "MaterialVariants");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_ManufacturerId",
                table: "MaterialMovements");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_OrderId",
                table: "MaterialMovements");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_ReceivedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_ReleasedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropIndex(
                name: "IX_MaterialMovements_RequestedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "MaterialVariants");

            migrationBuilder.DropColumn(
                name: "TotalCost",
                table: "MaterialVariants");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "ReceivedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "ReleasedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "RequestedByEmployeeId",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "TotalCost",
                table: "MaterialMovements");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "MaterialMovements");

            migrationBuilder.AlterColumn<int>(
                name: "StockQuantity",
                table: "MaterialVariants",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "MaterialMovements",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_Units_ShortName",
                table: "Units",
                column: "ShortName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderMaterials_MaterialVariants_MaterialVariantId",
                table: "OrderMaterials",
                column: "MaterialVariantId",
                principalTable: "MaterialVariants",
                principalColumn: "MaterialVariantId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
