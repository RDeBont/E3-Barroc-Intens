using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E3_Barroc_Intens.Migrations
{
    /// <inheritdoc />
    public partial class InitialEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ProductCode = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Brand = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Category = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Unit = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PriceExclVat = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VatPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    InstallationCost = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCustomer = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    VisitStreet = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VisitHouseNumber = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VisitPostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VisitCity = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InvoiceStreet = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InvoiceHouseNumber = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InvoicePostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InvoiceCity = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BkrChecked = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    BkrCheckedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    BkrCheckedById = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customers_Users_BkrCheckedById",
                        column: x => x.BkrCheckedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "StockMutations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    MutationDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMutations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockMutations_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMutations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    QuoteDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contracts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Text = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notes_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Notes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContractLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AgreedPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractLines_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContractLines_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "BkrChecked", "BkrCheckedAt", "BkrCheckedById", "CustomerNumber", "Email", "InvoiceCity", "InvoiceHouseNumber", "InvoicePostalCode", "InvoiceStreet", "IsActive", "IsCustomer", "Name", "Phone", "VisitCity", "VisitHouseNumber", "VisitPostalCode", "VisitStreet" },
                values: new object[,]
                {
                    { 3, false, null, null, null, "receptie@hotelzuid.nl", "Tilburg", "1", "5038 CA", "Stationsplein", true, false, "Hotel Zuid", "013 345 6789", "Tilburg", "1", "5038 CA", "Stationsplein" },
                    { 4, false, null, null, null, "bas@lunchroombas.nl", "Roosendaal", "4", "4703 GA", "Kade", true, false, "Lunchroom Bas", "0165 456 789", "Roosendaal", "4", "4703 GA", "Kade" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Brand", "Category", "Description", "InstallationCost", "IsActive", "Name", "PriceExclVat", "ProductCode", "Stock", "Unit", "VatPercentage" },
                values: new object[,]
                {
                    { 1, "Barroc Intens", "CoffeeMachines", "Entry-level model, without bean grinder.", 289m, true, "Barroc Intens Italian Light", 499m, "S234FREKT", 8, "per month", 21m },
                    { 2, "Barroc Intens", "CoffeeMachines", "Standard model, without bean grinder.", 289m, true, "Barroc Intens Italian", 599m, "S234KNDPF", 6, "per month", 21m },
                    { 3, "Barroc Intens", "CoffeeMachines", "With built-in coffee bean grinder.", 375m, true, "Barroc Intens Italian Deluxe", 799m, "S234NNBMV", 4, "per month", 21m },
                    { 4, "Barroc Intens", "CoffeeMachines", "Top model with built-in coffee bean grinder.", 375m, true, "Barroc Intens Italian Deluxe Special", 999m, "S234MMPLA", 3, "per month", 21m },
                    { 5, "Barroc Intens", "CoffeeBeans", "Accessible, smooth coffee from the Matagalpa region in Nicaragua.", null, true, "Espresso Beneficio", 21.60m, "S239KLIUP", 40, "per kg", 9m },
                    { 6, "Barroc Intens", "CoffeeBeans", "Rare coffee from the original Bourbon plant with yellow berries.", null, true, "Yellow Bourbon Brasil", 23.20m, "S239MNKLL", 25, "per kg", 9m },
                    { 7, "Barroc Intens", "CoffeeBeans", "Italian espresso with a strong character and an aromatic finish.", null, true, "Espresso Roma", 20.80m, "S239IPPSD", 40, "per kg", 9m },
                    { 8, "Barroc Intens", "CoffeeBeans", "Extra sweet coffee, dried using the honey method.", null, true, "Red Honey Honduras", 27.80m, "S239EVVFS", 15, "per kg", 9m },
                    { 9, null, "MaintenanceParts", null, null, true, "Rubber (10 mm)", 0.39m, "OND-001", 50, "per piece", 21m },
                    { 10, null, "MaintenanceParts", null, null, true, "Rubber (14 mm)", 0.45m, "OND-002", 50, "per piece", 21m },
                    { 11, null, "MaintenanceParts", null, null, true, "Hose", 4.45m, "OND-003", 20, "per piece", 21m },
                    { 12, null, "MaintenanceParts", null, null, true, "Power supply", 68.69m, "OND-004", 5, "per piece", 21m },
                    { 13, null, "MaintenanceParts", null, null, true, "Descaler", 4.00m, "OND-005", 30, "per piece", 21m },
                    { 14, null, "MaintenanceParts", null, null, true, "Water filter", 299.45m, "OND-006", 1, "per piece", 21m },
                    { 15, null, "MaintenanceParts", null, null, true, "Reservoir sensor", 89.99m, "OND-007", 6, "per piece", 21m },
                    { 16, null, "MaintenanceParts", null, null, true, "Drip stop", 122.43m, "OND-008", 0, "per piece", 21m },
                    { 17, null, "MaintenanceParts", null, null, true, "Electric pump", 478.59m, "OND-009", 2, "per piece", 21m },
                    { 18, null, "MaintenanceParts", null, null, true, "Gear 110mm", 5.45m, "OND-010", 15, "per piece", 21m },
                    { 19, null, "MaintenanceParts", null, null, true, "Gear 70mm", 5.25m, "OND-011", 15, "per piece", 21m },
                    { 20, null, "MaintenanceParts", null, null, true, "Grinder motor", 119.20m, "OND-012", 4, "per piece", 21m },
                    { 21, null, "MaintenanceParts", null, null, true, "Sieve", 28.80m, "OND-013", 10, "per piece", 21m },
                    { 22, null, "MaintenanceParts", null, null, true, "Cleaning tablets", 3.45m, "OND-014", 60, "per piece", 21m },
                    { 23, null, "MaintenanceParts", null, null, true, "Cleaning brushes", 8.45m, "OND-015", 25, "per piece", 21m },
                    { 24, null, "MaintenanceParts", null, null, true, "Descaling pipe", 21.70m, "OND-016", 8, "per piece", 21m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "IsActive", "Name", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, true, "Beheerder", "100000.r/PE/pviIkiGgDcWFq34UQ==.clYngbyeCR7q98fT+ojeHlfVN5NUIFQWgVFMl3SHuNc=", "Admin", "admin" },
                    { 2, true, "Joris Pulles", "100000.LP/YuMmQE5Kl5nzJFNB8QQ==.KJjW95Og2uJLAAFjcRvnVWtcC+TkQHtRgAs76arr2fo=", "Head", "joris" },
                    { 3, true, "Maarten Pulles", "100000.UDIBUjypaiuVeixbisx4wA==.+zOIY0F/o4zKQXpCFBW/Nk46e3EXupEwZqBbM9ApzlQ=", "Head", "maarten" },
                    { 4, true, "John Vrees", "100000.Rpdo13XhII3pzm8BR36RsA==.hVH7zHCvuq+cp3dHIYihzTKRWeoIpmiFgPMu6aMvtA0=", "Head", "john" },
                    { 5, true, "Simon Nagelkerke", "100000.AI4/d9x8njT6a0z0YkG6fg==.TrRUNTV5DJfk9UgN3Xb3qNhyokpT4mubcubk+tGgo4s=", "Head", "simon" },
                    { 6, true, "Guillaume de Randamie", "100000.3CPADBSqblFjTbe7r1WTig==.MpEVMgfElywuAi0AiPClgu8K/sgT2OYrb04R/alepu8=", "Sales", "guillaume" },
                    { 7, true, "Annemie Meijaard", "100000.B0WnjD1u5wNW3o1hmN1JIg==.88xyhxOCWPDLgvUZEspZETWryeiRxprQy0YWvAhWHRQ=", "Sales", "annemie" },
                    { 8, true, "Ingeborg van Lier", "100000.2mDmSVOxusPhV+353bP5fw==.hEzGwWyZzfFbiPoPdWmbR+xIZ0MgQG2tXRAa8zIzYKo=", "Finance", "ingeborg" },
                    { 9, true, "Ashley van de Sluis", "100000.eBfn/qCBeAFV6tw8aGZOVQ==.UhH/k/Pn07F564WG8FfIgdyFyOCI79nUy8q2ymuofp0=", "Finance", "ashley" },
                    { 10, true, "Evelien Rosse", "100000.NxBWLqEd7iOB/+RvZ87A6g==.Pb8TPjcza5CjyiM2petVPyUb8NCDrBpz+0kxaqaYlH8=", "Purchasing", "evelien" },
                    { 11, true, "Max Roerdomp", "100000.EdwpdJ5+0Y/JaOPiBhRtnA==.Ru9kNxe4mcdca/X75LDzUE27yXcVgvL9/KG3kSXCiA8=", "Purchasing", "max" },
                    { 12, true, "Jimmy Choi", "100000.ErRmY+pEXviHeFPiyVStvw==.UQKx4KORDmNo1XK73S8LMZEj+trd9wdVucNgw0C2Vb4=", "Planner", "jimmy" },
                    { 13, true, "Muhammad Demir", "100000.LqkgLYQJ53eFgu/HcDVqsQ==.Bd+wImzL80Vvc7cOW58Gnb2W3PN0MAXlIWEaH3pqksY=", "Technician", "muhammad" },
                    { 14, true, "Paul Machielsen", "100000.eD+nLxy+B2SDFMx+VYNB2w==.CNIVcwR/1EhaH87aHSzmpj2DKWp/Rnh4+Rs0BmRnIqg=", "Technician", "paul" },
                    { 15, true, "Cindy Passier", "100000.NG/jWd5tI8o6wv823NIqRQ==.YfMbRk+iR54reZJoiaK5i5AB6ggUe2UBoDPb4mh4mdY=", "Technician", "cindy" },
                    { 16, true, "Piotr Loszarowski", "100000.ELNDsYLXbNdF3YwLM+sq4A==.YxW6/Xo8wMJ4zJU/ZG2VbgPTUuAnayA3FzfSISmOR84=", "Technician", "piotr" },
                    { 17, false, "Henk Oud", "100000.vbn1T0uGwvZXKbyAnoUCcw==.F/Hf1+BCJgNIpBr5gvkXU6TyTn3NCLQakdbUKzfiWPg=", "Sales", "henk" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "BkrChecked", "BkrCheckedAt", "BkrCheckedById", "CustomerNumber", "Email", "InvoiceCity", "InvoiceHouseNumber", "InvoicePostalCode", "InvoiceStreet", "IsActive", "IsCustomer", "Name", "Phone", "VisitCity", "VisitHouseNumber", "VisitPostalCode", "VisitStreet" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "15", "info@dekroon.nl", "Breda", "3", "4811 XA", "Grote Markt", true, true, "Café De Kroon", "076 123 4567", "Breda", "3", "4811 XA", "Grote Markt" },
                    { 2, true, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, "16", "jan@bistrojan.nl", "Bergen op Zoom", "88", "4600 AB", "Postbus", true, true, "Bistro Jan", "0164 234 567", "Bergen op Zoom", "12", "4611 GW", "Markt" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractLines_ContractId",
                table: "ContractLines",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractLines_ProductId",
                table: "ContractLines",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_CustomerId",
                table: "Contracts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_UserId",
                table: "Contracts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_BkrCheckedById",
                table: "Customers",
                column: "BkrCheckedById");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerNumber",
                table: "Customers",
                column: "CustomerNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_CustomerId",
                table: "Notes",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_UserId",
                table: "Notes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductCode",
                table: "Products",
                column: "ProductCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockMutations_ProductId",
                table: "StockMutations",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMutations_UserId",
                table: "StockMutations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractLines");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropTable(
                name: "StockMutations");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
