namespace ULH.Core.Language;

/// <summary>
/// Conservative language gate. Implementations must return Ambiguous rather than guessing
/// when a token may belong to Uzbek and another language.
/// </summary>
public interface ILanguageClassifier
{
    LanguageDecision ClassifyToken(string token, DetectedScript script);
}
