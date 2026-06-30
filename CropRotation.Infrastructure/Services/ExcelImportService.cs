using ClosedXML.Excel;
using CropRotation.Application.Interfaces;

namespace CropRotation.Infrastructure.Services;

public class ExcelImportService : IExcelImportService
{
    private static readonly string[] CropHeaders = ["Nome", "Código", "Descrição", "Ativo"];
    private static readonly string[] HistoryHeaders = ["Código", "Safra", "Ano", "UF", "Produção (kg/ha)", "Preço ($/kg)", "Custo ($/ha)"];
    private static readonly string[] AdjustmentHeaders = ["Código (Seguinte)", "Código (Precedente)", "Fator de Rendimento"];

    private static readonly HashSet<string> ValidUFs =
    [
        "AC","AL","AP","AM","BA","CE","DF","ES","GO",
        "MA","MT","MS","MG","PA","PB","PR","PE","PI",
        "RJ","RN","RS","RO","RR","SC","SP","SE","TO"
    ];

    public ExcelImportData ParseCropsFile(Stream fileStream)
    {
        var crops = new List<CropImportRow>();
        var history = new List<CropHistoricalDataImportRow>();
        var adjustments = new List<RotationAdjustmentImportRow>();
        var errors = new List<string>();

        using var workbook = new XLWorkbook(fileStream);

        if (!workbook.TryGetWorksheet("Culturas", out var cropSheet))
        {
            errors.Add("Aba 'Culturas' não encontrada na planilha.");
        }
        else
        {
            var lastRow = cropSheet.LastRowUsed()?.RowNumber() ?? 1;
            for (var r = 2; r <= lastRow; r++)
            {
                var name = cropSheet.Cell(r, 1).GetString().Trim();
                var code = cropSheet.Cell(r, 2).GetString().Trim();
                var desc = cropSheet.Cell(r, 3).GetString().Trim();
                var activeStr = cropSheet.Cell(r, 4).GetString().Trim().ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(code))
                    continue;

                if (string.IsNullOrWhiteSpace(name))
                {
                    errors.Add($"Culturas linha {r}: Nome é obrigatório.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(code))
                {
                    errors.Add($"Culturas linha {r}: Código é obrigatório.");
                    continue;
                }

                var isActive = activeStr is not ("false" or "0" or "não" or "nao" or "inativo");
                crops.Add(new CropImportRow(name, code, string.IsNullOrWhiteSpace(desc) ? null : desc, isActive, r));
            }
        }

        if (!workbook.TryGetWorksheet("Histórico", out var histSheet))
        {
            errors.Add("Aba 'Histórico' não encontrada na planilha.");
        }
        else
        {
            var currentYear = DateTime.UtcNow.Year;
            var lastRow = histSheet.LastRowUsed()?.RowNumber() ?? 1;
            for (var r = 2; r <= lastRow; r++)
            {
                var code = histSheet.Cell(r, 1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(code))
                    continue;

                var safra = histSheet.Cell(r, 2).GetString().Trim();
                if (string.IsNullOrWhiteSpace(safra))
                {
                    errors.Add($"Histórico linha {r}: Safra é obrigatória.");
                    continue;
                }
                if (!int.TryParse(histSheet.Cell(r, 3).GetString(), out var year) || year < 1900 || year > currentYear)
                {
                    errors.Add($"Histórico linha {r}: Ano inválido (deve ser entre 1900 e {currentYear}).");
                    continue;
                }
                var uf = histSheet.Cell(r, 4).GetString().Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(uf) || !ValidUFs.Contains(uf))
                {
                    errors.Add($"Histórico linha {r}: UF inválida ('{uf}'). Use a sigla do estado brasileiro (ex: SP, MT, RS).");
                    continue;
                }
                if (!TryGetCellDecimal(histSheet.Cell(r, 5), out var yield) || yield < 0)
                {
                    errors.Add($"Histórico linha {r}: Produção (kg/ha) inválida.");
                    continue;
                }
                if (!TryGetCellDecimal(histSheet.Cell(r, 6), out var price) || price < 0)
                {
                    errors.Add($"Histórico linha {r}: Preço ($/kg) inválido.");
                    continue;
                }
                if (!TryGetCellDecimal(histSheet.Cell(r, 7), out var cost) || cost < 0)
                {
                    errors.Add($"Histórico linha {r}: Custo ($/ha) inválido.");
                    continue;
                }

                history.Add(new CropHistoricalDataImportRow(code, year, safra, uf, yield, price, cost, r));
            }
        }

        if (workbook.TryGetWorksheet("Ajustes", out var adjSheet))
        {
            var lastRow = adjSheet.LastRowUsed()?.RowNumber() ?? 1;
            for (var r = 2; r <= lastRow; r++)
            {
                var followingCode = adjSheet.Cell(r, 1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(followingCode))
                    continue;

                var precedingCode = adjSheet.Cell(r, 2).GetString().Trim();

                if (!TryGetCellDecimal(adjSheet.Cell(r, 3), out var yieldFactor) || yieldFactor <= 0)
                {
                    errors.Add($"Ajustes linha {r}: Fator de Rendimento inválido (deve ser > 0, ex: 1.10).");
                    continue;
                }

                adjustments.Add(new RotationAdjustmentImportRow(
                    followingCode,
                    string.IsNullOrWhiteSpace(precedingCode) ? null : precedingCode,
                    yieldFactor,
                    r));
            }
        }

        return new ExcelImportData(crops, history, adjustments, errors);
    }

    public byte[] GenerateImportTemplate()
    {
        using var workbook = new XLWorkbook();

        var cropSheet = workbook.AddWorksheet("Culturas");
        for (var i = 0; i < CropHeaders.Length; i++)
            cropSheet.Cell(1, i + 1).SetValue(CropHeaders[i]);

        StyleHeaderRow(cropSheet.Row(1));
        cropSheet.Cell(2, 1).SetValue("Algodão");
        cropSheet.Cell(2, 2).SetValue("CT");
        cropSheet.Cell(2, 3).SetValue("Cultura de algodão");
        cropSheet.Cell(2, 4).SetValue("true");
        cropSheet.Cell(3, 1).SetValue("Milho");
        cropSheet.Cell(3, 2).SetValue("CR");
        cropSheet.Cell(3, 3).SetValue("Cultura de milho");
        cropSheet.Cell(3, 4).SetValue("true");
        cropSheet.Cell(4, 1).SetValue("Soja");
        cropSheet.Cell(4, 2).SetValue("SB");
        cropSheet.Cell(4, 3).SetValue("Cultura de soja");
        cropSheet.Cell(4, 4).SetValue("true");
        cropSheet.Columns().AdjustToContents();

        var histSheet = workbook.AddWorksheet("Histórico");
        for (var i = 0; i < HistoryHeaders.Length; i++)
            histSheet.Cell(1, i + 1).SetValue(HistoryHeaders[i]);

        StyleHeaderRow(histSheet.Row(1));

        object[,] examples =
        {
            { "CT", "2003/2004", 2003, "MT",  958.5,  2.028, 1200.0 },
            { "CT", "2004/2005", 2004, "MT",  893.2,  2.315, 1200.0 },
            { "CT", "2005/2006", 2005, "MT", 1024.7,  1.874, 1200.0 },
            { "CR", "2003/2004", 2003, "MT", 7980.0,  0.237,  850.0 },
            { "CR", "2004/2005", 2004, "MT", 8450.0,  0.244,  850.0 },
            { "SB", "2003/2004", 2003, "MT", 2650.0,  0.432,  450.0 },
            { "SB", "2004/2005", 2004, "MT", 2720.0,  0.441,  450.0 },
        };
        for (var r = 0; r < examples.GetLength(0); r++)
            for (var c = 0; c < examples.GetLength(1); c++)
                histSheet.Cell(r + 2, c + 1).SetValue(examples[r, c]?.ToString());

        histSheet.Columns().AdjustToContents();

        var adjSheet = workbook.AddWorksheet("Ajustes");
        for (var i = 0; i < AdjustmentHeaders.Length; i++)
            adjSheet.Cell(1, i + 1).SetValue(AdjustmentHeaders[i]);

        StyleHeaderRow(adjSheet.Row(1));

        object[,] adjExamples =
        {
            { "CT", "",   1.15 },
            { "CR", "",   1.10 },
            { "SB", "",   1.10 },
            { "SB", "CR", 1.12 },
        };
        for (var r = 0; r < adjExamples.GetLength(0); r++)
            for (var c = 0; c < adjExamples.GetLength(1); c++)
                adjSheet.Cell(r + 2, c + 1).SetValue(adjExamples[r, c]?.ToString());

        adjSheet.Columns().AdjustToContents();

        var noteRow = adjExamples.GetLength(0) + 3;
        adjSheet.Cell(noteRow, 1).SetValue("Nota: deixe 'Código (Precedente)' vazio para aplicar o ajuste a qualquer cultura anterior.");
        adjSheet.Cell(noteRow, 1).Style.Font.Italic = true;
        adjSheet.Cell(noteRow, 1).Style.Font.FontColor = XLColor.Gray;
        adjSheet.Range(noteRow, 1, noteRow, 3).Merge();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }

    private static void StyleHeaderRow(IXLRow row)
    {
        row.Style.Font.Bold = true;
        row.Style.Fill.BackgroundColor = XLColor.FromHtml("#1976D2");
        row.Style.Font.FontColor = XLColor.White;
    }

    private static bool TryGetCellDecimal(IXLCell cell, out decimal value)
    {
        try
        {
            value = cell.GetValue<decimal>();
            return true;
        }
        catch
        {
            var str = cell.GetString().Trim().Replace(',', '.');
            return decimal.TryParse(str, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out value);
        }
    }
}
