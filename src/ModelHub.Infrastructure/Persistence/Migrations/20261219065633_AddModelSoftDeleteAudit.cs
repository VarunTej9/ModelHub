using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModelHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddModelSoftDeleteAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "InvestmentModels",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedUtc",
                table: "InvestmentModels",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastMaintainedByUserId",
                table: "InvestmentModels",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "InvestmentModels");

            migrationBuilder.DropColumn(
                name: "DeletedUtc",
                table: "InvestmentModels");

            migrationBuilder.DropColumn(
                name: "LastMaintainedByUserId",
                table: "InvestmentModels");
        }
    }
}
