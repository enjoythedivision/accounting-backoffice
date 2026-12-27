using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.BackOffice.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingYears : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BillingYears",
                columns: table => new
                {
                    Year = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillingYears", x => x.Year);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillingYears");
        }
    }
}
