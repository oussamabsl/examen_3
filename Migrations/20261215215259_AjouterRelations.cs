using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace examen_3.Migrations
{
    /// <inheritdoc />
    public partial class AjouterRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_FicheDetails",
                table: "FicheDetails");

            migrationBuilder.DropColumn(
                name: "Resume",
                table: "FicheDetails");

            migrationBuilder.RenameTable(
                name: "FicheDetails",
                newName: "FichesDetails");

            migrationBuilder.AddColumn<int>(
                name: "AuteurId",
                table: "Livres",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EditeurId",
                table: "Livres",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "FichesDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "LivreId",
                table: "FichesDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_FichesDetails",
                table: "FichesDetails",
                column: "FicheDetailId");

            migrationBuilder.CreateTable(
                name: "LivreCategories",
                columns: table => new
                {
                    LivreId = table.Column<int>(type: "int", nullable: false),
                    CategorieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LivreCategories", x => new { x.LivreId, x.CategorieId });
                    table.ForeignKey(
                        name: "FK_LivreCategories_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "CategorieId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LivreCategories_Livres_LivreId",
                        column: x => x.LivreId,
                        principalTable: "Livres",
                        principalColumn: "LivreId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Livres_AuteurId",
                table: "Livres",
                column: "AuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_Livres_EditeurId",
                table: "Livres",
                column: "EditeurId");

            migrationBuilder.CreateIndex(
                name: "IX_FichesDetails_LivreId",
                table: "FichesDetails",
                column: "LivreId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LivreCategories_CategorieId",
                table: "LivreCategories",
                column: "CategorieId");

            migrationBuilder.AddForeignKey(
                name: "FK_FichesDetails_Livres_LivreId",
                table: "FichesDetails",
                column: "LivreId",
                principalTable: "Livres",
                principalColumn: "LivreId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Livres_Auteurs_AuteurId",
                table: "Livres",
                column: "AuteurId",
                principalTable: "Auteurs",
                principalColumn: "AuteurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Livres_Editeurs_EditeurId",
                table: "Livres",
                column: "EditeurId",
                principalTable: "Editeurs",
                principalColumn: "EditeurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FichesDetails_Livres_LivreId",
                table: "FichesDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Auteurs_AuteurId",
                table: "Livres");

            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Editeurs_EditeurId",
                table: "Livres");

            migrationBuilder.DropTable(
                name: "LivreCategories");

            migrationBuilder.DropIndex(
                name: "IX_Livres_AuteurId",
                table: "Livres");

            migrationBuilder.DropIndex(
                name: "IX_Livres_EditeurId",
                table: "Livres");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FichesDetails",
                table: "FichesDetails");

            migrationBuilder.DropIndex(
                name: "IX_FichesDetails_LivreId",
                table: "FichesDetails");

            migrationBuilder.DropColumn(
                name: "AuteurId",
                table: "Livres");

            migrationBuilder.DropColumn(
                name: "EditeurId",
                table: "Livres");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "FichesDetails");

            migrationBuilder.DropColumn(
                name: "LivreId",
                table: "FichesDetails");

            migrationBuilder.RenameTable(
                name: "FichesDetails",
                newName: "FicheDetails");

            migrationBuilder.AddColumn<string>(
                name: "Resume",
                table: "FicheDetails",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FicheDetails",
                table: "FicheDetails",
                column: "FicheDetailId");
        }
    }
}
