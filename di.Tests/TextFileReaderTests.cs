using FractalPainting.Infrastructure.FileReaders;
using AwesomeAssertions;

namespace di.Tests;

public class TextFileReaderTests
{
    private readonly string _fixtureDirectoryPath = Path.Combine(
        AppContext.BaseDirectory,
        "TestData",
        "txt"
    );

    private const string TxtFileName = "lowercase_words.txt";
    
    [Test]
    public void TxtFileReader_ReadsFileLinesCorrectly()
    {
        var filePath = Path.Combine(_fixtureDirectoryPath, TxtFileName);
        var txtReader = new TxtFileReader();
        var expected = new[] { "qwe", "rty", "uio", "asd", "fgh" };

        var result = txtReader.ReadLines(filePath);
        result.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
    }
}