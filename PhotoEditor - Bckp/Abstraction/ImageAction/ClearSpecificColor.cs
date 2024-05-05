using ImageProcessing;
using PhotoEditor.Abstraction.RectDrawing;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    internal class ClearSpecificColor : ImageActionBase, IAction
    {
        PointsSelection pointsSelection;
        ColorsSelection colorsSelection;

        double pixelDiff = 10;

        public override List<Color> SelectedColors => colorsSelection.SelectedColors;

        public override List<Point> SelectedPoints => pointsSelection.SelectedPoint;


        public ClearSpecificColor(ColorService colorService, int formWidth, int formHeight) : base(colorService)
        {
            pointsSelection = new PointsSelection(colorService, formWidth, formHeight);
            colorsSelection = new ColorsSelection(colorService);
        }

        public override void CreateSelection(MouseEventArgs e)
        {
            if (colorService.imageObject.Rect.Contains(new Point(e.X, e.Y)))
            {
                colorService.FocusOnImageObject = true;
            }
            else
            {
                pointsSelection.IsDown = true;
                pointsSelection.xDown = e.X;
                pointsSelection.yDown = e.Y;
            }
        }

        public override void CreateColorsSelection(MouseEventArgs e)
        {
            colorsSelection.IsDown = true;
            colorsSelection.xDown = e.X;
            colorsSelection.yDown = e.Y;
            colorsSelection.SelectedColors = new List<Color>();

            //Color color = colorService.imagePixels[e.Y, e.X];
            //SelectedColors.Add(color);
        }

        public override void FinalizeSelection(Graphics graphics, MouseEventArgs e)
        {
            if (colorService.FocusOnImageObject)
            {
                colorService.FocusOnImageObject = false;
                colorService.imageObject.Rect.Location = new Point(e.X, e.Y);
                RefreshScreen(graphics);
            }
            else
            {
                pointsSelection.IsDown = false;
                pointsSelection.CalcRectPoints();
            }
        }

        public override void FinalizeColorSelection(Graphics graphics, MouseEventArgs e)
        {
            colorsSelection.IsDown = false;
            colorsSelection.CalcRectPoints();
            colorsSelection.InitSelectedColors(pixelDiff);
        }

        public override void OnMove(Graphics graphics, MouseEventArgs e)
        {
            if (pointsSelection.IsDown)
            {
                if (colorService.FocusOnImageObject)
                {
                    colorService.imageObject.Possition = e.Location;
                }
                else
                {
                    pointsSelection.xUp = e.X;
                    pointsSelection.yUp = e.Y;
                }
            }

            if (colorsSelection.IsDown)
            {
                colorsSelection.xUp = e.X;
                colorsSelection.yUp = e.Y;
            }

            if (pointsSelection.IsDown || colorsSelection.IsDown)
                RefreshScreen(graphics);
        }


        public override void RestartPoints()
        {
            pointsSelection.SelectedPoint = new List<Point>();
            colorsSelection.SelectedPoint = new List<Point>();
            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void Clear(Graphics graphics)
        {
            if (pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint);
            colorsSelection.InitSelectedColors(pixelDiff);
            colorService.ClearPixels(colorsSelection.SelectedColors, pixelDiff, selectedRows);

            colorService.DisposeImage();
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);

            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg");

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void GetBackOrgPart(Graphics graphics)
        {
            if (pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint);

            pointsSelection.GetBackOrgPart(selectedRows);

            colorService.DisposeImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg");

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void SetOjectOnImage(Graphics graphics)
        {
            if (pointsSelection.SelectedPoint.Count <= 1)
            {
                pointsSelection.MakeSelectedPointFullImage();
            }

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint);
            colorService.SetOjectOnImage(colorService.imageObject.Rect.X, colorService.imageObject.Rect.Y);

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        public override void RefreshScreen(Graphics graphics)
        {
            if (colorService.image != null)
            {
                DrawImage(graphics, colorService.image, SourceRect);
                pointsSelection.DrawRect(graphics);
                colorsSelection.DrawRect(graphics);

                if (colorService.imageObject.Image != null)
                {
                    DrawImage2(graphics, colorService.imageObject.Image, colorService.imageObject.Rect);
                }
            }
        }
    }
}
