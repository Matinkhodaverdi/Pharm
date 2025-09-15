using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartWashingSet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartWashingSets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WashingSetId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartWashingSets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartWashingSets_WashingSets_WashingSetId",
                        column: x => x.WashingSetId,
                        principalTable: "WashingSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartWashingSets_WashingSetId",
                table: "ShoppingCartWashingSets",
                column: "WashingSetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartWashingSets");
        }
    }
}
