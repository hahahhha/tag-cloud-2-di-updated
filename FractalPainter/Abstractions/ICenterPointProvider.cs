using System.Drawing;

namespace FractalPainting;

public interface ICenterPointProvider
{
    public Point GetNextCenterPosition();
}