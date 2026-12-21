using System.Collections.ObjectModel;

namespace Gematria;

/// <summary>
/// Shared Gematria scoring used by the Windows WinUI app and the Linux Avalonia app.
/// </summary>
public static class GematriaCalculator
{
    private static readonly IReadOnlyDictionary<char, int> LetterValues = new Dictionary<char, int>
    {
        ['א'] = 1,
        ['ב'] = 2,
        ['ג'] = 3,
        ['ד'] = 4,
        ['ה'] = 5,
        ['ו'] = 6,
        ['ז'] = 7,
        ['ח'] = 8,
        ['ט'] = 9,
        ['י'] = 10,
        ['כ'] = 20,
        ['ך'] = 20,
        ['ל'] = 30,
        ['מ'] = 40,
        ['ם'] = 40,
        ['נ'] = 50,
        ['ן'] = 50,
        ['ס'] = 60,
        ['ע'] = 70,
        ['פ'] = 80,
        ['ף'] = 80,
        ['צ'] = 90,
        ['ץ'] = 90,
        ['ק'] = 100,
        ['ר'] = 200,
        ['ש'] = 300,
        ['ת'] = 400
    };

    private static readonly IReadOnlyDictionary<char, int> FinalLetterValues = new Dictionary<char, int>
    {
        ['ך'] = 500,
        ['ם'] = 600,
        ['ן'] = 700,
        ['ף'] = 800,
        ['ץ'] = 900
    };

    private static readonly IReadOnlyDictionary<char, int> OrdinalValues = new Dictionary<char, int>
    {
        ['א'] = 1,
        ['ב'] = 2,
        ['ג'] = 3,
        ['ד'] = 4,
        ['ה'] = 5,
        ['ו'] = 6,
        ['ז'] = 7,
        ['ח'] = 8,
        ['ט'] = 9,
        ['י'] = 10,
        ['כ'] = 11,
        ['ך'] = 11,
        ['ל'] = 12,
        ['מ'] = 13,
        ['ם'] = 13,
        ['נ'] = 14,
        ['ן'] = 14,
        ['ס'] = 15,
        ['ע'] = 16,
        ['פ'] = 17,
        ['ף'] = 17,
        ['צ'] = 18,
        ['ץ'] = 18,
        ['ק'] = 19,
        ['ר'] = 20,
        ['ש'] = 21,
        ['ת'] = 22
    };

    private static readonly char[] KeypadLetterArray =
    {
        'א', 'ב', 'ג', 'ד', 'ה', 'ו', 'ז',
        'ח', 'ט', 'י', 'כ', 'ך', 'ל', 'מ',
        'ם', 'נ', 'ן', 'ס', 'ע', 'פ', 'ף',
        'צ', 'ץ', 'ק', 'ר', 'ש', 'ת'
    };

    public static IReadOnlyList<char> KeypadLetters { get; } = new ReadOnlyCollection<char>(KeypadLetterArray);

    public static bool IsHebrewLetter(char character) => LetterValues.ContainsKey(character);

    public static int GetLetterValue(char character, GematriaMethod method)
    {
        if (!LetterValues.TryGetValue(character, out int standardValue))
        {
            return 0;
        }

        return method switch
        {
            GematriaMethod.Gadol when FinalLetterValues.TryGetValue(character, out int finalValue) => finalValue,
            GematriaMethod.Siduri => OrdinalValues[character],
            GematriaMethod.Katan => (standardValue - 1) % 9 + 1,
            _ => standardValue
        };
    }

    public static long Calculate(string? text, GematriaMethod method)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        long total = 0;
        foreach (char character in text)
        {
            total += GetLetterValue(character, method);
        }

        return total;
    }

    public static IReadOnlyList<LetterContribution> GetBreakdown(string? text, GematriaMethod method)
    {
        if (string.IsNullOrEmpty(text))
        {
            return Array.Empty<LetterContribution>();
        }

        var contributions = new List<LetterContribution>(text.Length);
        foreach (char character in text)
        {
            bool isHebrew = IsHebrewLetter(character);
            contributions.Add(new LetterContribution(character, GetLetterValue(character, method), isHebrew));
        }

        return contributions;
    }

    public static string FormatBreakdown(string? text, GematriaMethod method)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var parts = new List<string>();
        foreach (LetterContribution contribution in GetBreakdown(text, method))
        {
            if (contribution.IsHebrewLetter)
            {
                parts.Add($"{contribution.Character} {contribution.Value}");
            }
        }

        return string.Join(" + ", parts);
    }

    public static string GetMethodDescription(GematriaMethod method) => method switch
    {
        GematriaMethod.Gadol => "Final forms use elevated values: Kaf sofit 500, Mem sofit 600, Nun sofit 700, Pe sofit 800, Tsadi sofit 900.",
        GematriaMethod.Siduri => "Letters use alphabet positions 1–22; final forms share their base-letter position.",
        GematriaMethod.Katan => "Each letter’s standard value is reduced cyclically to 1–9; final forms match their base letters.",
        _ => "Letters use values 1–400; final forms keep their base-letter values."
    };

    public static GematriaMethod MethodFromIndex(int selectedIndex) => selectedIndex switch
    {
        1 => GematriaMethod.Gadol,
        2 => GematriaMethod.Siduri,
        3 => GematriaMethod.Katan,
        _ => GematriaMethod.Hechrechi
    };
}
