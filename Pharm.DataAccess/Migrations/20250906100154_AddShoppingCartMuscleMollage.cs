using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddShoppingCartMuscleMollage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShoppingCartDentalMollages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DentalMollageId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartDentalMollages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartDentalMollages_DentalMollages_DentalMollageId",
                        column: x => x.DentalMollageId,
                        principalTable: "DentalMollages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartEyeMollages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EyeMollageId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartEyeMollages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartEyeMollages_EyeMollages_EyeMollageId",
                        column: x => x.EyeMollageId,
                        principalTable: "EyeMollages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartMollageBreathings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MollageBreathingId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartMollageBreathings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartMollageBreathings_MollageBreathings_MollageBreathingId",
                        column: x => x.MollageBreathingId,
                        principalTable: "MollageBreathings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartMuscleMollages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MuscleMollageId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartMuscleMollages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartMuscleMollages_MuscleMollages_MuscleMollageId",
                        column: x => x.MuscleMollageId,
                        principalTable: "MuscleMollages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartDentalMollages_DentalMollageId",
                table: "ShoppingCartDentalMollages",
                column: "DentalMollageId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartEyeMollages_EyeMollageId",
                table: "ShoppingCartEyeMollages",
                column: "EyeMollageId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMollageBreathings_MollageBreathingId",
                table: "ShoppingCartMollageBreathings",
                column: "MollageBreathingId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMuscleMollages_MuscleMollageId",
                table: "ShoppingCartMuscleMollages",
                column: "MuscleMollageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartDentalMollages");

            migrationBuilder.DropTable(
                name: "ShoppingCartEyeMollages");

            migrationBuilder.DropTable(
                name: "ShoppingCartMollageBreathings");

            migrationBuilder.DropTable(
                name: "ShoppingCartMuscleMollages");
        }
    }
}
