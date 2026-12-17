using AwesomeAssertions;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class FixedBoringWordProviderTests
{
    private readonly FixedBoringWordProvider filter = new();

    [Test]
    public void IsAllowed_RejectsPrepositionsConjunctionsAndPronouns()
    {
        string[] words = ["на", "и", "она"];

        words.Where(filter.IsAllowed).Should().BeEmpty();
    }

    [Test]
    public void IsAllowed_IgnoresCaseAndSurroundingWhitespace()
    {
        filter.IsAllowed("  ДлЯ ").Should().BeFalse();
    }

    [Test]
    public void IsAllowed_AcceptsWordContainingAPreposition()
    {
        filter.IsAllowed("подсолнух").Should().BeTrue();
    }
}
