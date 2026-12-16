using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Класс для предобработки строк файла
/// </summary>
public class FileTextProcessor(
    IEnumerable<IWordTransformer> transformers,
    IEnumerable<IWordFilter> filters)
{
    public string[] Process(string[] lines)
    {
        return lines
            .Select(line => transformers.Aggregate(
                line, (word, transformer) => transformer.Transform(word)))
            .Where(word => filters.All(filter => filter.IsAllowed(word)))
            .ToArray();
    }
}