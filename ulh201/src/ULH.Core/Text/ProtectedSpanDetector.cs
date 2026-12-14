using System.Text.RegularExpressions;

namespace ULH.Core.Text;

public static partial class ProtectedSpanDetector
{
    [GeneratedRegex(@"(?i)\b(?:https?://|ftp://|www\.)[^\s<>]+|\b[A-Z0-9._%+\-]+@[A-Z0-9.\-]+\.[A-Z]{2,}\b", RegexOptions.Compiled)]
    private static partial Regex UrlOrEmailRegex();

    public static bool IsProtectedToken(string token) =>
        token.Contains("://", StringComparison.OrdinalIgnoreCase) ||
        token.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ||
        token.Contains('@') || token.Contains('\\') || token.Contains('/') ||
        token.StartsWith('#') || token.StartsWith('$');
}
