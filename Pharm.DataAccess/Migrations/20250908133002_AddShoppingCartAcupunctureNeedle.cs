using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartAcupunctureNeedle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartAcupunctureNeedles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcupunctureNeedleId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartAcupunctureNeedles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartAcupunctureNeedles_AcupunctureNeedles_AcupunctureNeedleId",
                        column: x => x.AcupunctureNeedleId,
                        principalTable: "AcupunctureNeedles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartAcupunctureNeedles_AcupunctureNeedleId",
                table: "ShoppingCartAcupunctureNeedles",
                column: "AcupunctureNeedleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartAcupunctureNeedles");
        }
    }
}
