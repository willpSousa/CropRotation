//using CropRotation.Domain.Aggregates.Crops;
//using CropRotation.Domain.Aggregates.Farms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CropRotation.Infrastructure.Persistence.Seed;

public class DataSeeder(AppDbContext context, ILogger<DataSeeder> logger)
{
    //private const short DemoUserId = 2;
    //private const string UF = "GO";

    public async Task SeedAsync()
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
        {
            logger.LogInformation("Database already seeded — skipping.");
            return;
        }

        await UserSeed.SeedAsync(context);

        //logger.LogInformation("Seed database with initial Crop Historical Data");

        //var cotton = Crop.Create("Algodão", "AGD");
        //var corn = Crop.Create("Milho", "MLO");
        //var soybeans = Crop.Create("Soja", "SJ");

        //cotton.AddRotationAdjustment(
        //    RotationYieldAdjustment.Create(cotton.Id, yieldFactor: 1.15m));

        //corn.AddRotationAdjustment(
        //    RotationYieldAdjustment.Create(corn.Id, yieldFactor: 1.10m));

        //soybeans.AddRotationAdjustment(
        //    RotationYieldAdjustment.Create(soybeans.Id, yieldFactor: 1.10m));

        //context.Crops.AddRange(cotton, corn, soybeans);

        //SeedHistoricalData(cotton, baseYear: 2003, years: 10,
        //    basePricePerKg: 2.028m, baseYieldKgPerHa: 958m, costPerHa: 1200m);

        //SeedHistoricalData(corn, baseYear: 2003, years: 10,
        //    basePricePerKg: 0.240m, baseYieldKgPerHa: 8202m, costPerHa: 850m);

        //SeedHistoricalData(soybeans, baseYear: 2003, years: 10,
        //    basePricePerKg: 0.437m, baseYieldKgPerHa: 2704m, costPerHa: 450m);

        //var farm = Farm.Create("Fazenda de testes", 105m, UF, "Fazenda de testes GO, Brasil", DemoUserId);

        //context.Farms.Add(farm);

        await context.SaveChangesAsync();
        //logger.LogInformation("Database seeded successfully.");
    }

    //private static void SeedHistoricalData(
    //    Crop crop, int baseYear, int years,
    //    decimal basePricePerKg, decimal baseYieldKgPerHa, decimal costPerHa)
    //{
    //    var priceResiduals = GetPriceResiduals(crop.Code);
    //    var yieldResiduals = GetYieldResiduals(crop.Code);

    //    for (var i = 0; i < years; i++)
    //    {
    //        var year = baseYear + i;
    //        var safra = $"{year}/{year + 1}";
    //        var price = basePricePerKg * (1 + priceResiduals[i]);
    //        var yield = baseYieldKgPerHa * (1 + yieldResiduals[i]);
    //        crop.AddHistoricalData(year, safra, UF, yield, price, costPerHa);
    //    }
    //}

    //private static decimal[] GetPriceResiduals(string code) => code switch
    //{
    //    "AGD" => [-0.60m, 0.40m, -0.50m, 0.80m, -0.30m, 0.20m, -0.70m, 0.60m, -0.10m, 0.20m],
    //    "MLO" => [-0.20m, 0.10m, -0.15m, 0.25m, -0.08m, 0.12m, -0.18m, 0.22m, -0.05m, -0.03m],
    //    "SJ" => [-0.15m, 0.08m, -0.12m, 0.20m, -0.06m, 0.09m, -0.14m, 0.18m, -0.04m, -0.04m],
    //    _ => new decimal[10]
    //};

    //private static decimal[] GetYieldResiduals(string code) => code switch
    //{
    //    "AGD" => [-0.10m, 0.05m, -0.08m, 0.12m, -0.04m, 0.06m, -0.09m, 0.11m, -0.02m, -0.01m],
    //    "MLO" => [-0.08m, 0.04m, -0.06m, 0.10m, -0.03m, 0.05m, -0.07m, 0.09m, -0.02m, -0.02m],
    //    "SJ" => [-0.08m, 0.04m, -0.06m, 0.10m, -0.03m, 0.05m, -0.07m, 0.09m, -0.02m, -0.02m],
    //    _ => new decimal[10]
    //};
}
