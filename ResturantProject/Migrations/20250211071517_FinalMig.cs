using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturantProject.Migrations
{
    /// <inheritdoc />
    public partial class FinalMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbReservation");

            migrationBuilder.DropTable(
                name: "TbTabels");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbTabels",
                columns: table => new
                {
                    TableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    IsValiable = table.Column<bool>(type: "bit", nullable: false),
                    TabelNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbTabels", x => x.TableId);
                });

            migrationBuilder.CreateTable(
                name: "TbReservation",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableId = table.Column<int>(type: "int", nullable: false),
                    TbRegesterRegisterId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    NumberOfPeople = table.Column<int>(type: "int", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    RegisterId = table.Column<int>(type: "int", nullable: false),
                    Time = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbReservation", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_TbReservation_TbRegester_TbRegesterRegisterId",
                        column: x => x.TbRegesterRegisterId,
                        principalTable: "TbRegester",
                        principalColumn: "RegisterId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbReservation_TbTabels_TableId",
                        column: x => x.TableId,
                        principalTable: "TbTabels",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbReservation_TableId",
                table: "TbReservation",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReservation_TbRegesterRegisterId",
                table: "TbReservation",
                column: "TbRegesterRegisterId");
        }
    }
}
