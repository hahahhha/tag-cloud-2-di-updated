namespace FractalPainting.Abstractions;

/// <summary>
/// Приводит слово к начальной форме
/// </summary>
public interface IWordNormalizer
{
    public string Normalize(string word);
}