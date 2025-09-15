using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartGlove : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartGloves",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GloveId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartGloves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartGloves_Gloves_GloveId",
                        column: x => x.GloveId,
                        principalTable: "Gloves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartHandSanitizers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HandSanitizerId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartHandSanitizers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartHandSanitizers_HandSanitizers_HandSanitizerId",
                        column: x => x.HandSanitizerId,
                        principalTable: "HandSanitizers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartLatexes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LatexId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartLatexes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartLatexes_Latexes_LatexId",
                        column: x => x.LatexId,
                        principalTable: "Latexes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartNitriles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NitrileId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartNitriles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartNitriles_Nitriles_NitrileId",
                        column: x => x.NitrileId,
                        principalTable: "Nitriles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartGloves_GloveId",
                table: "ShoppingCartGloves",
                column: "GloveId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartHandSanitizers_HandSanitizerId",
                table: "ShoppingCartHandSanitizers",
                column: "HandSanitizerId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartLatexes_LatexId",
                table: "ShoppingCartLatexes",
                column: "LatexId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartNitriles_NitrileId",
                table: "ShoppingCartNitriles",
                column: "NitrileId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartGloves");

            migrationBuilder.DropTable(
                name: "ShoppingCartHandSanitizers");

            migrationBuilder.DropTable(
                name: "ShoppingCartLatexes");

            migrationBuilder.DropTable(
                name: "ShoppingCartNitriles");
        }
    }
}
