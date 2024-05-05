using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    internal interface IAction
    {
        List<Color> SelectedColors { get; }
        List<Point> SelectedPoints { get; }
        Rectangle SourceRect { get; set; }


        void LoadImageObject(Graphics graphics);
        void SetOjectOnImage(Graphics graphics);
        void Clear(Graphics graphics);
        void CreateSelection(MouseEventArgs e);
        void CreateColorsSelection(MouseEventArgs e);
        void FinalizeSelection(Graphics graphics, MouseEventArgs e);
        void FinalizeColorSelection(Graphics graphics, MouseEventArgs e);
        
        void OnMove(Graphics graphics, MouseEventArgs e);
        void RestartPoints();
        void LoadImage(Graphics graphics);
        void LoadAndDrawImage(Graphics graphics, string path);
        void GetBackOrgPart(Graphics graphics);

        void RefreshScreen(Graphics graphics);
    }
}
