using PhotoEditor.Abstraction.RectDrawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    public interface IAction
    {
        void Accept();
        
        int BrushSize { get; set; }
        double PixelDiff { get; set; }

        List<Color> SelectedColors { get; }
        List<ColorPoint> SelectedPoints { get; }
        Rectangle SourceRect { get; set; }
        bool IsDrawingModActive { get; set; }
        Color DrawingColor { get; set; }
        Image Image { get; }
        int ZoomMultiplier { get; set; }
        void SetSelectedColor(Point point);
        void SetOjectOnImage();
        void Clear();
        void SetPointsSelection(Point point);
        void CreateColorsSelection(Point point);
        void FinalizeSelection(Point point, List<ColorPoint> points = null);
        void FinalizeColorSelection(Point startPoint, Point endPoint);
        
        void OnMove(Graphics graphics, MouseEventArgs e, Point point);

        void RestartPoints();

        void LoadAndDrawImage(string path);
        void GetBackOrgPart();
        void GetBackObjOrgPart();

        void UpdatePixels();
        void BringToFront();
    }
}
