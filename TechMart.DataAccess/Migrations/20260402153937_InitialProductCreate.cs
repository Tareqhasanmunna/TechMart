using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechMart.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialProductCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "16GB RAM, 512GB SSD", "https://placehold.co/200x200?text=Laptop", "Laptop Pro X", 1200.00m, 10 },
                    { 2, "Ergonomic design, long battery", "https://placehold.co/200x200?text=Mouse", "Wireless Mouse", 45.50m, 50 },
                    { 3, "RGB backlighting, tactile switches", "https://placehold.co/200x200?text=Keyboard", "Mechanical Keyboard", 89.99m, 20 },
                    { 4, "Ultra HD, IPS panel", "https://placehold.co/200x200?text=Monitor", "27-inch 4K Monitor", 350.00m, 15 },
                    { 5, "Over-ear, 30hr battery", "https://placehold.co/200x200?text=Headphones", "Noise Cancelling Headphones", 199.99m, 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
