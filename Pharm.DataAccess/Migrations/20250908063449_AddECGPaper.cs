using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    public partial class AddECGPaper : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ECGPapers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ability = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PaperChannelId = table.Column<int>(type: "int", nullable: false),
                    Length = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Width = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    CountryCategoryId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ECGPapers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ECGPapers_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ECGPapers_CountryCategories_CountryCategoryId",
                        column: x => x.CountryCategoryId,
                        principalTable: "CountryCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ECGPapers_PaperChannels_PaperChannelId",
                        column: x => x.PaperChannelId,
                        principalTable: "PaperChannels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartECGPapers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ECGPaperId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartECGPapers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartECGPapers_ECGPapers_ECGPaperId",
                        column: x => x.ECGPaperId,
                        principalTable: "ECGPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ECGPapers_BrandId",
                table: "ECGPapers",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ECGPapers_CountryCategoryId",
                table: "ECGPapers",
                column: "CountryCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ECGPapers_PaperChannelId",
                table: "ECGPapers",
                column: "PaperChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartECGPapers_ECGPaperId",
                table: "ShoppingCartECGPapers",
                column: "ECGPaperId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShoppingCartECGPapers");

            migrationBuilder.DropTable(
                name: "ECGPapers");
        }
    }
}
