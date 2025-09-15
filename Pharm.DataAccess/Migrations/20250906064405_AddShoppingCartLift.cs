using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartLift : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartLifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LiftId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartLifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartLifts_Lifts_LiftId",
                        column: x => x.LiftId,
                        principalTable: "Lifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartPhysiotherapies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhysiotherapyId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartPhysiotherapies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartPhysiotherapies_Physiotherapies_PhysiotherapyId",
                        column: x => x.PhysiotherapyId,
                        principalTable: "Physiotherapies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartTiolets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TioletId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartTiolets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartTiolets_Tiolets_TioletId",
                        column: x => x.TioletId,
                        principalTable: "Tiolets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartLifts_LiftId",
                table: "ShoppingCartLifts",
                column: "LiftId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartPhysiotherapies_PhysiotherapyId",
                table: "ShoppingCartPhysiotherapies",
                column: "PhysiotherapyId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartTiolets_TioletId",
                table: "ShoppingCartTiolets",
                column: "TioletId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartLifts");

            migrationBuilder.DropTable(
                name: "ShoppingCartPhysiotherapies");

            migrationBuilder.DropTable(
                name: "ShoppingCartTiolets");
        }
    }
}
