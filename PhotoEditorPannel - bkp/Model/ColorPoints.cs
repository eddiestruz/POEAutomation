
using System.Drawing;

namespace PhotoEditor
{
    public class ColorPoint
    {
        public Point Point { get; set; }

        public Color Color { get; set; }

        public int BrushingSize { get; set; }

        public ColorPoint(Point point, Color color, int brushingSize)
        {
            Point = point;
            Color = color;
            BrushingSize = brushingSize;
        }

    }
}
