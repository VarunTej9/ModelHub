using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModelHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvestmentModelRiskAndActiveNameUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "InvestmentModels",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "InvestmentModels",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "RiskLevel",
                table: "InvestmentModels",
                type: "INTEGER",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.CreateIndex(
                name: "UX_InvestmentModels_ActiveName",
                table: "InvestmentModels",
                column: "Name",
                unique: true,
                filter: "\"IsActive\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_InvestmentModels_ActiveName",
                table: "InvestmentModels");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "InvestmentModels");

            migrationBuilder.DropColumn(
                name: "RiskLevel",
                table: "InvestmentModels");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "InvestmentModels",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldCollation: "NOCASE");
        }
    }
}
