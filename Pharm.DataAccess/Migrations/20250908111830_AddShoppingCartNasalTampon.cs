using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartNasalTampon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartNasalTampons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NasalTamponId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartNasalTampons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartNasalTampons_NasalTampons_NasalTamponId",
                        column: x => x.NasalTamponId,
                        principalTable: "NasalTampons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartNasalTampons_NasalTamponId",
                table: "ShoppingCartNasalTampons",
                column: "NasalTamponId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartNasalTampons");
        }
    }
}
