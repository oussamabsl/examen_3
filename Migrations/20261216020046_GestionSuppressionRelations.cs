using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace examen_3.Migrations
{
    /// <inheritdoc />
    public partial class GestionSuppressionRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Auteurs_AuteurId",
                table: "Livres");

            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Editeurs_EditeurId",
                table: "Livres");

            migrationBuilder.AddForeignKey(
                name: "FK_Livres_Auteurs_AuteurId",
                table: "Livres",
                column: "AuteurId",
                principalTable: "Auteurs",
                principalColumn: "AuteurId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Livres_Editeurs_EditeurId",
                table: "Livres",
                column: "EditeurId",
                principalTable: "Editeurs",
                principalColumn: "EditeurId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Auteurs_AuteurId",
                table: "Livres");

            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Editeurs_EditeurId",
                table: "Livres");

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
    }
}
