using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E3_Barroc_Intens.Migrations
{
    /// <inheritdoc />
    public partial class BcryptWachtwoorden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 1,
                column: "WachtwoordHash",
                value: "$2a$12$PCsIaxitrwW7wmJwxPIUeu.STY5wYwXU5CHcl/EkUhEsftVW1hNQG");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 2,
                column: "WachtwoordHash",
                value: "$2a$12$./HcjavCJZp89j/wyn5yxe53bZdo6R1jVGceeQo8/JKE8JTsm39Gu");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 3,
                column: "WachtwoordHash",
                value: "$2a$12$6sooEPU72MSTh8G2PuoLzOdGV8p7K0SsPantuBHezH4NKN.v2aLPy");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 4,
                column: "WachtwoordHash",
                value: "$2a$12$jp9SXsQIb9yjOmak0Ymjm.LDZdAK4MUmbdVdGxhts/fOibS78fTCm");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 5,
                column: "WachtwoordHash",
                value: "$2a$12$x7YS2G1fXav2CYLNXyj45ekcNV.NIbh/q8Qs2ZZV49czKzS/MeMnm");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 6,
                column: "WachtwoordHash",
                value: "$2a$12$vtZdlP44enKdFx.3hfG/hOlcwpEO3VVCgJg.N2GSXNB8BfXwiqjTa");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 7,
                column: "WachtwoordHash",
                value: "$2a$12$aK4fNAm1lCLDGpmrI5RnyeAbTYeQ.8q8zw3RaaIWrGr3YmJrbFKv2");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 8,
                column: "WachtwoordHash",
                value: "$2a$12$GHW6DUP.ap2rRcFExj127.chpslW0ay1lvMZ9judanOlgHWNmKd.K");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 9,
                column: "WachtwoordHash",
                value: "$2a$12$p2Mj.ZVoZ3WldMYzFao.u.YbBWNaDiw93ZnRJv93OzF3tXv6nlB7C");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 10,
                column: "WachtwoordHash",
                value: "$2a$12$aE.FNrAB/HKpOh3ai9UnM.g4/V/PQR38Zmbau64LT/bSWJszpSclS");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 11,
                column: "WachtwoordHash",
                value: "$2a$12$tofsh.Tv8V86DhjUtENZgOHVRPOy/oYFIo7EBuDJGxShJCYPX9amW");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 12,
                column: "WachtwoordHash",
                value: "$2a$12$hSVi7v5HEDdyYy/zMLPLW.IGbEhvmJsj29I4r6JEAdgmmWxc3CZs6");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 13,
                column: "WachtwoordHash",
                value: "$2a$12$w25rHvhWXFr4eE2YoAX9K.y9WUPXiqRrSZbAtbN1AW6UVp.6TyXYC");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 14,
                column: "WachtwoordHash",
                value: "$2a$12$zTOovedRYy4IhuMAIWPODug6ThB/bnZtpTzQE.MtxKylfz4vxl3gC");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 15,
                column: "WachtwoordHash",
                value: "$2a$12$cxQxLmqmL7xkGMqGUyQUcelHiH0U0ywAkdF4YjMr9czpJ187frV/a");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 16,
                column: "WachtwoordHash",
                value: "$2a$12$az6/LTVXNDsr7E4GAeYkrOzoZFFkVAA6dHZwY5d/VyYMBuCzcx8B6");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 17,
                column: "WachtwoordHash",
                value: "$2a$12$03INqduH46nMFlZ7moFfYOQ2prxUTUwRL15O2kO99UxfSqFLuZJXu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 1,
                column: "WachtwoordHash",
                value: "100000.r/PE/pviIkiGgDcWFq34UQ==.clYngbyeCR7q98fT+ojeHlfVN5NUIFQWgVFMl3SHuNc=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 2,
                column: "WachtwoordHash",
                value: "100000.LP/YuMmQE5Kl5nzJFNB8QQ==.KJjW95Og2uJLAAFjcRvnVWtcC+TkQHtRgAs76arr2fo=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 3,
                column: "WachtwoordHash",
                value: "100000.UDIBUjypaiuVeixbisx4wA==.+zOIY0F/o4zKQXpCFBW/Nk46e3EXupEwZqBbM9ApzlQ=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 4,
                column: "WachtwoordHash",
                value: "100000.Rpdo13XhII3pzm8BR36RsA==.hVH7zHCvuq+cp3dHIYihzTKRWeoIpmiFgPMu6aMvtA0=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 5,
                column: "WachtwoordHash",
                value: "100000.AI4/d9x8njT6a0z0YkG6fg==.TrRUNTV5DJfk9UgN3Xb3qNhyokpT4mubcubk+tGgo4s=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 6,
                column: "WachtwoordHash",
                value: "100000.3CPADBSqblFjTbe7r1WTig==.MpEVMgfElywuAi0AiPClgu8K/sgT2OYrb04R/alepu8=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 7,
                column: "WachtwoordHash",
                value: "100000.B0WnjD1u5wNW3o1hmN1JIg==.88xyhxOCWPDLgvUZEspZETWryeiRxprQy0YWvAhWHRQ=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 8,
                column: "WachtwoordHash",
                value: "100000.2mDmSVOxusPhV+353bP5fw==.hEzGwWyZzfFbiPoPdWmbR+xIZ0MgQG2tXRAa8zIzYKo=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 9,
                column: "WachtwoordHash",
                value: "100000.eBfn/qCBeAFV6tw8aGZOVQ==.UhH/k/Pn07F564WG8FfIgdyFyOCI79nUy8q2ymuofp0=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 10,
                column: "WachtwoordHash",
                value: "100000.NxBWLqEd7iOB/+RvZ87A6g==.Pb8TPjcza5CjyiM2petVPyUb8NCDrBpz+0kxaqaYlH8=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 11,
                column: "WachtwoordHash",
                value: "100000.EdwpdJ5+0Y/JaOPiBhRtnA==.Ru9kNxe4mcdca/X75LDzUE27yXcVgvL9/KG3kSXCiA8=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 12,
                column: "WachtwoordHash",
                value: "100000.ErRmY+pEXviHeFPiyVStvw==.UQKx4KORDmNo1XK73S8LMZEj+trd9wdVucNgw0C2Vb4=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 13,
                column: "WachtwoordHash",
                value: "100000.LqkgLYQJ53eFgu/HcDVqsQ==.Bd+wImzL80Vvc7cOW58Gnb2W3PN0MAXlIWEaH3pqksY=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 14,
                column: "WachtwoordHash",
                value: "100000.eD+nLxy+B2SDFMx+VYNB2w==.CNIVcwR/1EhaH87aHSzmpj2DKWp/Rnh4+Rs0BmRnIqg=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 15,
                column: "WachtwoordHash",
                value: "100000.NG/jWd5tI8o6wv823NIqRQ==.YfMbRk+iR54reZJoiaK5i5AB6ggUe2UBoDPb4mh4mdY=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 16,
                column: "WachtwoordHash",
                value: "100000.ELNDsYLXbNdF3YwLM+sq4A==.YxW6/Xo8wMJ4zJU/ZG2VbgPTUuAnayA3FzfSISmOR84=");

            migrationBuilder.UpdateData(
                table: "Medewerkers",
                keyColumn: "Id",
                keyValue: 17,
                column: "WachtwoordHash",
                value: "100000.vbn1T0uGwvZXKbyAnoUCcw==.F/Hf1+BCJgNIpBr5gvkXU6TyTn3NCLQakdbUKzfiWPg=");
        }
    }
}
