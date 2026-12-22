using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Boutique.Migrations
{
    /// <inheritdoc />
    public partial class Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Nom" },
                values: new object[,]
                {
                    { 1, "Romans, BD et livres techniques", "Livres" },
                    { 2, "T-shirts, pulls et accessoires", "Vêtements" },
                    { 3, "Audio, informatique et gadgets", "Électronique" },
                    { 4, "Décoration et cuisine", "Maison" }
                });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "Id", "CategorieId", "DateAjout", "Description", "ImageUrl", "Nom", "Prix", "Stock" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le classique de Saint-Exupéry", null, "Le Petit Prince", 25.00m, 40 },
                    { 2, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Guide complet pour débutants", null, "Apprendre C# et .NET", 89.90m, 15 },
                    { 3, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "100 % coton, plusieurs tailles", null, "T-shirt coton", 30.00m, 100 },
                    { 4, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chaud et confortable", null, "Pull en laine", 80.00m, 25 },
                    { 5, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bluetooth, 20 h d'autonomie", null, "Écouteurs sans fil", 120.00m, 30 },
                    { 6, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rétroéclairé, switches rouges", null, "Clavier mécanique", 150.00m, 3 },
                    { 7, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "350 ml, passe au lave-vaisselle", null, "Mug céramique", 15.00m, 60 },
                    { 8, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LED, 3 intensités", null, "Lampe de bureau", 65.00m, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Produits",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
