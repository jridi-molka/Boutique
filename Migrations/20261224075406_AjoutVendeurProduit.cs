using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Boutique.Migrations
{
    /// <inheritdoc />
    public partial class AjoutVendeurProduit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VendeurId",
                table: "Produits",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 1,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 2,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 3,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 4,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 5,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 6,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 7,
                column: "VendeurId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 8,
                column: "VendeurId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Produits_VendeurId",
                table: "Produits",
                column: "VendeurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produits_AspNetUsers_VendeurId",
                table: "Produits",
                column: "VendeurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produits_AspNetUsers_VendeurId",
                table: "Produits");

            migrationBuilder.DropIndex(
                name: "IX_Produits_VendeurId",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "VendeurId",
                table: "Produits");
        }
    }
}
