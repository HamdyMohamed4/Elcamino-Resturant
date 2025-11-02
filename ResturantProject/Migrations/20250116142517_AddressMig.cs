using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturantProject.Migrations
{
    /// <inheritdoc />
    public partial class AddressMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "TbOrders",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "TbOrders",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "TbOrders",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "TbOrders");

            migrationBuilder.DropColumn(
                name: "City",
                table: "TbOrders");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "TbOrders");
        }
    }
}
