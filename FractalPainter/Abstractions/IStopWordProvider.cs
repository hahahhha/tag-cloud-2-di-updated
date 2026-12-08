namespace FractalPainting.Abstractions;

/// <summary>
/// Определяет, является ли слово "скучным" или нет
/// </summary>
public interface IStopWordProvider
{
    public bool IsStopWord(string word);
}