using ImageProcessing;
using PhotoEditor.Abstraction.RectDrawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        public override void SetPointsSelection(Point point)
        {
            pointsSelection.IsDown = true;
            pointsSelection.xDown = point.X;
            pointsSelection.yDown = point.Y;
        }

        public override void SetSelectedColor(Point point)
        {
            drowingSelection.IsDown = true;
            var colorPoint = new ColorPoint(point, DrawingColor, BrushSize);
            drowingSelection.SelectedPoint.Add(colorPoint);
            drowingSelection.SelectedColor = DrawingColor;
        }

        public override void CreateColorsSelection(Point point)
        {
            colorsSelection.IsDown = true;
            colorsSelection.xDown = point.X;
            colorsSelection.yDown = point.Y;
            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void FinalizeSelection(Point point, List<ColorPoint> points = null)
        {
            if (colorService.FocusOnImageObject)
            {
                colorService.FocusOnImageObject = false;
                colorService.imageObject.Rect.Location = point;
                UpdatePixels();
            }
            else if (IsDrawingModActive)
            {
                //drowingSelection.DrawPoints(graphics);
                //drowingSelection.IsDown = false;
            }
            else
            {
                pointsSelection.IsDown = false;
                pointsSelection.SetPoints(points);
            }
        }

        public override void FinalizeColorSelection(Point startPoint, Point endPoint)
        {
            colorsSelection.IsDown = false;
            colorsSelection.CalcRectPointsForColor(startPoint, endPoint);
            colorsSelection.InitSelectedColorsFinalize(PixelDiff);
        }

        public override void OnMove(Graphics graphics, MouseEventArgs e, Point point)
        {
            if (pointsSelection.IsDown)
            {
                if (colorService.FocusOnImageObject)
                {
                    colorService.imageObject.Possition = point;
                }
                else
                {
                    pointsSelection.xUp = point.X;
                    pointsSelection.yUp = point.Y;
                }
            }

            if (colorsSelection.IsDown)
            {
                colorsSelection.xUp = point.X;
                colorsSelection.yUp = point.Y;
            }

            if (drowingSelection.IsDown)
            {
                //AddPointAndDrawLine(graphics, e);
                //drowingSelection.DrawPoints(graphics);
            }

            if (pointsSelection.IsDown || colorsSelection.IsDown || drowingSelection.IsDown)
                UpdatePixels();
        }

        public override void RestartPoints()
        {
            pointsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void Clear()
        {
            pointsSelection.MakeSelectedPointFullImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRowsOnClear(pointsSelection.SelectedPoint);
            colorsSelection.InitSelectedColors(PixelDiff);
            colorService.ClearPixels(colorsSelection.SelectedColors, PixelDiff, selectedRows);

            //File.Delete($@"{colorService.persistingPath}\ImgAfter.jpg");
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);

            colorService.DisposeImage();
            //LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", scrollingPoint);

            colorsSelection.SelectedColors = new List<Color>();
            IsDrawingModActive = false;
        }

        public override void GetBackOrgPart()
        {
            pointsSelection.MakeSelectedPointFullImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRowsOnClear(pointsSelection.SelectedPoint);

            pointsSelection.GetBackOrgPart(selectedRows);

            colorService.DisposeImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            //LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", point);

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void GetBackObjOrgPart()
        {
            //pointsSelection.MakeSelectedPointFullImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            var selectedRows = pointsSelection.InitSelectedRowsOnClear(pointsSelection.SelectedPoint);

            pointsSelection.GetBackObjOrgPart(selectedRows);

            colorService.DisposeImage();

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            //LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", point);

            colorsSelection.SelectedColors = new List<Color>();
        }

        public override void Accept()
        {
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);

            SaveDrawing();

            pointsSelection.MakeSelectedPointFullImage();

            pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint);
            colorService.SetOjectOnImage(colorService.imageObject.Rect.X, colorService.imageObject.Rect.Y, 20);
            //colorService.SetOjectOnImageMagic(colorService.imageObject.Rect.X, colorService.imageObject.Rect.Y, 10);

            File.Delete($@"{colorService.persistingPath}\ImgAfter.jpg");
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            LoadAndDrawImage($@"{colorService.persistingPath}\ImgAfter.jpg");

            pointsSelection.SelectedPoint = new List<ColorPoint>();
            colorsSelection.SelectedColors = new List<Color>();
        }

        public void SaveDrawing()
        {
            if (IsDrawingModActive)
            {
                colorService.DrawPointsOnImage(drowingSelection.SelectedPoint);
                IsDrawingModActive = false;
            }
        }

        public override void SetOjectOnImage()
        {

        }

        public override void UpdatePixels()
        {
            if (colorService.image != null)
            {
                pointsSelection.UpdateRect();
                colorsSelection.UpdateRect();
                //drowingSelection.DrawPoints();

                if (colorService.imageObject.Image != null)
                {
                    //DrawImageWithTransparency(colorService.imageObject.Image, colorService.imageObject.Rect);
                }
            }
        }

        public override void BringToFront()
        {
            pointsSelection.MakeSelectedPointFullImage();


            var selectedRows = pointsSelection.InitSelectedRowsOnClear(pointsSelection.SelectedPoint);

            pointsSelection.GetBackOrgPart(selectedRows);

            colorService.DisposeImage();

            colorsSelection.SelectedColors = new List<Color>();
        }
    }
}
