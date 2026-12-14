using ULH.Core.Language;
using ULH.Core.Text;
using Xunit;

namespace ULH.Core.Tests;
public class TransliteratorTests
{
    private readonly UzbekTransliterator _engine = new(new ConservativeDictionaryClassifier());

    [Theory]
    [InlineData("Shahar", "Şahar")]
    [InlineData("Chiroyli", "Çiroyli")]
    [InlineData("G'alaba", "Ğalaba")]
    [InlineData("O‘zbekiston", "Özbekiston")]
    [InlineData("G`alaba", "Ğalaba")]
    [InlineData("O‘quvchi", "Öquvchi")]
    public void Converts_known_uzbek_words(string input, string expected) => Assert.Equal(expected, _engine.Convert(input).ConvertedText);

    [Theory]
    [InlineData("Shakespeare")]
    [InlineData("Change")]
    [InlineData("Школа")]
    [InlineData("Что")]
    [InlineData("don't")]
    [InlineData("O'Connor")]
    public void Leaves_unknown_or_foreign_words_unchanged(string input) => Assert.Equal(input, _engine.Convert(input).ConvertedText);

    [Fact]
    public void Protects_urls_and_email()
    {
        const string input = "https://shahar.uz user@example.com";
        Assert.Equal(input, _engine.Convert(input).ConvertedText);
    }

    [Fact]
    public void Converts_uzbek_cyrillic_letters()
    {
        var result = _engine.Convert("Ғалаба Ўзбекистон");
        Assert.Equal("Ğалаба Öзбекистон", result.ConvertedText);
    }
}
