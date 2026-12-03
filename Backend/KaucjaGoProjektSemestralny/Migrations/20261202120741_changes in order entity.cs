using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KaucjaGoProjektSemestralny.Migrations
{
    /// <inheritdoc />
    public partial class changesinorderentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcceptedQuantity",
                table: "OrderItems",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptedQuantity",
                table: "OrderItems");
        }
    }
}
