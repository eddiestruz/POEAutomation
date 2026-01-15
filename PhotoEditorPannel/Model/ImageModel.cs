using System.Drawing;

namespace PhotoEditor
{
    public class ImageModel
    {
        public Bitmap Image { get; set; }
        
        public Color[,] ImagePixels { get; set; }
        public Color[,] OriginalPixels { get; set; }

        public Point Possition = new Point(0,0);

        public Rectangle Rect;

        public Rectangle AcceptedRect;

        public bool Dragging;
    }
}
