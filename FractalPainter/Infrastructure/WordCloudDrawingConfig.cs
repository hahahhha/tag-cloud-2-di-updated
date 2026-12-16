using System.Drawing;

namespace FractalPainting.Infrastructure;

public record WordCloudDrawingConfig(
    int MinWordSizePt,
    int MaxWordSizePt,
    Size ImageSize,
    int Padding,
    int Spacing,
    Color RectangleColor,
    Color BackgroundColor,
    string FontFamily);