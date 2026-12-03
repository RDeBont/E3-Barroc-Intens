using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E3_Barroc_Intens.Migrations
{
    /// <inheritdoc />
    public partial class SeedPasswordsBCrypt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$VgpirByn5VNfLrxcz.rode6CDlGknLqmw.wO10mCSMGFFCHYjeynm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$xFQlQup8G6Ya/1INBNNUuOrelIyV0uEp5Ha3l9uEJ.7CQC2ww/gLu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$j69TThTZdZWggmUoLcsSteCx6g6Va.dBTRBsrNggEEZU2A0w5Hn6a");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$t3rSE4JrAGdweu73GpLYs.X2.unhRfCdemN.PBMRyDdV76UNtVaY.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "PasswordHash",
                value: "$2a$11$.ZHyoLAwuerZGU.eK0ZkmuAKfJwLRDibzzKgVhqQjguS/0RYSOzp.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "PasswordHash",
                value: "$2a$11$ouwKLgVuyWlYXgSpMFq1YOh6Wvyyj05n1cWc134BSGCNWv.oxZgjy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "PasswordHash",
                value: "$2a$11$ZGR8nMXouUJ5aLNfz10xiO8D3VVcL9c/.aESg6RyPQGHCl8IU5BFK");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "PasswordHash",
                value: "$2a$11$N3uOD50M0pN81Xf68W30Muam5rnw8aITLC27wNYBLy5utaNKgZQHq");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "PasswordHash",
                value: "$2a$11$z/9sJSf7sy9aD9CJfJNaZ.2KzEizJuBi6SzHmUYocvDX5fOEnVc9q");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "PasswordHash",
                value: "$2a$11$faX8hyn8IWKJ28bLGhRUTeOxZJfEbXLP08x04GcNaE1ISbSly8Sn2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                column: "PasswordHash",
                value: "$2a$11$HNkPXvwyPG92aEbZTYLyT.0VoKPpUXj6I.LwCdl72U6pb/AqJ/jTu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                column: "PasswordHash",
                value: "$2a$11$.otzoCTT9SpjsfOzjZurEuVPrIBCFN3uKHJD8J9wUY7OfPsa0WIgy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                column: "PasswordHash",
                value: "$2a$11$.22zyugkW2lsJEdX9A5ytOzLncXlPkwzDT0PpRF08SrT64wf7opJy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                column: "PasswordHash",
                value: "$2a$11$JonQSGoOlhPAva0s/QmHOOJsJ3LwY//Eo3yiKatTZLPkz09T2JGUK");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                column: "PasswordHash",
                value: "$2a$11$54iCuyJquWMcYgodiTcx9Oi1b2lEyWsblgW76pjaEFf8cuRwv/mcu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                column: "PasswordHash",
                value: "$2a$11$uGRAXaT72/oq0PJBBWe7DO3fFRprdYschGBoFHin253Tpd4dz.wwq");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                column: "PasswordHash",
                value: "$2a$11$3kOGUqTkiZuw6NTA0rcJT.djuhfaxplhS0RFbwuT0Ai./fLKNVrfm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$12$PCsIaxitrwW7wmJwxPIUeu.STY5wYwXU5CHcl/EkUhEsftVW1hNQG");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$12$./HcjavCJZp89j/wyn5yxe53bZdo6R1jVGceeQo8/JKE8JTsm39Gu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$12$6sooEPU72MSTh8G2PuoLzOdGV8p7K0SsPantuBHezH4NKN.v2aLPy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$12$jp9SXsQIb9yjOmak0Ymjm.LDZdAK4MUmbdVdGxhts/fOibS78fTCm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "PasswordHash",
                value: "$2a$12$x7YS2G1fXav2CYLNXyj45ekcNV.NIbh/q8Qs2ZZV49czKzS/MeMnm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "PasswordHash",
                value: "$2a$12$vtZdlP44enKdFx.3hfG/hOlcwpEO3VVCgJg.N2GSXNB8BfXwiqjTa");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "PasswordHash",
                value: "$2a$12$aK4fNAm1lCLDGpmrI5RnyeAbTYeQ.8q8zw3RaaIWrGr3YmJrbFKv2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "PasswordHash",
                value: "$2a$12$GHW6DUP.ap2rRcFExj127.chpslW0ay1lvMZ9judanOlgHWNmKd.K");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "PasswordHash",
                value: "$2a$12$p2Mj.ZVoZ3WldMYzFao.u.YbBWNaDiw93ZnRJv93OzF3tXv6nlB7C");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "PasswordHash",
                value: "$2a$12$aE.FNrAB/HKpOh3ai9UnM.g4/V/PQR38Zmbau64LT/bSWJszpSclS");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                column: "PasswordHash",
                value: "$2a$12$tofsh.Tv8V86DhjUtENZgOHVRPOy/oYFIo7EBuDJGxShJCYPX9amW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                column: "PasswordHash",
                value: "$2a$12$hSVi7v5HEDdyYy/zMLPLW.IGbEhvmJsj29I4r6JEAdgmmWxc3CZs6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                column: "PasswordHash",
                value: "$2a$12$w25rHvhWXFr4eE2YoAX9K.y9WUPXiqRrSZbAtbN1AW6UVp.6TyXYC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                column: "PasswordHash",
                value: "$2a$12$zTOovedRYy4IhuMAIWPODug6ThB/bnZtpTzQE.MtxKylfz4vxl3gC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                column: "PasswordHash",
                value: "$2a$12$cxQxLmqmL7xkGMqGUyQUcelHiH0U0ywAkdF4YjMr9czpJ187frV/a");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                column: "PasswordHash",
                value: "$2a$12$az6/LTVXNDsr7E4GAeYkrOzoZFFkVAA6dHZwY5d/VyYMBuCzcx8B6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                column: "PasswordHash",
                value: "$2a$12$03INqduH46nMFlZ7moFfYOQ2prxUTUwRL15O2kO99UxfSqFLuZJXu");
        }
    }
}
