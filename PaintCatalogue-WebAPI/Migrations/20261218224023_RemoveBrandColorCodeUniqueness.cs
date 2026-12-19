using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaintCatalogue_WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBrandColorCodeUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Paints_BrandId_ColorCode",
                table: "Paints");

            migrationBuilder.CreateIndex(
                name: "IX_Paints_BrandId",
                table: "Paints",
                column: "BrandId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Paints_BrandId",
                table: "Paints");

            migrationBuilder.CreateIndex(
                name: "IX_Paints_BrandId_ColorCode",
                table: "Paints",
                columns: new[] { "BrandId", "ColorCode" },
                unique: true);
        }
    }
}
