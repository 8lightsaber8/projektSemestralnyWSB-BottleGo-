using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KaucjaGoProjektSemestralny.Migrations
{
    /// <inheritdoc />
    public partial class AddAcceptedAndRejectedQuantities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RejectedQuantity",
                table: "OrderItems",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectedQuantity",
                table: "OrderItems");
        }
    }
}
