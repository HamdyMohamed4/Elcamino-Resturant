using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturantProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderDetailsRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrderDetails_TbMenus_ItemsId",
                table: "TbOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_TbOrderDetails_TbMenus_MenuListItemsId",
                table: "TbOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_TbOrderDetails_ItemsId",
                table: "TbOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_TbOrderDetails_MenuListItemsId",
                table: "TbOrderDetails");

            migrationBuilder.DropColumn(
                name: "MenuListItemsId",
                table: "TbOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "MenuListId",
                table: "TbOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbOrderDetails_MenuListId",
                table: "TbOrderDetails",
                column: "MenuListId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrderDetails_TbMenus_MenuListId",
                table: "TbOrderDetails",
                column: "MenuListId",
                principalTable: "TbMenus",
                principalColumn: "ItemsId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrderDetails_TbMenus_MenuListId",
                table: "TbOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_TbOrderDetails_MenuListId",
                table: "TbOrderDetails");

            migrationBuilder.DropColumn(
                name: "MenuListId",
                table: "TbOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "MenuListItemsId",
                table: "TbOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbOrderDetails_ItemsId",
                table: "TbOrderDetails",
                column: "ItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrderDetails_MenuListItemsId",
                table: "TbOrderDetails",
                column: "MenuListItemsId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrderDetails_TbMenus_ItemsId",
                table: "TbOrderDetails",
                column: "ItemsId",
                principalTable: "TbMenus",
                principalColumn: "ItemsId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrderDetails_TbMenus_MenuListItemsId",
                table: "TbOrderDetails",
                column: "MenuListItemsId",
                principalTable: "TbMenus",
                principalColumn: "ItemsId");
        }
    }
}
