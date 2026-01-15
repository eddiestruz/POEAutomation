using System.Drawing;

namespace PhotoEditor
{
    public class ObjectDrawer
    {
        public Bitmap DrawingLayer { get; set; }
        public Bitmap ImageObject { get; set; }
        public Point adjustedLocation { get; set; }

        private ScreenZoomTranslator screenZoomTranslator;

        public ObjectDrawer(ScreenZoomTranslator screenZoomTranslator)
        {
            this.screenZoomTranslator = screenZoomTranslator;
        }

        public void Draw(Point location)
        {
            ClearDrawingLayer();

            adjustedLocation = new Point(
                 (int)location.X - ImageObject.Width / 2,
                 (int)location.Y - ImageObject.Height / 2
             );

            Point scaledLocation = new Point(
                (int)((location.X - ImageObject.Width / 2) * screenZoomTranslator.ZoomMultiplier),
                (int)((location.Y - ImageObject.Height / 2) * screenZoomTranslator.ZoomMultiplier)
            );

            Size scaledSize = new Size(
                (int)(ImageObject.Width * screenZoomTranslator.ZoomMultiplier),
                (int)(ImageObject.Height * screenZoomTranslator.ZoomMultiplier)
            );

            Rectangle imageRect = new Rectangle(scaledLocation, scaledSize);

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                ImageObject.MakeTransparent();
                g.DrawImage(ImageObject, imageRect);  // Draw the scaled image
                Rectangle adjustedRect = CreateAdjustedRectangle(imageRect);

                // Invalidate the adjusted rectangle to update the area where image is drawn
                //screenZoomTranslator.Screen.Invalidate(adjustedRect);
                screenZoomTranslator.Screen.Invalidate();
            }
        }

        public void DrawColorRect(Point location, Color color, int rectSize)
        {
            ClearDrawingLayer();

            //adjustedLocation = new Point(
            //     (int)location.X - ImageObject.Width / 2,
            //     (int)location.Y - ImageObject.Height / 2
            // );

            //Point scaledLocation = new Point(
            //    (int)((location.X - rectSize / 2) * screenZoomTranslator.ZoomMultiplier),
            //    (int)((location.Y - rectSize / 2) * screenZoomTranslator.ZoomMultiplier)
            //);
            Point scaledLocation = new Point(
                (int)((location.X ) * screenZoomTranslator.ZoomMultiplier),
                (int)((location.Y ) * screenZoomTranslator.ZoomMultiplier)
            );

            Size scaledSize = new Size(
                (int)(rectSize * screenZoomTranslator.ZoomMultiplier),
                (int)(rectSize * screenZoomTranslator.ZoomMultiplier)
            );

            Rectangle imageRect = new Rectangle(scaledLocation, scaledSize);

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                using (Brush brush = new SolidBrush(color))
                {
                    g.FillRectangle(brush, imageRect);
                }

                // Invalidate the adjusted rectangle to update the area where image is drawn

                screenZoomTranslator.Screen.Invalidate();
            }
        }

        private Rectangle CreateAdjustedRectangle(Rectangle rect)
        {
            return new Rectangle(
                rect.X - screenZoomTranslator.Screen.AutoScrollPosition.X,  // Adjust X based on scroll
                rect.Y - screenZoomTranslator.Screen.AutoScrollPosition.Y,  // Adjust Y based on scroll
                rect.Width,
                rect.Height
            );
        }

        private void ClearDrawingLayer()
        {
            if (DrawingLayer == null)
            {
                DrawingLayer = new Bitmap(1680, 1020);
            }

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent);
            }
        }
    }
}
