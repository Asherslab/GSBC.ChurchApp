using System.Text.RegularExpressions;

namespace GSBC.ChurchApp.Platform.Ui.Maps;

public static partial class MapCredits
{
    private const char NoBreak = ' ';

    public static string Unbroken(string credits) =>
        Phrase().Replace(credits, phrase => phrase.Value.Replace(' ', NoBreak));

    [GeneratedRegex(@"\([^()]*\)|©\s")]
    private static partial Regex Phrase();
}
