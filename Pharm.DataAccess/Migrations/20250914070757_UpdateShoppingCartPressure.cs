using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharm.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateShoppingCartPressure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartWheelchairs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartWashingSets",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartUrostomBags",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartTrollies",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartTiolets",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartThermometers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartSutureThreads",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartSurgicalBras",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartSurfaces",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartSlimmingBelts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartScales",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartPurifications",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartProsthesises",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartPressures",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartPhysiotherapies",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartOxygenGenerators",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartOstomyPowders",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartOstomyPastes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartOptometries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartNitriles",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartNasalTampons",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartMuscleMollages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartMollageBreathings",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartMassages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartLifts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartLatexes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartHandSanitizers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartGloves",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "shoppingCartGenSurgeries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartFumigations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartEyeMollages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartECGPapers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartDentalMollages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartBloodSugars",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartBeds",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "ShoppingCartAbslangs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartWheelchairs_ApplicationUserId",
                table: "ShoppingCartWheelchairs",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartWashingSets_ApplicationUserId",
                table: "ShoppingCartWashingSets",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartUrostomBags_ApplicationUserId",
                table: "ShoppingCartUrostomBags",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartTrollies_ApplicationUserId",
                table: "ShoppingCartTrollies",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartTiolets_ApplicationUserId",
                table: "ShoppingCartTiolets",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartThermometers_ApplicationUserId",
                table: "ShoppingCartThermometers",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSutureThreads_ApplicationUserId",
                table: "ShoppingCartSutureThreads",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSurgicalBras_ApplicationUserId",
                table: "ShoppingCartSurgicalBras",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSurfaces_ApplicationUserId",
                table: "ShoppingCartSurfaces",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartSlimmingBelts_ApplicationUserId",
                table: "ShoppingCartSlimmingBelts",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartScales_ApplicationUserId",
                table: "ShoppingCartScales",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartPurifications_ApplicationUserId",
                table: "ShoppingCartPurifications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartProsthesises_ApplicationUserId",
                table: "ShoppingCartProsthesises",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartPressures_ApplicationUserId",
                table: "ShoppingCartPressures",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartPhysiotherapies_ApplicationUserId",
                table: "ShoppingCartPhysiotherapies",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOxygenGenerators_ApplicationUserId",
                table: "ShoppingCartOxygenGenerators",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOstomyPowders_ApplicationUserId",
                table: "ShoppingCartOstomyPowders",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOstomyPastes_ApplicationUserId",
                table: "ShoppingCartOstomyPastes",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartOptometries_ApplicationUserId",
                table: "ShoppingCartOptometries",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartNitriles_ApplicationUserId",
                table: "ShoppingCartNitriles",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartNasalTampons_ApplicationUserId",
                table: "ShoppingCartNasalTampons",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMuscleMollages_ApplicationUserId",
                table: "ShoppingCartMuscleMollages",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMollageBreathings_ApplicationUserId",
                table: "ShoppingCartMollageBreathings",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMicroneedlingPens_ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartMassages_ApplicationUserId",
                table: "ShoppingCartMassages",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartLifts_ApplicationUserId",
                table: "ShoppingCartLifts",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartLatexes_ApplicationUserId",
                table: "ShoppingCartLatexes",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartHandSanitizers_ApplicationUserId",
                table: "ShoppingCartHandSanitizers",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartGloves_ApplicationUserId",
                table: "ShoppingCartGloves",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_shoppingCartGenSurgeries_ApplicationUserId",
                table: "shoppingCartGenSurgeries",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartFumigations_ApplicationUserId",
                table: "ShoppingCartFumigations",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartEyeMollages_ApplicationUserId",
                table: "ShoppingCartEyeMollages",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartEpiduralNeedles_ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartECGPapers_ApplicationUserId",
                table: "ShoppingCartECGPapers",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartDentalMollages_ApplicationUserId",
                table: "ShoppingCartDentalMollages",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartBloodSugars_ApplicationUserId",
                table: "ShoppingCartBloodSugars",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartBeds_ApplicationUserId",
                table: "ShoppingCartBeds",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartAcupunctureNeedles_ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartAbslangs_ApplicationUserId",
                table: "ShoppingCartAbslangs",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartAbslangs_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartAbslangs",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartAcupunctureNeedles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartBeds_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartBeds",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartBloodSugars_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartBloodSugars",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartDentalMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartDentalMollages",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartECGPapers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartECGPapers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartEpiduralNeedles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartEyeMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartEyeMollages",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartFumigations_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartFumigations",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_shoppingCartGenSurgeries_AspNetUsers_ApplicationUserId",
                table: "shoppingCartGenSurgeries",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartGloves_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartGloves",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartHandSanitizers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartHandSanitizers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartLatexes_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartLatexes",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartLifts_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartLifts",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartMassages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMassages",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartMicroneedlingPens_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartMollageBreathings_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMollageBreathings",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartMuscleMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMuscleMollages",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartNasalTampons_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartNasalTampons",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartNitriles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartNitriles",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartOptometries_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOptometries",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartOstomyPastes_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOstomyPastes",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartOstomyPowders_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOstomyPowders",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartOxygenGenerators_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOxygenGenerators",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartPhysiotherapies_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPhysiotherapies",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartPressures_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPressures",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartProsthesises_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartProsthesises",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartPurifications_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPurifications",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartScales_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartScales",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartSlimmingBelts_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSlimmingBelts",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartSurfaces_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSurfaces",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartSurgicalBras_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSurgicalBras",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartSutureThreads_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSutureThreads",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartThermometers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartThermometers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartTiolets_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartTiolets",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartTrollies_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartTrollies",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartUrostomBags_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartUrostomBags",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartWashingSets_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartWashingSets",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartWheelchairs_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartWheelchairs",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartAbslangs_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartAbslangs");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartAcupunctureNeedles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartBeds_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartBeds");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartBloodSugars_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartBloodSugars");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartDentalMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartDentalMollages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartECGPapers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartECGPapers");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartEpiduralNeedles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartEyeMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartEyeMollages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartFumigations_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartFumigations");

            migrationBuilder.DropForeignKey(
                name: "FK_shoppingCartGenSurgeries_AspNetUsers_ApplicationUserId",
                table: "shoppingCartGenSurgeries");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartGloves_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartGloves");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartHandSanitizers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartHandSanitizers");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartLatexes_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartLatexes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartLifts_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartLifts");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartMassages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMassages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartMicroneedlingPens_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartMollageBreathings_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMollageBreathings");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartMuscleMollages_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartMuscleMollages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartNasalTampons_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartNasalTampons");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartNitriles_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartNitriles");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartOptometries_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOptometries");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartOstomyPastes_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOstomyPastes");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartOstomyPowders_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOstomyPowders");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartOxygenGenerators_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartOxygenGenerators");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartPhysiotherapies_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPhysiotherapies");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartPressures_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPressures");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartProsthesises_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartProsthesises");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartPurifications_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartPurifications");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartScales_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartScales");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartSlimmingBelts_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSlimmingBelts");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartSurfaces_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSurfaces");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartSurgicalBras_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSurgicalBras");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartSutureThreads_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartSutureThreads");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartThermometers_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartTiolets_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartTiolets");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartTrollies_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartTrollies");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartUrostomBags_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartUrostomBags");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartWashingSets_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartWashingSets");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartWheelchairs_AspNetUsers_ApplicationUserId",
                table: "ShoppingCartWheelchairs");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartWheelchairs_ApplicationUserId",
                table: "ShoppingCartWheelchairs");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartWashingSets_ApplicationUserId",
                table: "ShoppingCartWashingSets");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartUrostomBags_ApplicationUserId",
                table: "ShoppingCartUrostomBags");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartTrollies_ApplicationUserId",
                table: "ShoppingCartTrollies");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartTiolets_ApplicationUserId",
                table: "ShoppingCartTiolets");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartThermometers_ApplicationUserId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartSutureThreads_ApplicationUserId",
                table: "ShoppingCartSutureThreads");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartSurgicalBras_ApplicationUserId",
                table: "ShoppingCartSurgicalBras");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartSurfaces_ApplicationUserId",
                table: "ShoppingCartSurfaces");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartSlimmingBelts_ApplicationUserId",
                table: "ShoppingCartSlimmingBelts");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartScales_ApplicationUserId",
                table: "ShoppingCartScales");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartPurifications_ApplicationUserId",
                table: "ShoppingCartPurifications");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartProsthesises_ApplicationUserId",
                table: "ShoppingCartProsthesises");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartPressures_ApplicationUserId",
                table: "ShoppingCartPressures");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartPhysiotherapies_ApplicationUserId",
                table: "ShoppingCartPhysiotherapies");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartOxygenGenerators_ApplicationUserId",
                table: "ShoppingCartOxygenGenerators");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartOstomyPowders_ApplicationUserId",
                table: "ShoppingCartOstomyPowders");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartOstomyPastes_ApplicationUserId",
                table: "ShoppingCartOstomyPastes");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartOptometries_ApplicationUserId",
                table: "ShoppingCartOptometries");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartNitriles_ApplicationUserId",
                table: "ShoppingCartNitriles");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartNasalTampons_ApplicationUserId",
                table: "ShoppingCartNasalTampons");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartMuscleMollages_ApplicationUserId",
                table: "ShoppingCartMuscleMollages");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartMollageBreathings_ApplicationUserId",
                table: "ShoppingCartMollageBreathings");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartMicroneedlingPens_ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartMassages_ApplicationUserId",
                table: "ShoppingCartMassages");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartLifts_ApplicationUserId",
                table: "ShoppingCartLifts");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartLatexes_ApplicationUserId",
                table: "ShoppingCartLatexes");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartHandSanitizers_ApplicationUserId",
                table: "ShoppingCartHandSanitizers");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartGloves_ApplicationUserId",
                table: "ShoppingCartGloves");

            migrationBuilder.DropIndex(
                name: "IX_shoppingCartGenSurgeries_ApplicationUserId",
                table: "shoppingCartGenSurgeries");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartFumigations_ApplicationUserId",
                table: "ShoppingCartFumigations");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartEyeMollages_ApplicationUserId",
                table: "ShoppingCartEyeMollages");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartEpiduralNeedles_ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartECGPapers_ApplicationUserId",
                table: "ShoppingCartECGPapers");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartDentalMollages_ApplicationUserId",
                table: "ShoppingCartDentalMollages");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartBloodSugars_ApplicationUserId",
                table: "ShoppingCartBloodSugars");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartBeds_ApplicationUserId",
                table: "ShoppingCartBeds");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartAcupunctureNeedles_ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingCartAbslangs_ApplicationUserId",
                table: "ShoppingCartAbslangs");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartWheelchairs");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartWashingSets");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartUrostomBags");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartTrollies");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartTiolets");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartThermometers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartSutureThreads");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartSurgicalBras");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartSurfaces");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartSlimmingBelts");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartScales");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartPurifications");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartProsthesises");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartPressures");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartPhysiotherapies");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartOxygenGenerators");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartOstomyPowders");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartOstomyPastes");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartOptometries");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartNitriles");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartNasalTampons");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartMuscleMollages");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartMollageBreathings");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartMicroneedlingPens");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartMassages");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartLifts");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartLatexes");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartHandSanitizers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartGloves");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "shoppingCartGenSurgeries");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartFumigations");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartEyeMollages");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartEpiduralNeedles");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartECGPapers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartDentalMollages");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartBloodSugars");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartBeds");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartAcupunctureNeedles");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "ShoppingCartAbslangs");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
