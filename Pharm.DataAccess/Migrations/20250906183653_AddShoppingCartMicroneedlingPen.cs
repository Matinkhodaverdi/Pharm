using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartMicroneedlingPen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartMicroneedlingPens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MicroneedlingPenId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartMicroneedlingPens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartMicroneedlingPens_MicroneedlingPens_MicroneedlingPenId",
                        column: x => x.MicroneedlingPenId,
                        principalTable: "MicroneedlingPens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMicroneedlingPens_MicroneedlingPenId",
                table: "ShoppingCartMicroneedlingPens",
                column: "MicroneedlingPenId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartMicroneedlingPens");
        }
    }
}
