using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaintCatalogue_WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSeleniumUiTestSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Country", "Description", "Name" },
                values: new object[] { 2, "Ukraine", "Seed brand without paints for UI testing", "Selenium Seed Brand" });

            migrationBuilder.InsertData(
                table: "Pigments",
                columns: new[] { "Id", "Code", "IsNatural", "Name" },
                values: new object[,]
                {
                    { 2, "NBr901", true, "Selenium Natural Brown" },
                    { 3, "PB902", false, "Selenium Synthetic Blue" },
                    { 4, "NBr903", true, "Selenium Natural Umber" },
                    { 5, "PB904", false, "Selenium Synthetic Red" },
                    { 6, "NBr905", true, "Selenium Natural Ochre" },
                    { 7, "PY906", false, "Selenium Synthetic Yellow" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Pigments",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
