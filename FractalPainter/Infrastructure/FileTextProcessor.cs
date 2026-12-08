using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Класс для предобработки - приводит слова к нижнему регистру и исключает "скучные" слова
/// </summary>
public class FileTextProcessor
{
    public string[] Process(string[] lines, IStopWordProvider stopWordProvider)
    {
        throw new NotImplementedException();
    }
}