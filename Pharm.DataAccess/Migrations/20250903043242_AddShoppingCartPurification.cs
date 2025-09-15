using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartPurification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartThermometers_Thermometers_PressureId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartThermometers_PressureId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropColumn(
                name: "PressureId",
                table: "ShoppingCartThermometers");

            migrationBuilder.CreateTable(
                name: "ShoppingCartFumigations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FumigationId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartFumigations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartFumigations_Fumigations_FumigationId",
                        column: x => x.FumigationId,
                        principalTable: "Fumigations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartOxygenGenerators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OxygenGeneratorId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartOxygenGenerators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartOxygenGenerators_OxygenGenerators_OxygenGeneratorId",
                        column: x => x.OxygenGeneratorId,
                        principalTable: "OxygenGenerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartPurifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurificationId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartPurifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartPurifications_Purifications_PurificationId",
                        column: x => x.PurificationId,
                        principalTable: "Purifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartThermometers_ThermometerId",
                table: "ShoppingCartThermometers",
                column: "ThermometerId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartFumigations_FumigationId",
                table: "ShoppingCartFumigations",
                column: "FumigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOxygenGenerators_OxygenGeneratorId",
                table: "ShoppingCartOxygenGenerators",
                column: "OxygenGeneratorId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartPurifications_PurificationId",
                table: "ShoppingCartPurifications",
                column: "PurificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartThermometers_Thermometers_ThermometerId",
                table: "ShoppingCartThermometers",
                column: "ThermometerId",
                principalTable: "Thermometers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartThermometers_Thermometers_ThermometerId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropTable(
                name: "ShoppingCartFumigations");

            migrationBuilder.DropTable(
                name: "ShoppingCartOxygenGenerators");

            migrationBuilder.DropTable(
                name: "ShoppingCartPurifications");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartThermometers_ThermometerId",
                table: "ShoppingCartThermometers");

            migrationBuilder.AddColumn<int>(
                name: "PressureId",
                table: "ShoppingCartThermometers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartThermometers_PressureId",
                table: "ShoppingCartThermometers",
                column: "PressureId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartThermometers_Thermometers_PressureId",
                table: "ShoppingCartThermometers",
                column: "PressureId",
                principalTable: "Thermometers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
