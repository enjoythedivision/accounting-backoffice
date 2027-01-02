using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.BackOffice.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAuditPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "MonthlyPaymentAudits");

            migrationBuilder.DropColumn(
                name: "Month",
                table: "MonthlyPaymentAudits");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "MonthlyPaymentAudits");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Amount",
                table: "MonthlyPaymentAudits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Month",
                table: "MonthlyPaymentAudits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "MonthlyPaymentAudits",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
