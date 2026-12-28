using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.BackOffice.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMonthlyPaymentAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonthlyPaymentAudits",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    PreviousPaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NewPaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActorEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyPaymentAudits", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyPaymentAudits_PaymentId_ChangedAtUtc",
                table: "MonthlyPaymentAudits",
                columns: new[] { "PaymentId", "ChangedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonthlyPaymentAudits");
        }
    }
}
