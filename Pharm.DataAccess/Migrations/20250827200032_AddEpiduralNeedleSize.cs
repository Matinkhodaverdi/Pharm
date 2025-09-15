using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddEpiduralNeedleSize : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EpiduralNeedleSizes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EpiduralNeedleSizes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EpiduralNeedles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ability = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EpiduralNeedleSizeId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    CountryCategoryId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EpiduralNeedles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EpiduralNeedles_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EpiduralNeedles_CountryCategories_CountryCategoryId",
                        column: x => x.CountryCategoryId,
                        principalTable: "CountryCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EpiduralNeedles_EpiduralNeedleSizes_EpiduralNeedleSizeId",
                        column: x => x.EpiduralNeedleSizeId,
                        principalTable: "EpiduralNeedleSizes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EpiduralNeedles_BrandId",
                table: "EpiduralNeedles",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_EpiduralNeedles_CountryCategoryId",
                table: "EpiduralNeedles",
                column: "CountryCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_EpiduralNeedles_EpiduralNeedleSizeId",
                table: "EpiduralNeedles",
                column: "EpiduralNeedleSizeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EpiduralNeedles");

            migrationBuilder.DropTable(
                name: "EpiduralNeedleSizes");
        }
    }
}
