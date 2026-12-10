using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E3_Barroc_Intens.Migrations
{
    /// <inheritdoc />
    public partial class SeedQuotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Contracts",
                columns: new[] { "Id", "CustomerId", "QuoteDate", "Status", "UserId" },
                values: new object[,]
                {
                    { 1001, 3, new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Draft", 2 },
                    { 1002, 1, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Draft", 6 },
                    { 1003, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sent", 6 },
                    { 1004, 2, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sent", 7 },
                    { 1005, 1, new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Accepted", 7 },
                    { 1006, 2, new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rejected", 2 }
                });

            migrationBuilder.InsertData(
                table: "ContractLines",
                columns: new[] { "Id", "AgreedPrice", "ContractId", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1001, 799m, 1001, 3, 2 },
                    { 1002, 20.80m, 1001, 7, 10 },
                    { 1003, 21.60m, 1002, 5, 6 },
                    { 1004, 27.80m, 1002, 8, 4 },
                    { 1005, 499m, 1003, 1, 1 },
                    { 1006, 21.60m, 1003, 5, 5 },
                    { 1007, 599m, 1004, 2, 1 },
                    { 1008, 23.20m, 1004, 6, 3 },
                    { 1009, 20.80m, 1004, 7, 4 },
                    { 1010, 949m, 1005, 4, 1 },
                    { 1011, 27.80m, 1005, 8, 8 },
                    { 1012, 23.20m, 1005, 6, 4 },
                    { 1013, 599m, 1006, 2, 2 },
                    { 1014, 499m, 1006, 1, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "ContractLines",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 1006);
        }
    }
}
