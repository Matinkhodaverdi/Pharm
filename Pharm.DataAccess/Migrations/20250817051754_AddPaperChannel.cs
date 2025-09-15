using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddPaperChannel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedicalInstruments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Afshana = table.Column<int>(type: "int", nullable: false),
                    Diluted = table.Column<int>(type: "int", nullable: false),
                    Emollient = table.Column<int>(type: "int", nullable: false),
                    Alcohol = table.Column<int>(type: "int", nullable: false),
                    Volume = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeCategoryId = table.Column<int>(type: "int", nullable: false),
                    SuitableFor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    CountryCategoryId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalInstruments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalInstruments_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalInstruments_CountryCategories_CountryCategoryId",
                        column: x => x.CountryCategoryId,
                        principalTable: "CountryCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalInstruments_TypeCategories_TypeCategoryId",
                        column: x => x.TypeCategoryId,
                        principalTable: "TypeCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaperChannels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaperChannels", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalInstruments_BrandId",
                table: "MedicalInstruments",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalInstruments_CountryCategoryId",
                table: "MedicalInstruments",
                column: "CountryCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalInstruments_TypeCategoryId",
                table: "MedicalInstruments",
                column: "TypeCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalInstruments");

            migrationBuilder.DropTable(
                name: "PaperChannels");
        }
    }
}
