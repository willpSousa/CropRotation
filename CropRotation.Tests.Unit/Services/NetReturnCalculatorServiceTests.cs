using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Services;
using FluentAssertions;

namespace CropRotation.Tests.Unit.Services;

public class NetReturnCalculatorServiceTests
{
    private readonly NetReturnCalculatorService _sut = new();

    private static Crop BuildCotton(int id = 1)
    {
        var crop = Crop.Create("Cotton", "CT");
        SetId(crop, id);

        var adj = RotationYieldAdjustment.Create(id, yieldFactor: 1.15m);
        SetId(adj, 100 + id);
        crop.AddRotationAdjustment(adj);

        crop.AddHistoricalData(2010, "2010/2011", "MT", yieldKgPerHa: 500, pricePerKg: 1.5m, costPerHa: 400);
        return crop;
    }

    private static Crop BuildCorn(int id = 2)
    {
        var crop = Crop.Create("Corn", "CR");
        SetId(crop, id);

        var adj = RotationYieldAdjustment.Create(id, yieldFactor: 1.10m);
        SetId(adj, 100 + id);
        crop.AddRotationAdjustment(adj);

        crop.AddHistoricalData(2010, "2010/2011", "MT", yieldKgPerHa: 6000, pricePerKg: 0.12m, costPerHa: 400);
        return crop;
    }

    [Fact]
    public void ComputeMeanNetReturns_Monoculture_NoAdjustment()
    {
        var cotton = BuildCotton();
        // Cotton monoculture — 2-year total per ha:
        // year 1 (base): 1.5 * 500 - 400 = 350
        // year 2 (base, same crop): 1.5 * 500 - 400 = 350
        // total = 700
        var result = _sut.ComputeMeanNetReturns([cotton]);
        result[(1, 1)].Should().BeApproximately(700.0, precision: 0.01);
    }

    [Fact]
    public void ComputeMeanNetReturns_Rotation_AppliesYieldFactor()
    {
        var cotton = BuildCotton(1);
        var corn = BuildCorn(2);

        var result = _sut.ComputeMeanNetReturns([cotton, corn]);

        // Corn→Cotton — 2-year total per ha:
        // year 1 (Corn base):    0.12 * 6000 - 400 = 320
        // year 2 (Cotton adj):   1.5 * (500 * 1.15) - 400 = 462.5
        // total = 782.5
        result[(2, 1)].Should().BeApproximately(782.5, precision: 0.01);
    }

    [Fact]
    public void ComputeMeanNetReturns_CornRotation_AppliesYieldFactor()
    {
        var cotton = BuildCotton(1);
        var corn = BuildCorn(2);

        var result = _sut.ComputeMeanNetReturns([cotton, corn]);

        // Cotton→Corn — 2-year total per ha:
        // year 1 (Cotton base):  1.5 * 500 - 400 = 350
        // year 2 (Corn adj):     0.12 * (6000 * 1.10) - 400 = 392
        // total = 742
        result[(1, 2)].Should().BeApproximately(742.0, precision: 0.01);
    }

    [Fact]
    public void ComputeHistoricalNetReturns_ContainsExpectedKeys()
    {
        var cotton = BuildCotton(1);
        var corn = BuildCorn(2);

        var result = _sut.ComputeHistoricalNetReturns([cotton, corn]);

        result.Should().ContainKey((1, 1, 2010)); // CT monoculture, 2010
        result.Should().ContainKey((1, 2, 2010)); // CT→CR, 2010
        result.Should().ContainKey((2, 1, 2010)); // CR→CT, 2010
        result.Should().ContainKey((2, 2, 2010)); // CR monoculture, 2010
    }

    [Fact]
    public void ComputeHistoricalNetReturns_Monoculture_MatchesBaseline()
    {
        var cotton = BuildCotton(1);
        var result = _sut.ComputeHistoricalNetReturns([cotton]);
        // CT monoculture 2010 — 2-year total per ha:
        // year 1 (base): 1.5 * 500 - 400 = 350
        // year 2 (base): 1.5 * 500 - 400 = 350
        // total = 700
        result[(1, 1, 2010)].Should().BeApproximately(700.0, precision: 0.01);
    }

    private static void SetId<T>(T entity, int id) where T : CropRotation.Domain.Common.Entity
    {
        var prop = typeof(CropRotation.Domain.Common.Entity)
            .GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        prop?.SetValue(entity, id);
    }
}
