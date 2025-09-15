using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartEpiduralNeedle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartEpiduralNeedles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EpiduralNeedleId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartEpiduralNeedles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartEpiduralNeedles_EpiduralNeedles_EpiduralNeedleId",
                        column: x => x.EpiduralNeedleId,
                        principalTable: "EpiduralNeedles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartEpiduralNeedles_EpiduralNeedleId",
                table: "ShoppingCartEpiduralNeedles",
                column: "EpiduralNeedleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartEpiduralNeedles");
        }
    }
}
