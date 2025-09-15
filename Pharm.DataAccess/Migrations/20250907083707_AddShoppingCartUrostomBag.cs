using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartUrostomBag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartOstomyPastes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OstomyPasteId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartOstomyPastes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartOstomyPastes_OstomyPastes_OstomyPasteId",
                        column: x => x.OstomyPasteId,
                        principalTable: "OstomyPastes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartOstomyPowders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OstomyPowderId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartOstomyPowders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartOstomyPowders_OstomyPowders_OstomyPowderId",
                        column: x => x.OstomyPowderId,
                        principalTable: "OstomyPowders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartSutureThreads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SutureThreadId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartSutureThreads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartSutureThreads_SutureThreads_SutureThreadId",
                        column: x => x.SutureThreadId,
                        principalTable: "SutureThreads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartUrostomBags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrostomBagId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartUrostomBags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartUrostomBags_UrostomBags_UrostomBagId",
                        column: x => x.UrostomBagId,
                        principalTable: "UrostomBags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOstomyPastes_OstomyPasteId",
                table: "ShoppingCartOstomyPastes",
                column: "OstomyPasteId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOstomyPowders_OstomyPowderId",
                table: "ShoppingCartOstomyPowders",
                column: "OstomyPowderId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSutureThreads_SutureThreadId",
                table: "ShoppingCartSutureThreads",
                column: "SutureThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartUrostomBags_UrostomBagId",
                table: "ShoppingCartUrostomBags",
                column: "UrostomBagId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartOstomyPastes");

            migrationBuilder.DropTable(
                name: "ShoppingCartOstomyPowders");

            migrationBuilder.DropTable(
                name: "ShoppingCartSutureThreads");

            migrationBuilder.DropTable(
                name: "ShoppingCartUrostomBags");
        }
    }
}
