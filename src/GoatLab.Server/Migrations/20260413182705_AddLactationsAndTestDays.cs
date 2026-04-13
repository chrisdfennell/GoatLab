using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GoatLab.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddLactationsAndTestDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lactations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GoatId = table.Column<int>(type: "INTEGER", nullable: false),
                    FreshenDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DryOffDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KiddingRecordId = table.Column<int>(type: "INTEGER", nullable: true),
                    LactationNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lactations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lactations_Goats_GoatId",
                        column: x => x.GoatId,
                        principalTable: "Goats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lactations_KiddingRecords_KiddingRecordId",
                        column: x => x.KiddingRecordId,
                        principalTable: "KiddingRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MilkTestDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LactationId = table.Column<int>(type: "INTEGER", nullable: false),
                    GoatId = table.Column<int>(type: "INTEGER", nullable: false),
                    TestDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AmLbs = table.Column<double>(type: "REAL", nullable: true),
                    PmLbs = table.Column<double>(type: "REAL", nullable: true),
                    TotalLbs = table.Column<double>(type: "REAL", nullable: false),
                    ButterfatPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    ProteinPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    SomaticCellCount = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MilkTestDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MilkTestDays_Lactations_LactationId",
                        column: x => x.LactationId,
                        principalTable: "Lactations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lactations_GoatId_FreshenDate",
                table: "Lactations",
                columns: new[] { "GoatId", "FreshenDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Lactations_KiddingRecordId",
                table: "Lactations",
                column: "KiddingRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_MilkTestDays_LactationId",
                table: "MilkTestDays",
                column: "LactationId");

            migrationBuilder.CreateIndex(
                name: "IX_MilkTestDays_TestDate",
                table: "MilkTestDays",
                column: "TestDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MilkTestDays");

            migrationBuilder.DropTable(
                name: "Lactations");
        }
    }
}
