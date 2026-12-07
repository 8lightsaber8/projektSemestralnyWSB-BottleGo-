using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KaucjaGoProjektSemestralny.Migrations
{
    /// <inheritdoc />
    public partial class AddTariffs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Tariff_TariffId",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tariff",
                table: "Tariff");

            migrationBuilder.RenameTable(
                name: "Tariff",
                newName: "Tariffs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tariffs",
                table: "Tariffs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tariffs_TariffId",
                table: "Orders",
                column: "TariffId",
                principalTable: "Tariffs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Tariffs_TariffId",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tariffs",
                table: "Tariffs");

            migrationBuilder.RenameTable(
                name: "Tariffs",
                newName: "Tariff");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tariff",
                table: "Tariff",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tariff_TariffId",
                table: "Orders",
                column: "TariffId",
                principalTable: "Tariff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
