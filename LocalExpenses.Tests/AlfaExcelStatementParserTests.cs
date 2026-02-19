using ClosedXML.Excel;
using LocalExpenses.App.Parsers;

namespace LocalExpenses.Tests;

public class AlfaExcelStatementParserTests
{
    [Fact]
    public async Task ParseAsync_ShouldParseRows()
    {
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Sheet1");
        ws.Cell("A1").Value = "Номер счета: 12345";
        ws.Cell("A2").Value = "За период с 01.02.2026 по 28.02.2026";
        ws.Cell("A3").Value = "Валюта счета: RUR";
        ws.Cell("A5").Value = "Операции по счету";
        ws.Cell("A6").Value = "Дата операции";
        ws.Cell("B6").Value = "Дата проводки";
        ws.Cell("C6").Value = "Код";
        ws.Cell("D6").Value = "Категория";
        ws.Cell("E6").Value = "Описание";
        ws.Cell("F6").Value = "Сумма в валюте счета";
        ws.Cell("G6").Value = "Статус";
        ws.Cell("A7").Value = "17.02.2026";
        ws.Cell("B7").Value = "18.02.2026";
        ws.Cell("C7").Value = "1";
        ws.Cell("D7").Value = "Еда";
        ws.Cell("E7").Value = "Покупка";
        ws.Cell("F7").Value = "- 228.00";
        ws.Cell("G7").Value = "OK";

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        ms.Position = 0;

        var parser = new AlfaExcelStatementParser();
        var parsed = await parser.ParseAsync(ms, "alfa.xlsx", CancellationToken.None);

        Assert.Equal("12345", parsed.AccountNumber);
        Assert.Single(parsed.Operations);
        Assert.Equal(-228.00m, parsed.Operations[0].Amount);
    }
}
