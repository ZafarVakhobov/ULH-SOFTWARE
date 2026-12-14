namespace ULH.Core.Language;

/// <summary>
/// Safe starter classifier. It only converts tokens found in an explicit Uzbek lexicon
/// or containing unambiguous Uzbek orthographic markers. Unknown tokens are left unchanged.
/// Replace/extend the lexicon with a reviewed, licensed Uzbek corpus in a later milestone.
/// </summary>
public sealed class ConservativeDictionaryClassifier : ILanguageClassifier
{
    private readonly HashSet<string> _uzbekWords;
    private readonly HashSet<string> _foreignWords;

    public ConservativeDictionaryClassifier(IEnumerable<string>? uzbekWords = null, IEnumerable<string>? foreignWords = null)
    {
        _uzbekWords = new HashSet<string>((uzbekWords ?? DefaultUzbekWords).Select(Normalize), StringComparer.OrdinalIgnoreCase);
        _foreignWords = new HashSet<string>((foreignWords ?? []).Select(Normalize), StringComparer.OrdinalIgnoreCase);
    }

    public LanguageDecision ClassifyToken(string token, DetectedScript script)
    {
        var normalized = Normalize(token);
        if (_foreignWords.Contains(normalized)) return LanguageDecision.Foreign;
        if (_uzbekWords.Contains(normalized)) return LanguageDecision.Uzbek;

        // Uzbek Cyrillic-specific letters are useful evidence, but are not enough on their own
        // for arbitrary mixed-script tokens. Uzbek Latin q/x are also not exclusive markers.
        if (script == DetectedScript.Cyrillic && token.Any(c => c is 'Ғ' or 'ғ' or 'Ў' or 'ў' or 'Қ' or 'қ'))
            return LanguageDecision.Uzbek;

        // Do not classify arbitrary apostrophe-containing words as Uzbek:
        // English contractions and foreign names commonly contain apostrophes.
        // G'/O' forms are accepted only when confirmed by the reviewed Uzbek lexicon.

        return LanguageDecision.Ambiguous;
    }

    private static string Normalize(string value) => value.Trim().Replace('’', '\'').Replace('‘', '\'').Replace('`', '\'').Replace('ʻ', '\'').Replace('ʼ', '\'').ToLowerInvariant();

    private static readonly string[] DefaultUzbekWords =
    [
        "shahar", "shaxs", "sharq", "shirin", "shifokor", "shukr", "sharoit", "shuningdek",
        "chiroyli", "chiqish", "chunki", "chegara", "chorak", "chora", "choy", "uchun",
        "g'alaba", "g'oya", "g'isht", "g'ayrat", "g'arb", "g'urur", "o'zbekiston", "o'zbek",
        "o'qituvchi", "o'quvchi", "o'simlik", "o'rta", "o'zaro", "o'tish", "o'tgan", "o'sha",
        "шаҳар", "шахс", "шарқ", "ширин", "шифокор", "шукр", "шароит", "шунингдек",
        "чиройли", "чиқиш", "чунки", "чегара", "чорак", "чора", "чой", "учун",
        "ғалаба", "ғоя", "ғишт", "ғайрат", "ғарб", "ғурур", "ўзбекистон", "ўзбек",
        "ўқитувчи", "ўқувчи", "ўсимлик", "ўрта", "ўзаро", "ўтиш", "ўтган", "ўша"
    ];
}
