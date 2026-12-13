using System;

public static class Alphabet
{
    private const string HEBREW = "אבגדהוזחטיכלמנסעפצקרשת";
    private const string ENGLISH = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string GREEK = "ΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ";

    public static char GetLetter(WordingLanguage language, int index)
    {
        string selectedLanguage = language switch
        {
            WordingLanguage.Hebrew => HEBREW,
            WordingLanguage.English => ENGLISH,
            WordingLanguage.Greek => GREEK,
            _ => throw new ArgumentOutOfRangeException(nameof(language), $"Unsupported language: {language}")
        };

        if (index < 1 || index > selectedLanguage.Length)
            throw new ArgumentOutOfRangeException(nameof(index), $"Position must be between 1 and {selectedLanguage.Length} for {language}.");

        return selectedLanguage[index - 1];
    }
}
