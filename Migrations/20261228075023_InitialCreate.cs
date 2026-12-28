using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PetCarePro.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: false),
                    Zipcode = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_Clients", x => x.Id);
                });

            _ = migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Owner = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_Pets", x => x.Id);
                });

            _ = migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Address", "City", "Name", "Zipcode" },
                values: new object[,]
                {
                    { 1, "Hoofdstraat 1", "Amsterdam", "Acme BV", "1234AB" },
                    { 2, "Keizersgracht 42", "Rotterdam", "Widgets Nv", "5678 CD" },
                    { 3, "MArkt 7", "Utrecht", "Gadgets BV", "9012 EF" }
                });

            _ = migrationBuilder.InsertData(
                table: "Pets",
                columns: new[] { "Id", "Name", "Owner" },
                values: new object[,]
                {
                    { 1, "Buddy", "John" },
                    { 2, "Whiskers", "Jane" },
                    { 3, "Tweety", "Bob" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder.DropTable(
                name: "Clients");

            _ = migrationBuilder.DropTable(
                name: "Pets");
        }
    }
}
