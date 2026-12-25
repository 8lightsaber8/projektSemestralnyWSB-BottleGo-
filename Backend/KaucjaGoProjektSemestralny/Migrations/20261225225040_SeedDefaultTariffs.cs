using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KaucjaGoProjektSemestralny.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultTariffs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tariffs",
                columns: new[] { "Id", "Code", "MinimumItems", "MonthlyFee", "Name", "PickupFee" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "BASIC", 50, 0.00m, "Basic", 12.99m },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "PLUS", 20, 19.99m, "Plus", 7.99m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tariffs",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Tariffs",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
        }
    }
}
