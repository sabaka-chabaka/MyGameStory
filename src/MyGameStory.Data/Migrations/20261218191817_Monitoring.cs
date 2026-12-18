using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyGameStory.Data.Migrations;

/// <inheritdoc />
public partial class _20261218191817_Monitoring : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Hours",
            table: "Games",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Minutes",
            table: "Games",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Hours",
            table: "Games");

        migrationBuilder.DropColumn(
            name: "Minutes",
            table: "Games");
    }
}
