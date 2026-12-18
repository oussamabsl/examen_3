using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace examen_3.Migrations
{
    /// <inheritdoc />
    public partial class AjouterContraintesUnicite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DatePublication",
                table: "Livres",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_Livres_Titre_DatePublication_AuteurId_EditeurId",
                table: "Livres",
                columns: new[] { "Titre", "DatePublication", "AuteurId", "EditeurId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Editeurs_Nom",
                table: "Editeurs",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Nom",
                table: "Categories",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Auteurs_Nom_Prenom",
                table: "Auteurs",
                columns: new[] { "Nom", "Prenom" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Livres_Titre_DatePublication_AuteurId_EditeurId",
                table: "Livres");

            migrationBuilder.DropIndex(
                name: "IX_Editeurs_Nom",
                table: "Editeurs");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Nom",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Auteurs_Nom_Prenom",
                table: "Auteurs");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DatePublication",
                table: "Livres",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");
        }
    }
}
