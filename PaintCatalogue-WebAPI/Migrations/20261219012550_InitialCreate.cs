using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaintCatalogue_WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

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
                name: "Paints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ColorCode = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    ColorName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Volume = table.Column<int>(type: "INTEGER", nullable: false),
                    Lightfastness = table.Column<int>(type: "INTEGER", nullable: false),
                    Transparency = table.Column<int>(type: "INTEGER", nullable: false),
                    BrandId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paints_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                table: "Brands",
                columns: new[] { "Id", "Country", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Ukraine", "High-quality paints for studying", "Rosa" },
                    { 2, "United Kingdom", "British manufacturer of fine-art materials", "Winsor & Newton" }
                });

            migrationBuilder.InsertData(
                table: "Pigments",
                columns: new[] { "Id", "Code", "IsNatural", "Name" },
                values: new object[,]
                {
                    { 1, "PB29", false, "Ultramarine Blue" },
                    { 2, "PR108", false, "Cadmium Red" },
                    { 3, "PY35", false, "Cadmium Yellow" },
                    { 4, "PB28", false, "Cobalt Blue" },
                    { 5, "PBr7", true, "Burnt Sienna" },
                    { 6, "PY43", true, "Yellow Ochre" },
                    { 7, "PG18", false, "Viridian Green" }
                });

            migrationBuilder.InsertData(
                table: "Paints",
                columns: new[] { "Id", "BrandId", "ColorCode", "ColorName", "Lightfastness", "Price", "Transparency", "Type", "Volume" },
                values: new object[,]
                {
                    { 1, 1, "715", "Ultramarine Blue", 3, 153.0m, 1, 0, 10 },
                    { 2, 2, "094", "Cadmium Red", 5, 325.0m, 0, 0, 5 }
                });

            migrationBuilder.InsertData(
                table: "PaintIngredients",
                columns: new[] { "PaintId", "PigmentId", "IsPrimary" },
                values: new object[,]
                {
                    { 1, 1, true },
                    { 2, 2, true }
                });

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
                name: "IX_Paints_BrandId",
                table: "Paints",
                column: "BrandId");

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
                name: "Paints");

            migrationBuilder.DropTable(
                name: "Pigments");

            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}
