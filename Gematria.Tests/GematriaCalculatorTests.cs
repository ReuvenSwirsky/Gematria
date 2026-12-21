using Xunit;

namespace Gematria.Tests;

public class GematriaCalculatorTests
{
    [Theory]
    [InlineData(GematriaMethod.Hechrechi)]
    [InlineData(GematriaMethod.Gadol)]
    [InlineData(GematriaMethod.Siduri)]
    [InlineData(GematriaMethod.Katan)]
    public void EmptyInput_ScoresZero(GematriaMethod method)
    {
        Assert.Equal(0, GematriaCalculator.Calculate(null, method));
        Assert.Equal(0, GematriaCalculator.Calculate(string.Empty, method));
        Assert.Equal(string.Empty, GematriaCalculator.FormatBreakdown(string.Empty, method));
        Assert.Empty(GematriaCalculator.GetBreakdown(null, method));
    }

    [Theory]
    [InlineData("שלום", 376)]
    [InlineData("חי", 18)]
    [InlineData("אמת", 441)]
    public void Hechrechi_UsesStandardValues(string text, long expected)
    {
        Assert.Equal(expected, GematriaCalculator.Calculate(text, GematriaMethod.Hechrechi));
    }

    [Theory]
    [InlineData('ך', 20, 500, 11, 2)]
    [InlineData('ם', 40, 600, 13, 4)]
    [InlineData('ן', 50, 700, 14, 5)]
    [InlineData('ף', 80, 800, 17, 8)]
    [InlineData('ץ', 90, 900, 18, 9)]
    public void FinalLetters_UseMethodSpecificValues(
        char letter,
        int hechrechi,
        int gadol,
        int siduri,
        int katan)
    {
        Assert.Equal(hechrechi, GematriaCalculator.GetLetterValue(letter, GematriaMethod.Hechrechi));
        Assert.Equal(gadol, GematriaCalculator.GetLetterValue(letter, GematriaMethod.Gadol));
        Assert.Equal(siduri, GematriaCalculator.GetLetterValue(letter, GematriaMethod.Siduri));
        Assert.Equal(katan, GematriaCalculator.GetLetterValue(letter, GematriaMethod.Katan));
    }

    [Fact]
    public void Gadol_ElevatesFinalFormsInWords()
    {
        Assert.Equal(376, GematriaCalculator.Calculate("שלום", GematriaMethod.Hechrechi));
        Assert.Equal(936, GematriaCalculator.Calculate("שלום", GematriaMethod.Gadol));
        Assert.Equal(500 + 600 + 700 + 800 + 900, GematriaCalculator.Calculate("ךםןףץ", GematriaMethod.Gadol));
    }

    [Fact]
    public void Siduri_UsesAlphabetPositionsAndSharedFinals()
    {
        // ש=21, ל=12, ו=6, ם=13
        Assert.Equal(52, GematriaCalculator.Calculate("שלום", GematriaMethod.Siduri));
        Assert.Equal(
            GematriaCalculator.Calculate("כמנפצ", GematriaMethod.Siduri),
            GematriaCalculator.Calculate("ךםןףץ", GematriaMethod.Siduri));
        Assert.Equal(22, GematriaCalculator.GetLetterValue('ת', GematriaMethod.Siduri));
    }

    [Fact]
    public void Katan_ReducesStandardValuesCyclically()
    {
        // ש=300 -> 3, ל=30 -> 3, ו=6 -> 6, ם=40 -> 4
        Assert.Equal(16, GematriaCalculator.Calculate("שלום", GematriaMethod.Katan));
        Assert.Equal(1, GematriaCalculator.GetLetterValue('י', GematriaMethod.Katan));
        Assert.Equal(1, GematriaCalculator.GetLetterValue('ק', GematriaMethod.Katan));
        Assert.Equal(4, GematriaCalculator.GetLetterValue('ת', GematriaMethod.Katan));
        Assert.Equal(
            GematriaCalculator.GetLetterValue('כ', GematriaMethod.Katan),
            GematriaCalculator.GetLetterValue('ך', GematriaMethod.Katan));
    }

    [Theory]
    [InlineData(GematriaMethod.Hechrechi, 522)]
    [InlineData(GematriaMethod.Gadol, 1642)]
    [InlineData(GematriaMethod.Siduri, 99)]
    [InlineData(GematriaMethod.Katan, 36)]
    public void MultiWordPhrases_SumEveryHebrewLetter(GematriaMethod method, long expected)
    {
        // שלום עולם: Hechrechi 376+146, Gadol 936+706, Siduri 52+47, Katan 16+20
        Assert.Equal(expected, GematriaCalculator.Calculate("שלום עולם", method));
        Assert.Equal(expected, GematriaCalculator.Calculate("שלום  עולם", method));
    }

    [Theory]
    [InlineData(GematriaMethod.Hechrechi, 376)]
    [InlineData(GematriaMethod.Gadol, 936)]
    [InlineData(GematriaMethod.Siduri, 52)]
    [InlineData(GematriaMethod.Katan, 16)]
    public void PunctuationAndNonHebrewCharacters_CountAsZero(GematriaMethod method, long expected)
    {
        Assert.Equal(expected, GematriaCalculator.Calculate("שלום!", method));
        Assert.Equal(expected, GematriaCalculator.Calculate("ש-ל-ו-ם", method));
        Assert.Equal(expected, GematriaCalculator.Calculate("שלום 123 abc", method));
        Assert.Equal(0, GematriaCalculator.Calculate("Hello, world! 42", method));
        Assert.Equal(0, GematriaCalculator.Calculate(".,;:!? ", method));
    }

    [Fact]
    public void Breakdown_ListsHebrewLettersAndSkipsOtherCharacters()
    {
        Assert.Equal("ש 300 + ל 30 + ו 6 + ם 40", GematriaCalculator.FormatBreakdown("שלום", GematriaMethod.Hechrechi));
        Assert.Equal("ש 300 + ל 30 + ו 6 + ם 600", GematriaCalculator.FormatBreakdown("שלום", GematriaMethod.Gadol));
        Assert.Equal("ש 300 + ל 30 + ו 6 + ם 40", GematriaCalculator.FormatBreakdown("שלום!", GematriaMethod.Hechrechi));
    }

    [Fact]
    public void Keypad_ContainsTwentySevenHebrewLettersIncludingFinals()
    {
        Assert.Equal(27, GematriaCalculator.KeypadLetters.Count);
        Assert.Equal(
            new[] { 'א', 'ב', 'ג', 'ד', 'ה', 'ו', 'ז', 'ח', 'ט', 'י', 'כ', 'ך', 'ל', 'מ', 'ם', 'נ', 'ן', 'ס', 'ע', 'פ', 'ף', 'צ', 'ץ', 'ק', 'ר', 'ש', 'ת' },
            GematriaCalculator.KeypadLetters);
        Assert.Contains('ך', GematriaCalculator.KeypadLetters);
        Assert.Contains('ם', GematriaCalculator.KeypadLetters);
        Assert.Contains('ן', GematriaCalculator.KeypadLetters);
        Assert.Contains('ף', GematriaCalculator.KeypadLetters);
        Assert.Contains('ץ', GematriaCalculator.KeypadLetters);
    }

    [Theory]
    [InlineData('א', 1)]
    [InlineData('י', 10)]
    [InlineData('כ', 20)]
    [InlineData('ק', 100)]
    [InlineData('ר', 200)]
    [InlineData('ש', 300)]
    [InlineData('ת', 400)]
    public void Hechrechi_LetterValuesMatchTraditionalTable(char letter, int expected)
    {
        Assert.Equal(expected, GematriaCalculator.GetLetterValue(letter, GematriaMethod.Hechrechi));
    }

    [Fact]
    public void MethodFromIndex_MapsComboBoxOrder()
    {
        Assert.Equal(GematriaMethod.Hechrechi, GematriaCalculator.MethodFromIndex(0));
        Assert.Equal(GematriaMethod.Gadol, GematriaCalculator.MethodFromIndex(1));
        Assert.Equal(GematriaMethod.Siduri, GematriaCalculator.MethodFromIndex(2));
        Assert.Equal(GematriaMethod.Katan, GematriaCalculator.MethodFromIndex(3));
        Assert.Equal(GematriaMethod.Hechrechi, GematriaCalculator.MethodFromIndex(-1));
    }
}
