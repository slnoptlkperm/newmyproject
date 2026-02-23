using LocalExpenses.App.Parsers;

namespace LocalExpenses.Tests;

public class OzonTextTableParserTests
{
    [Fact]
    public void Parse_ShouldHandleMultiLineDescriptions()
    {
        var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ozon_text_1.txt"));
        var parser = new OzonTextTableParser();
        var ops = parser.Parse(text);

        Assert.Equal(2, ops.Count);
        Assert.Equal("8805639898", ops[0].ExternalCode);
        Assert.Contains("продолжение", ops[0].Description);
        Assert.Equal(-228.00m, ops[0].Amount);
        Assert.Equal(1000.00m, ops[1].Amount);
    }

    [Fact]
    public void Parse_ShouldHandleNoTimeAndLargeAmounts()
    {
        var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ozon_text_2.txt"));
        var parser = new OzonTextTableParser();
        var ops = parser.Parse(text);

        Assert.Equal(2, ops.Count);
        Assert.Equal(new DateTime(2026, 2, 10, 0, 0, 0), ops[0].OperationDate);
        Assert.Equal(-15000.00m, ops[0].Amount);
    }
}
