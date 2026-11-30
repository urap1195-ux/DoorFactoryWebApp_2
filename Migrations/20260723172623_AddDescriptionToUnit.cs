using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Units",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Units");
        }
    }
}
