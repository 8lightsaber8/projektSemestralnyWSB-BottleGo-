using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KaucjaGoProjektSemestralny.Migrations
{
    /// <inheritdoc />
    public partial class AddTarifToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LedgerEntries_Users_UserId",
                table: "LedgerEntries");

            migrationBuilder.AddColumn<decimal>(
                name: "PickupFee",
                table: "Orders",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TariffFee",
                table: "Orders",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TariffId",
                table: "Orders",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "LedgerEntries",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateTable(
                name: "Tariff",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MonthlyFee = table.Column<decimal>(type: "numeric", nullable: false),
                    PickupFee = table.Column<decimal>(type: "numeric", nullable: false),
                    MinimumItems = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tariff", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TariffId",
                table: "Orders",
                column: "TariffId");

            migrationBuilder.AddForeignKey(
                name: "FK_LedgerEntries_Users_UserId",
                table: "LedgerEntries",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tariff_TariffId",
                table: "Orders",
                column: "TariffId",
                principalTable: "Tariff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LedgerEntries_Users_UserId",
                table: "LedgerEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Tariff_TariffId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "Tariff");

            migrationBuilder.DropIndex(
                name: "IX_Orders_TariffId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PickupFee",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TariffFee",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TariffId",
                table: "Orders");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "LedgerEntries",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LedgerEntries_Users_UserId",
                table: "LedgerEntries",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
