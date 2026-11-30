using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorFactoryWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSeparateTestCompletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AutoCompletedAt",
                table: "TestRuns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ManualCompletedAt",
                table: "TestRuns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE ""TestRuns""
                SET ""ManualCompletedAt"" = ""CompletedAt"",
                    ""AutoCompletedAt""   = ""CompletedAt""
                WHERE ""Status"" = 1 AND ""CompletedAt"" IS NOT NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AutoCompletedAt",
                table: "TestRuns");

            migrationBuilder.DropColumn(
                name: "ManualCompletedAt",
                table: "TestRuns");
        }
    }
}
