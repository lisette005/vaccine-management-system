using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaccineManagement.Migrations
{
    public partial class InitSqlite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vaccines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    DosesRequired = table.Column<int>(type: "INTEGER", nullable: false),
                    DaysBetweenDoses = table.Column<int>(type: "INTEGER", nullable: true),
                    TotalDosesReceived = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalDosesLeft = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vaccines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    VaccineId = table.Column<int>(type: "INTEGER", nullable: false),
                    FirstDose = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SecondDose = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Vaccines_VaccineId",
                        column: x => x.VaccineId,
                        principalTable: "Vaccines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Vaccines",
                columns: new[] { "Id", "DaysBetweenDoses", "DosesRequired", "Name", "TotalDosesLeft", "TotalDosesReceived" },
                values: new object[] { 1, 21, 2, "Pfizer/BioNTech", 10000, 10000 });

            migrationBuilder.InsertData(
                table: "Vaccines",
                columns: new[] { "Id", "DaysBetweenDoses", "DosesRequired", "Name", "TotalDosesLeft", "TotalDosesReceived" },
                values: new object[] { 2, null, 1, "Johnson & Johnson", 5000, 5000 });

            migrationBuilder.InsertData(
                table: "Vaccines",
                columns: new[] { "Id", "DaysBetweenDoses", "DosesRequired", "Name", "TotalDosesLeft", "TotalDosesReceived" },
                values: new object[] { 3, 28, 2, "Moderna", 5, 8000 });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "FirstDose", "Name", "SecondDose", "VaccineId" },
                values: new object[] { 1, new DateTime(2021, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "John Doe", new DateTime(2021, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "FirstDose", "Name", "SecondDose", "VaccineId" },
                values: new object[] { 2, new DateTime(2021, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jane Doe", null, 1 });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "FirstDose", "Name", "SecondDose", "VaccineId" },
                values: new object[] { 3, new DateTime(2021, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tom Smith", null, 2 });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "FirstDose", "Name", "SecondDose", "VaccineId" },
                values: new object[] { 4, new DateTime(2021, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jim Lee", null, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_VaccineId",
                table: "Patients",
                column: "VaccineId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Vaccines");
        }
    }
}
