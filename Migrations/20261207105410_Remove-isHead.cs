using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E3_Barroc_Intens.Migrations
{
    /// <inheritdoc />
    public partial class RemoveisHead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHead",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$0DIqJeud95ZiwnRAH85CVe7MiVZGGkMArDA5Vh0QVQnoEAMxuoRcy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$3cSE3C.Q6Hh/e.IqKNVDPOzEBU5uf9BAegGGncUbzJPYSOAp0bPLK");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$2ZxJVaSZGV3vCSvYs8R/EuRbdT9zMT4oz7R5Sdpx97ZRe5.LSjAMW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$UW.Oi8l2eA1gA3ObmXOFuOxYiDxkOT7/Qn1lsapH8TT1HTVmQ/uz.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "PasswordHash",
                value: "$2a$11$Odwl4sbKGuga92Ro.fuFdOGN1.e7q26bd.IJJOlosA3fzRaqU3c5C");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "PasswordHash",
                value: "$2a$11$.7q719eE1mBtm6VnZGJVw.DKJKegETecSMa9R4BzGBFC7jn2Q2Q1W");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "PasswordHash",
                value: "$2a$11$Q7gWAtC2m.3uf.3Fx9zRjO0qs8VQfUVlDGkgPszpgewUeNQ8VbHWu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "PasswordHash",
                value: "$2a$11$2rPkzl/GyhHkV6bPyA5n4uzZcw6TUG9AidNsg1ZI2xZCq9I8y.CGm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "PasswordHash",
                value: "$2a$11$kmUHuhw8i4jjQrqOk8mxcOo6JO2OnaaC/.TCXfQ9PGpbxpTTUL9uW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "PasswordHash",
                value: "$2a$11$uZx6vNDCOdAdSPnxI2QbDuPIVwdSWmQgNlZx784U7kxqBFtI28Jme");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                column: "PasswordHash",
                value: "$2a$11$R6eY3J7yaz3Dl..GlAF0hedIE0RtsAd3HUr3KRabeQ5VLKsM.IrDq");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                column: "PasswordHash",
                value: "$2a$11$wVTJ260AYeRqj.x7UIWBd.QNHzF0.yA0e/5a6NkZxCcmmvwOek94W");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                column: "PasswordHash",
                value: "$2a$11$n6qyIZB428NkBK71T6.6xO/zq76mPZcXuv5qvdiFTQQ823lgLZBQ6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                column: "PasswordHash",
                value: "$2a$11$k6ZWercpTC1dXQFhI/SyRO7NONF4LTxtWHCTvh1FxLDueLvNXSS4q");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                column: "PasswordHash",
                value: "$2a$11$utWKNUlQr5vcvpL.SaUfK.AgX7dmcU9.DlMPfnKcTizcIzfZfeNIi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                column: "PasswordHash",
                value: "$2a$11$O7VIB83ZS1pwYKDqxeaZCebG8bamFvHd5JwpEy0J5AN5YTCp5QEJC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                column: "PasswordHash",
                value: "$2a$11$oBJ5g3wIffKxuY0j6AtiSO0.M6C0JD5L2LEZMGBs41WvfUsgKfyPq");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHead",
                table: "Users",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$VgpirByn5VNfLrxcz.rode6CDlGknLqmw.wO10mCSMGFFCHYjeynm" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { true, "$2a$11$xFQlQup8G6Ya/1INBNNUuOrelIyV0uEp5Ha3l9uEJ.7CQC2ww/gLu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { true, "$2a$11$j69TThTZdZWggmUoLcsSteCx6g6Va.dBTRBsrNggEEZU2A0w5Hn6a" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { true, "$2a$11$t3rSE4JrAGdweu73GpLYs.X2.unhRfCdemN.PBMRyDdV76UNtVaY." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { true, "$2a$11$.ZHyoLAwuerZGU.eK0ZkmuAKfJwLRDibzzKgVhqQjguS/0RYSOzp." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$ouwKLgVuyWlYXgSpMFq1YOh6Wvyyj05n1cWc134BSGCNWv.oxZgjy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$ZGR8nMXouUJ5aLNfz10xiO8D3VVcL9c/.aESg6RyPQGHCl8IU5BFK" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$N3uOD50M0pN81Xf68W30Muam5rnw8aITLC27wNYBLy5utaNKgZQHq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$z/9sJSf7sy9aD9CJfJNaZ.2KzEizJuBi6SzHmUYocvDX5fOEnVc9q" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$faX8hyn8IWKJ28bLGhRUTeOxZJfEbXLP08x04GcNaE1ISbSly8Sn2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$HNkPXvwyPG92aEbZTYLyT.0VoKPpUXj6I.LwCdl72U6pb/AqJ/jTu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$.otzoCTT9SpjsfOzjZurEuVPrIBCFN3uKHJD8J9wUY7OfPsa0WIgy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$.22zyugkW2lsJEdX9A5ytOzLncXlPkwzDT0PpRF08SrT64wf7opJy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$JonQSGoOlhPAva0s/QmHOOJsJ3LwY//Eo3yiKatTZLPkz09T2JGUK" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$54iCuyJquWMcYgodiTcx9Oi1b2lEyWsblgW76pjaEFf8cuRwv/mcu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$uGRAXaT72/oq0PJBBWe7DO3fFRprdYschGBoFHin253Tpd4dz.wwq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "IsHead", "PasswordHash" },
                values: new object[] { false, "$2a$11$3kOGUqTkiZuw6NTA0rcJT.djuhfaxplhS0RFbwuT0Ai./fLKNVrfm" });
        }
    }
}
