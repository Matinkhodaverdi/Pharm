using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartSlimmingBelts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartSlimmingBelts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlimmingBeltId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartSlimmingBelts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartSlimmingBelts_SlimmingBelts_SlimmingBeltId",
                        column: x => x.SlimmingBeltId,
                        principalTable: "SlimmingBelts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSlimmingBelts_SlimmingBeltId",
                table: "ShoppingCartSlimmingBelts",
                column: "SlimmingBeltId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartSlimmingBelts");
        }
    }
}
