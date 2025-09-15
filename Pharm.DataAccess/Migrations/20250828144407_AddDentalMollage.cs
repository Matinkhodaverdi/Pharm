using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddDentalMollage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DentalMollages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    Ability = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MollageCategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DentalMollages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DentalMollages_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DentalMollages_MollageCategories_MollageCategoryId",
                        column: x => x.MollageCategoryId,
                        principalTable: "MollageCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MollageBreathings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    Ability = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MollageCategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MollageBreathings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MollageBreathings_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MollageBreathings_MollageCategories_MollageCategoryId",
                        column: x => x.MollageCategoryId,
                        principalTable: "MollageCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DentalMollages_BrandId",
                table: "DentalMollages",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_DentalMollages_MollageCategoryId",
                table: "DentalMollages",
                column: "MollageCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MollageBreathings_BrandId",
                table: "MollageBreathings",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_MollageBreathings_MollageCategoryId",
                table: "MollageBreathings",
                column: "MollageCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DentalMollages");

            migrationBuilder.DropTable(
                name: "MollageBreathings");
        }
    }
}
