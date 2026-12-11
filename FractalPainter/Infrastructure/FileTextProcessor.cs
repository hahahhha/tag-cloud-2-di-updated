using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Класс для предобработки - приводит слова к нижнему регистру и исключает "скучные" слова
/// </summary>
public class FileTextProcessor(IBoringWordProvider boringWordProvider)
{
    public string[] Process(string[] lines)
    {
        return lines
            .Where(word => !boringWordProvider.IsBoringWord(word))
            .Select(word => word.ToLower())
            .Distinct()
            .ToArray();
    }
}