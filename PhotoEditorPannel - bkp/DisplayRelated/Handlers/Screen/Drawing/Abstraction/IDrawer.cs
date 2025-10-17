using PhotoEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoEditorPannel.Abstraction
{
    public interface IDrawer
    {
        void Draw(Point location);
        void ClearDrawing();
        void CalcRect(Point location);
        List<ColorPoint> AddMissingShapePoints(int zoomMultiplier);

        Rectangle ScreenDisplayedRect { get; set; }
        Rectangle ImagePixelRect { get; set; }

        Bitmap DrawingLayer { get; set; }
        Pen DrawingPen { get; set; }

        List<Point> ShapePoints { get; set; }

        bool IsActive { get; set; }
    }
}

