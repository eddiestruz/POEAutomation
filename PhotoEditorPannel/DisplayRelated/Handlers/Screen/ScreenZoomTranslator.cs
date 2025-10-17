using PhotoEditorPannel;
using System;
using System.Drawing;

namespace PhotoEditor
{
    public class ScreenZoomTranslator
    {
        public readonly int ScreenTargetWidth = 1632;
        public readonly int ScreenTargetHeight = 940;

        public Point lastMousePosition;
        public DoubleBufferedPanel Screen;

        private int zoomMultiplier = 1;

        public int ZoomMultiplier
        {
            get => zoomMultiplier;
            set
            {
                zoomMultiplier = value;
                UpdateScrollBars();
                Screen.Invalidate();
            }
        }

        public int ScaledWidth => imageWidth * ZoomMultiplier;
        public int ScaledHeight => imageHeight * ZoomMultiplier;

        private int imageWidth;
        private int imageHeight;

        public ScreenZoomTranslator()
        {

        }

        public void SetImageSize(int width, int height)
        {
            imageWidth = width;
            imageHeight = height;
        }

        public Point TranslateScreenToImageCoordinates(Point screenCoordinates)
        {
            var point = new Point(
                (int)(screenCoordinates.X - (Screen.AutoScrollPosition.X)),
                (int)(screenCoordinates.Y - (Screen.AutoScrollPosition.Y))
            );

            return point;
        }

        public Point TranslateScreenToImageCoordinatesZoom(Point screenCoordinates)
        {
            var point = new Point(
                    (int)((screenCoordinates.X - Screen.AutoScrollPosition.X) / zoomMultiplier),
                    (int)((screenCoordinates.Y - Screen.AutoScrollPosition.Y) / zoomMultiplier)
                );

            return point;
        }

        public Point GetSnappedPixelPoint(Point mousePoint)
        {
            if (zoomMultiplier <= 0) zoomMultiplier = 1;

            int pixelSize = zoomMultiplier;

            int snappedX = (mousePoint.X / pixelSize) * pixelSize;
            int snappedY = (mousePoint.Y / pixelSize) * pixelSize;

            return new Point(snappedX, snappedY);
        }

        public Point TranslateScreenToScreenCoordinatesZoom(Point screenCoordinates)
        {
            var point = new Point(
                (int)((screenCoordinates.X - Screen.AutoScrollPosition.X) / zoomMultiplier)
                ,
                (int)((screenCoordinates.Y - Screen.AutoScrollPosition.Y) / zoomMultiplier)
            );

            return point;
        }

        public Point TranslateScreenToImageCoordinatesZoomMinus(Point screenCoordinates)
        {
            var point = new Point(
                (int)(screenCoordinates.X + Screen.AutoScrollPosition.X) / zoomMultiplier,
                (int)(screenCoordinates.Y + Screen.AutoScrollPosition.Y) / zoomMultiplier
            );

            return point;
        }

        public void UpdateScrollBars()
        {
            Screen.AutoScrollMinSize = new Size(ScaledWidth, ScaledHeight);
            Screen.Invalidate();
        }

        internal Point TranslateScreenToScreenZoomOnly(Point screenCoordinates)
        {
            var point = new Point(
                (int)(screenCoordinates.X - Screen.AutoScrollPosition.X) / zoomMultiplier,
                (int)(screenCoordinates.Y - Screen.AutoScrollPosition.Y) / zoomMultiplier
            );

            return point;
        }
    }
}
