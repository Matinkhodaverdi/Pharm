using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddAcupunctureNeedle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcupunctureNeedles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Width = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    CountryCategoryId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcupunctureNeedles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcupunctureNeedles_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AcupunctureNeedles_CountryCategories_CountryCategoryId",
                        column: x => x.CountryCategoryId,
                        principalTable: "CountryCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcupunctureNeedles_BrandId",
                table: "AcupunctureNeedles",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_AcupunctureNeedles_CountryCategoryId",
                table: "AcupunctureNeedles",
                column: "CountryCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AcupunctureNeedles");
        }
    }
}
