using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropRotation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNitrogenReduction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NitrogenReductionKgPerHa",
                table: "RotationYieldAdjustments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "NitrogenReductionKgPerHa",
                table: "RotationYieldAdjustments",
                type: "decimal(10,4)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
