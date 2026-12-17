using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyGameStory.Data.Migrations;

/// <inheritdoc />
public partial class _20261217205115_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false, defaultValue: ""),
                PhotoPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false, defaultValue: ""),
                Rating = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                Comment = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false, defaultValue: ""),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false, defaultValue: "NotStarted"),
                ExePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false, defaultValue: "")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Games", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Games_Title",
            table: "Games",
            column: "Title");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Games");
    }
}
