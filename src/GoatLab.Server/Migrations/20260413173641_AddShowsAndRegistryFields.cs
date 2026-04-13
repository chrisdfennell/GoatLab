using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoatLab.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddShowsAndRegistryFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Microchip",
                table: "Goats",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Registry",
                table: "Goats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ScrapieTag",
                table: "Goats",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TattooLeft",
                table: "Goats",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TattooRight",
                table: "Goats",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "FeedInventory",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LotNumber",
                table: "FeedInventory",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LinearAppraisals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GoatId = table.Column<int>(type: "INTEGER", nullable: false),
                    AppraisalDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Appraiser = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    GeneralAppearance = table.Column<int>(type: "INTEGER", nullable: true),
                    DairyCharacter = table.Column<int>(type: "INTEGER", nullable: true),
                    BodyCapacity = table.Column<int>(type: "INTEGER", nullable: true),
                    MammarySystem = table.Column<int>(type: "INTEGER", nullable: true),
                    FinalScore = table.Column<int>(type: "INTEGER", nullable: true),
                    Classification = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinearAppraisals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LinearAppraisals_Goats_GoatId",
                        column: x => x.GoatId,
                        principalTable: "Goats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShowRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GoatId = table.Column<int>(type: "INTEGER", nullable: false),
                    ShowDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ShowName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Class = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Placing = table.Column<int>(type: "INTEGER", nullable: true),
                    ClassSize = table.Column<int>(type: "INTEGER", nullable: true),
                    Awards = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Judge = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShowRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShowRecords_Goats_GoatId",
                        column: x => x.GoatId,
                        principalTable: "Goats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LinearAppraisals_GoatId",
                table: "LinearAppraisals",
                column: "GoatId");

            migrationBuilder.CreateIndex(
                name: "IX_ShowRecords_GoatId",
                table: "ShowRecords",
                column: "GoatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LinearAppraisals");

            migrationBuilder.DropTable(
                name: "ShowRecords");

            migrationBuilder.DropColumn(
                name: "Microchip",
                table: "Goats");

            migrationBuilder.DropColumn(
                name: "Registry",
                table: "Goats");

            migrationBuilder.DropColumn(
                name: "ScrapieTag",
                table: "Goats");

            migrationBuilder.DropColumn(
                name: "TattooLeft",
                table: "Goats");

            migrationBuilder.DropColumn(
                name: "TattooRight",
                table: "Goats");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "FeedInventory");

            migrationBuilder.DropColumn(
                name: "LotNumber",
                table: "FeedInventory");
        }
    }
}
