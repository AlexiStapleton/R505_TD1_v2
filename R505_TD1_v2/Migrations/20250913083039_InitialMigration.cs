using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace R505_TD1_v2.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "brands",
                columns: table => new
                {
                    id_brand = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name_brand = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_brands", x => x.id_brand);
                });

            migrationBuilder.CreateTable(
                name: "type_product",
                columns: table => new
                {
                    id_type_product = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name_type_product = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_type_product", x => x.id_type_product);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id_product = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name_product = table.Column<string>(type: "text", nullable: false),
                    description_product = table.Column<string>(type: "text", nullable: false),
                    name_photo = table.Column<string>(type: "text", nullable: false),
                    uri_photo = table.Column<string>(type: "text", nullable: false),
                    id_type_product = table.Column<int>(type: "integer", nullable: true),
                    id_brand = table.Column<int>(type: "integer", nullable: true),
                    reel_stock = table.Column<int>(type: "integer", nullable: false),
                    min_stock = table.Column<int>(type: "integer", nullable: false),
                    max_stock = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.id_product);
                    table.ForeignKey(
                        name: "FK_Products_Brand",
                        column: x => x.id_brand,
                        principalTable: "brands",
                        principalColumn: "id_brand");
                    table.ForeignKey(
                        name: "FK_Products_TypeProduct",
                        column: x => x.id_type_product,
                        principalTable: "type_product",
                        principalColumn: "id_type_product");
                });

            migrationBuilder.CreateIndex(
                name: "IX_products_id_brand",
                table: "products",
                column: "id_brand");

            migrationBuilder.CreateIndex(
                name: "IX_products_id_type_product",
                table: "products",
                column: "id_type_product");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "brands");

            migrationBuilder.DropTable(
                name: "type_product");
        }
    }
}
