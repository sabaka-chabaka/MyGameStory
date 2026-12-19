using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyGameStory.Data.Migrations;

/// <inheritdoc />
public partial class _20261219153721_DailyHoursAdditional : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DailyHours",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Hours = table.Column<int>(type: "INTEGER", nullable: false),
                GameId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DailyHours", x => x.Id);
                table.ForeignKey(
                    name: "FK_DailyHours_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DailyHours_GameId_Date",
            table: "DailyHours",
            columns: new[] { "GameId", "Date" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DailyHours");
    }
}
