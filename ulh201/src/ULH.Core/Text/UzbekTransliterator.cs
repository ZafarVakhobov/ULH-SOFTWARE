using System.Text;
using System.Text.RegularExpressions;
using ULH.Core.Language;
using ULH.Core.Models;

namespace ULH.Core.Text;

public sealed class UzbekTransliterator
{
    private readonly ILanguageClassifier _classifier;
    private static readonly Regex TokenRegex = new(@"(?<protected>(?i:https?://|ftp://|www\.)[^\s<>]+|(?i:[A-Z0-9._%+\-]+@[A-Z0-9.\-]+\.[A-Z]{2,})|`[^`]*`)|(?<word>[\p{L}\p{M}]+(?:[’'‘`ʻʼ][\p{L}\p{M}]+)*)|(?<other>[^\p{L}\p{M}]+)", RegexOptions.Compiled);

    public UzbekTransliterator(ILanguageClassifier classifier) => _classifier = classifier;

    public ConversionResult Convert(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var script = DetectScript(input);
        var changes = new List<ConversionChange>();
        var output = new StringBuilder(input.Length);
        var warnings = new List<string>();
        var offset = 0;

        foreach (Match match in TokenRegex.Matches(input))
        {
            var token = match.Value;
            if (match.Groups["protected"].Success || !token.Any(char.IsLetter) || ProtectedSpanDetector.IsProtectedToken(token)) { output.Append(token); offset += token.Length; continue; }

            var decision = _classifier.ClassifyToken(token, script);
            if (decision != LanguageDecision.Uzbek)
            {
                output.Append(token);
                if (decision == LanguageDecision.Ambiguous) warnings.Add($"Неоднозначный токен оставлен без изменений: {token}");
                offset += token.Length;
                continue;
            }

            var converted = ConvertUzbekToken(token, script, out var tokenChanges);
            output.Append(converted);
            foreach (var change in tokenChanges)
                changes.Add(change with { Start = offset + change.Start });
            offset += token.Length;
        }

        return new ConversionResult(input, output.ToString(), script,
            changes.Count > 0 ? LanguageDecision.Uzbek : LanguageDecision.Ambiguous,
            changes, warnings.Distinct().ToArray());
    }

    private static string ConvertUzbekToken(string token, DetectedScript script, out List<ConversionChange> changes)
    {
        changes = [];
        if (script == DetectedScript.Cyrillic || token.Any(c => c is 'Ғ' or 'ғ' or 'Ў' or 'ў' or 'Ш' or 'ш' or 'Ч' or 'ч'))
        {
            var map = new Dictionary<char, char> { ['Ш']='Ş', ['ш']='ş', ['Ч']='Ç', ['ч']='ç', ['Ғ']='Ğ', ['ғ']='ğ', ['Ў']='Ö', ['ў']='ö' };
            var sb = new StringBuilder(token.Length);
            for (var i = 0; i < token.Length; i++)
            {
                var c = token[i];
                if (map.TryGetValue(c, out var replacement)) { changes.Add(new(i, 1, c.ToString(), replacement.ToString(), "Cyrillic Uzbek letter")); sb.Append(replacement); }
                else sb.Append(c);
            }
            return sb.ToString();
        }

        // Longest digraphs first. Apostrophe variants are accepted only for G/O pairs.
        var result = new StringBuilder(token.Length);
        for (var i = 0; i < token.Length;)
        {
            var remaining = token.AsSpan(i);
            if (remaining.Length >= 2 && remaining[..2].Equals("sh", StringComparison.OrdinalIgnoreCase))
            { AppendReplacement(token, i, 2, "Ş", "ş", "Sh -> Ş", result, changes); i += 2; continue; }
            if (remaining.Length >= 2 && remaining[..2].Equals("ch", StringComparison.OrdinalIgnoreCase))
            { AppendReplacement(token, i, 2, "Ç", "ç", "Ch -> Ç", result, changes); i += 2; continue; }
            if (remaining.Length >= 2 && (remaining[0] is 'g' or 'G') && IsApostrophe(remaining[1]))
            { AppendReplacement(token, i, 2, "Ğ", "ğ", "G-apostrophe -> Ğ", result, changes); i += 2; continue; }
            if (remaining.Length >= 2 && (remaining[0] is 'o' or 'O') && IsApostrophe(remaining[1]))
            { AppendReplacement(token, i, 2, "Ö", "ö", "O-apostrophe -> Ö", result, changes); i += 2; continue; }
            result.Append(token[i]); i++;
        }
        return result.ToString();
    }

    private static bool IsApostrophe(char c) => c is '\'' or '`' or '‘' or '’' or 'ʻ' or 'ʼ' or '´';

    private static void AppendReplacement(string original, int index, int length, string upper, string lower, string rule, StringBuilder output, List<ConversionChange> changes)
    {
        var source = original.Substring(index, length);
        var isUpper = char.IsUpper(source[0]);
        var replacement = isUpper ? upper : lower;
        changes.Add(new(index, length, source, replacement, rule));
        output.Append(replacement);
    }

    private static DetectedScript DetectScript(string value)
    {
        var latin = value.Any(c => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or 'Ş' or 'ş' or 'Ç' or 'ç' or 'Ğ' or 'ğ' or 'Ö' or 'ö');
        var cyrillic = value.Any(c => c is >= 'А' and <= 'я' or 'Ё' or 'ё' or 'Ғ' or 'ғ' or 'Ў' or 'ў' or 'Қ' or 'қ');
        return (latin, cyrillic) switch { (true, true) => DetectedScript.Mixed, (true, false) => DetectedScript.Latin, (false, true) => DetectedScript.Cyrillic, _ => DetectedScript.Unknown };
    }
}
