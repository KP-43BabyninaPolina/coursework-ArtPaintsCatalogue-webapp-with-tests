using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaintCatalogue_WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPigmentsAndPaintIngredients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Paints_BrandId",
                table: "Paints");

            migrationBuilder.CreateTable(
                name: "Pigments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 6, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsNatural = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pigments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaintIngredients",
                columns: table => new
                {
                    PaintId = table.Column<int>(type: "INTEGER", nullable: false),
                    PigmentId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaintIngredients", x => new { x.PaintId, x.PigmentId });
                    table.ForeignKey(
                        name: "FK_PaintIngredients_Paints_PaintId",
                        column: x => x.PaintId,
                        principalTable: "Paints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaintIngredients_Pigments_PigmentId",
                        column: x => x.PigmentId,
                        principalTable: "Pigments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Pigments",
                columns: new[] { "Id", "Code", "IsNatural", "Name" },
                values: new object[] { 1, "PB29", false, "Ultramarine Blue" });

            migrationBuilder.InsertData(
                table: "PaintIngredients",
                columns: new[] { "PaintId", "PigmentId", "IsPrimary" },
                values: new object[] { 1, 1, true });

            migrationBuilder.CreateIndex(
                name: "IX_Paints_BrandId_ColorCode",
                table: "Paints",
                columns: new[] { "BrandId", "ColorCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaintIngredients_PaintId",
                table: "PaintIngredients",
                column: "PaintId",
                unique: true,
                filter: "\"IsPrimary\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PaintIngredients_PigmentId",
                table: "PaintIngredients",
                column: "PigmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Pigments_Code",
                table: "Pigments",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaintIngredients");

            migrationBuilder.DropTable(
                name: "Pigments");

            migrationBuilder.DropIndex(
                name: "IX_Paints_BrandId_ColorCode",
                table: "Paints");

            migrationBuilder.CreateIndex(
                name: "IX_Paints_BrandId",
                table: "Paints",
                column: "BrandId");
        }
    }
}
