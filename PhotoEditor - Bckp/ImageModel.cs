using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor
{
    internal class ImageModel
    {
        public Bitmap Image { get; set; }
        public Color[,] ImagePixels { get; set; }

        public Point Possition = new Point(0,0);

        public Rectangle Rect;

        public bool Dragging;
    }
}
