using ImageProcessing;
using PhotoEditor.Abstraction.RectDrawing;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    internal class ClearSpecificColor : ImageActionBase, IAction
    {
        PointsSelection pointsSelection;
        ColorsSelection colorsSelection;
        PointsSelection drowingSelection;

        public override List<Color> SelectedColors => colorsSelection.SelectedColors;

        public override List<ColorPoint> SelectedPoints => pointsSelection.SelectedPoint;


        public ClearSpecificColor(ColorService colorService, int formWidth, int formHeight) : base(colorService)
        {
            pointsSelection = new PointsSelection(colorService, formWidth, formHeight);
            colorsSelection = new ColorsSelection(colorService);
            drowingSelection = new PointsSelection(colorService, formWidth, formHeight);
        }

        public override void CreateSelection(MouseEventArgs e, Point scrollAddon)
        {
            if (colorService.imageObject.Rect.Contains(new Point(e.X + scrollAddon.X, e.Y + scrollAddon.Y)))
            {
                colorService.FocusOnImageObject = true;
            }
            else if (IsDrawing)
            {
                Point point = new Point(e.X, e.Y);
                var colorPoint = new ColorPoint(point, DrawingColor, BrushSize);
                drowingSelection.SelectedPoint.Add(colorPoint);
                drowingSelection.IsDown = true;
                drowingSelection.SelectedColor = DrawingColor;
            }
            else
            {
                pointsSelection.IsDown = true;
                pointsSelection.xDown = e.X;// - scrollAddon.X;
                pointsSelection.yDown = e.Y;// - scrollAddon.Y;
            }
        }

        public override void CreateColorsSelection(MouseEventArgs e, Point scrollAddon)
        {
            colorsSelection.IsDown = true;
            colorsSelection.xDown = e.X;// - scrollAddon.X;
            colorsSelection.yDown = e.Y;// - scrollAddon.Y;
            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void FinalizeSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon)
        {
            if (colorService.FocusOnImageObject)
            {
                colorService.FocusOnImageObject = false;
                colorService.imageObject.Rect.Location = new Point(e.X + scrollAddon.X, e.Y + scrollAddon.Y);
                RefreshScreen(graphics, scrollAddon);
            }
            else if (IsDrawing)
            {
                drowingSelection.DrawPoints(graphics);
                drowingSelection.IsDown = false;
            }
            else
            {
                pointsSelection.IsDown = false;
                pointsSelection.CalcRectPoints(ZoomMultiplier, scrollAddon);
            }
        }

        public override void FinalizeColorSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon)
        {
            colorsSelection.IsDown = false;
            colorsSelection.CalcRectPointsForColor(ZoomMultiplier,scrollAddon);
            colorsSelection.InitSelectedColors(PixelDiff, ZoomMultiplier, scrollAddon);
        }

        public override void OnMove(Graphics graphics, MouseEventArgs e, Point scrollAddon)
        {
            if (pointsSelection.IsDown)
            {
                if (colorService.FocusOnImageObject)
                {
                    colorService.imageObject.Possition = new Point(e.Location.X + scrollAddon.X, e.Location.Y + scrollAddon.Y);
                }
                else
                {
                    pointsSelection.xUp = e.X;// - scrollAddon.X;
                    pointsSelection.yUp = e.Y;// - scrollAddon.Y;
                }
            }

            if (colorsSelection.IsDown)
            {
                colorsSelection.xUp = e.X;// - scrollAddon.X;
                colorsSelection.yUp = e.Y;// - scrollAddon.Y;
            }

            if (drowingSelection.IsDown)
            {
                //AddPointAndDrawLine(graphics, e);
                //drowingSelection.DrawPoints(graphics);
            }

            if (pointsSelection.IsDown || colorsSelection.IsDown || drowingSelection.IsDown)
                RefreshScreen(graphics, scrollAddon);
        }

        public override void OnKeyDown(Graphics graphics, KeyEventArgs e, Point scrollAddon)
        {
            if (colorService.imageObject != null)
            {
                int step = 10;

                Point currentLocation = colorService.imageObject.Rect.Location;

                switch (e.KeyCode)
                {
                    case Keys.Up:
                        currentLocation.Y -= step;
                        break;
                    case Keys.Down:
                        currentLocation.Y += step;
                        break;
                    case Keys.Left:
                        currentLocation.X -= step;
                        break;
                    case Keys.Right:
                        currentLocation.X += step;
                        break;
                }

                colorService.imageObject.Rect = new Rectangle(currentLocation, colorService.imageObject.Rect.Size);
                RefreshScreen(graphics, scrollAddon);
            }
        }

        public override void RestartPoints()
        {
            pointsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void Clear(Graphics graphics, Point scrollingPoint)
        {
            if (pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint, ZoomMultiplier, scrollingPoint);
            colorsSelection.InitSelectedColors(PixelDiff, ZoomMultiplier, scrollingPoint);
            colorService.ClearPixels(colorsSelection.SelectedColors, PixelDiff, selectedRows);

            //File.Delete($@"{colorService.persistingPath}\ImgAfter.jpg");
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);

            colorService.DisposeImage();
            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", scrollingPoint);

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void GetBackOrgPart(Graphics graphics, Point scrollAddon)
        {
            if (pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint, ZoomMultiplier, scrollAddon);

            pointsSelection.GetBackOrgPart(selectedRows);

            colorService.DisposeImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", scrollAddon);

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void Accept(Graphics graphics, Point scrollingPoint)
        {
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            if (IsDrawing)
            {
                SaveDrawing(scrollingPoint);
            }
            else if (colorService.FocusOnImageObject)
            {
                SetOjectOnImage(graphics);
            }

            if (pointsSelection.SelectedPoint == null || pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint, ZoomMultiplier, scrollingPoint);
            colorService.SetOjectOnImage(colorService.imageObject.Rect.X / (ZoomMultiplier), colorService.imageObject.Rect.Y / (ZoomMultiplier), 1);

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", scrollingPoint);

            pointsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedColors = new List<Color>();
        }

        public void SaveDrawing(Point scrollingPoint)
        {
            colorService.DrawPointsOnImage(drowingSelection.SelectedPoint, ZoomMultiplier, scrollingPoint);
            IsDrawing = false;
        }

        public override void SetOjectOnImage(Graphics graphics)
        {

        }

        public override void RefreshScreen(Graphics graphics, Point scrollingPoint)
        {
            if (colorService.image != null)
            {
                DrawImage(graphics, colorService.image, SourceRect, scrollingPoint);

                pointsSelection.DrawRect(graphics);
                colorsSelection.DrawRect(graphics);
                drowingSelection.DrawPoints(graphics);

                if (colorService.imageObject.Image != null)
                {
                    DrawImageWithTransparency(graphics, colorService.imageObject.Image, colorService.imageObject.Rect);
                }
            }
        }
    }
}
