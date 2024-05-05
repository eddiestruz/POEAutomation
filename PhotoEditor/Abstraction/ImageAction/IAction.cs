using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    public interface IAction
    {
        void Accept(Graphics graphics, Point scrollingPoint);
        
        int BrushSize { get; set; }
        double PixelDiff { get; set; }
        List<Color> SelectedColors { get; }
        List<ColorPoint> SelectedPoints { get; }
        Rectangle SourceRect { get; set; }
        bool IsDrawing { get; set; }
        Color DrawingColor { get; set; }
        Image Image { get; }
        int ZoomMultiplier { get; set; }
        void LoadImageObject(Graphics graphics);
        void SetOjectOnImage(Graphics graphics);
        void Clear(Graphics graphics, Point scrollingPoint);
        void CreateSelection(MouseEventArgs e, Point scrollAddon);
        void CreateColorsSelection(MouseEventArgs e, Point scrollAddon);
        void FinalizeSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        void FinalizeColorSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        
        void OnMove(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        void OnKeyDown(Graphics graphics, KeyEventArgs e, Point scrollAddon);

        void RestartPoints();
        void LoadImage(Graphics graphics);
        void LoadAndDrawImage(Graphics graphics, string path, Point scrollPoint);
        void GetBackOrgPart(Graphics graphics, Point scrollAddon);

        void RefreshScreen(Graphics graphics, Point scrollingPoint);
    }
}
