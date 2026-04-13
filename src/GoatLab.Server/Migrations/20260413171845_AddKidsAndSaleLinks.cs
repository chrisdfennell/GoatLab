using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoatLab.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddKidsAndSaleLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SaleId",
                table: "Transactions",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssistanceGiven",
                table: "KiddingRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "ColostrumGiven",
                table: "KiddingRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DamStatus",
                table: "KiddingRecords",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DifficultyScore",
                table: "KiddingRecords",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Kids",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KiddingRecordId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Gender = table.Column<int>(type: "INTEGER", nullable: false),
                    BirthWeightLbs = table.Column<double>(type: "REAL", nullable: true),
                    Presentation = table.Column<int>(type: "INTEGER", nullable: false),
                    Vigor = table.Column<int>(type: "INTEGER", nullable: false),
                    LinkedGoatId = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kids_Goats_LinkedGoatId",
                        column: x => x.LinkedGoatId,
                        principalTable: "Goats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Kids_KiddingRecords_KiddingRecordId",
                        column: x => x.KiddingRecordId,
                        principalTable: "KiddingRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kids_KiddingRecordId",
                table: "Kids",
                column: "KiddingRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_Kids_LinkedGoatId",
                table: "Kids",
                column: "LinkedGoatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kids");

            migrationBuilder.DropColumn(
                name: "SaleId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "AssistanceGiven",
                table: "KiddingRecords");

            migrationBuilder.DropColumn(
                name: "ColostrumGiven",
                table: "KiddingRecords");

            migrationBuilder.DropColumn(
                name: "DamStatus",
                table: "KiddingRecords");

            migrationBuilder.DropColumn(
                name: "DifficultyScore",
                table: "KiddingRecords");
        }
    }
}
