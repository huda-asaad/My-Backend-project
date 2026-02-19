using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication3.Migrations
{
    public partial class SeedProductsWithStock : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { "Laptop", 1200.00m, 100 },
                    { "Headphones", 150.00m, 250 },
                    { "Mouse", 500.00m, 40 },
                    { "Charger", 300.00m, 50 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Name",
                keyValues: new object[]
                {
                    "Laptop",
                    "Headphones",
                    "Mouse",
                    "Charger"
                });
        }
    }
}
