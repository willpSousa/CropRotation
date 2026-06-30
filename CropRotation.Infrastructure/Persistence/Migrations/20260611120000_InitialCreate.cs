using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CropRotation.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Crops",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Crops", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PasswordHash = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, defaultValue: "")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CropHistoricalData",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CropId = table.Column<int>(type: "int", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                Safra = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                UF = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                YieldKgPerHa = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                PricePerKg = table.Column<decimal>(type: "decimal(12,6)", nullable: false),
                CostPerHa = table.Column<decimal>(type: "decimal(12,4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CropHistoricalData", x => x.Id);
                table.ForeignKey(
                    name: "FK_CropHistoricalData_Crops_CropId",
                    column: x => x.CropId,
                    principalTable: "Crops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "RotationYieldAdjustments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                FollowingCropId = table.Column<int>(type: "int", nullable: false),
                PrecedingCropId = table.Column<int>(type: "int", nullable: true),
                YieldFactor = table.Column<decimal>(type: "decimal(8,4)", nullable: false),
                NitrogenReductionKgPerHa = table.Column<decimal>(type: "decimal(10,4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RotationYieldAdjustments", x => x.Id);
                table.ForeignKey(
                    name: "FK_RotationYieldAdjustments_Crops_FollowingCropId",
                    column: x => x.FollowingCropId,
                    principalTable: "Crops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Farms",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                TotalAreaHa = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                UF = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Location = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                UserId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Farms", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "OptimizationRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                FarmId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                TargetIncome = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                RiskSteps = table.Column<int>(type: "int", nullable: false),
                CropIds = table.Column<string>(type: "varchar(500)", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Status = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ErrorMessage = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Notes = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OptimizationRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_OptimizationRuns_Farms_FarmId",
                    column: x => x.FarmId,
                    principalTable: "Farms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "OptimizationSolutions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                OptimizationRunId = table.Column<int>(type: "int", nullable: false),
                SolutionNumber = table.Column<int>(type: "int", nullable: false),
                TotalIncome = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                RiskMeasureH = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                MeanAbsoluteDeviation = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                IsEfficientFrontier = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OptimizationSolutions", x => x.Id);
                table.ForeignKey(
                    name: "FK_OptimizationSolutions_OptimizationRuns_OptimizationRunId",
                    column: x => x.OptimizationRunId,
                    principalTable: "OptimizationRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "RotationConstraints",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                OptimizationRunId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                CropYear1Id = table.Column<int>(type: "int", nullable: true),
                CropYear2Id = table.Column<int>(type: "int", nullable: true),
                CropId = table.Column<int>(type: "int", nullable: true),
                Value = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RotationConstraints", x => x.Id);
                table.ForeignKey(
                    name: "FK_RotationConstraints_OptimizationRuns_OptimizationRunId",
                    column: x => x.OptimizationRunId,
                    principalTable: "OptimizationRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SolutionAllocations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                OptimizationSolutionId = table.Column<int>(type: "int", nullable: false),
                CropYear1Id = table.Column<int>(type: "int", nullable: false),
                CropYear1Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CropYear2Id = table.Column<int>(type: "int", nullable: false),
                CropYear2Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                AreaHa = table.Column<decimal>(type: "decimal(12,4)", nullable: false),
                NetReturnPerHa = table.Column<decimal>(type: "decimal(14,4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SolutionAllocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_SolutionAllocations_OptimizationSolutions_OptimizationSoluti~",
                    column: x => x.OptimizationSolutionId,
                    principalTable: "OptimizationSolutions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CropHistoricalData_CropId_Year_UF",
            table: "CropHistoricalData",
            columns: ["CropId", "Year", "UF"],
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Crops_Code",
            table: "Crops",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OptimizationRuns_FarmId",
            table: "OptimizationRuns",
            column: "FarmId");

        migrationBuilder.CreateIndex(
            name: "IX_OptimizationSolutions_OptimizationRunId",
            table: "OptimizationSolutions",
            column: "OptimizationRunId");

        migrationBuilder.CreateIndex(
            name: "IX_RotationConstraints_OptimizationRunId",
            table: "RotationConstraints",
            column: "OptimizationRunId");

        migrationBuilder.CreateIndex(
            name: "IX_RotationYieldAdjustments_FollowingCropId",
            table: "RotationYieldAdjustments",
            column: "FollowingCropId");

        migrationBuilder.CreateIndex(
            name: "IX_SolutionAllocations_OptimizationSolutionId",
            table: "SolutionAllocations",
            column: "OptimizationSolutionId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CropHistoricalData");
        migrationBuilder.DropTable(name: "RotationConstraints");
        migrationBuilder.DropTable(name: "RotationYieldAdjustments");
        migrationBuilder.DropTable(name: "SolutionAllocations");
        migrationBuilder.DropTable(name: "OptimizationSolutions");
        migrationBuilder.DropTable(name: "OptimizationRuns");
        migrationBuilder.DropTable(name: "Crops");
        migrationBuilder.DropTable(name: "Farms");
        migrationBuilder.DropTable(name: "Users");
    }
}
