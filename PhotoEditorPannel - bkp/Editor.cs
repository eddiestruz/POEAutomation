using ImageProcessing;
using PhotoEditor;
using PhotoEditor.Abstraction;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PhotoEditorPannel
{
    public partial class Editor : Form
    {
        IAction action;

        protected FileService fileService;

        protected ColorsPanelHandler colorsPanelHandler;
        protected ColorService colorService;
        protected ScreenHandler ScreenHandler;

        private bool drowingModKeyDown = false;

        private bool isAreaSelection = false;
        private bool isColorSelection = false;
        private bool isObjectImage = false;
        private bool isMaxZoomSet = false;

        private Point startPoint;

        public Editor()
        {
            this.DoubleBuffered = true;
            this.ClientSize = new Size(1920, 1080);
            this.Text = "Image Viewer";
            this.WindowState = FormWindowState.Maximized;

            ScreenHandler = new ScreenHandler(this.Controls);
            ScreenHandler.Controls.InitializePossitions();
            SetupEvents();
            colorService = new ColorService();
            action = new ClearSpecificColor(colorService, ScreenHandler.ScreenZoomTranslator.ScreenTargetWidth, ScreenHandler.ScreenZoomTranslator.ScreenTargetHeight);
            colorsPanelHandler = new ColorsPanelHandler(action);

            fileService = new FileService(ScreenHandler, colorService, action);
        }

        private void SetupEvents()
        {
            ScreenHandler.Controls.btnLoadImage.Click += BtnLoadImage_Click;
            ScreenHandler.Controls.BtnSetZoom.Click += BtnSetZoom_Click;
            ScreenHandler.Controls.btnLoadObjectImage.Click += BtnLoadObjectImage_Click;
            ScreenHandler.Controls.btnSaveImage.Click += BtnSaveImage_Click;
            ScreenHandler.Controls.btnClear.Click += ClearArea_Click;
            ScreenHandler.Controls.GetBackOrgPart.Click += GetBackOrgPart_Click;
            ScreenHandler.Controls.GetBackObjOrgPart.Click += GetBackObjOrgPart_Click;

            ScreenHandler.Controls.AcceptBtn.Click += Accept_Click;
            ScreenHandler.Controls.RejectBtn.Click += Reject_Click;
            ScreenHandler.Controls.btnUndo.Click += Undo_Click;
            ScreenHandler.Controls.btnContrastSmoother.Click += Smoother_Click;

            ScreenHandler.Controls.Screen.MouseDown += Editor_MouseDown;
            ScreenHandler.Controls.Screen.MouseMove += Editor_MouseMove;
            ScreenHandler.Controls.Screen.MouseUp += Editor_MouseUp;
            ScreenHandler.Controls.Screen.MouseWheel += ImagePanel_MouseWheel;
            ScreenHandler.Controls.Screen.Paint += ScreenHandler.RefreshScreen;
            ScreenHandler.Controls.Screen.Scroll += ScreenHandler.Screen_Scroll;
        }

        private void BtnSetZoom_Click(object sender, EventArgs e)
        {
            if (!isMaxZoomSet)
            {
                isMaxZoomSet = true;
                ScreenHandler.SetZoom(10);
                ScreenHandler.Controls.BtnSetZoom.Text = "Set Zoom x1";
            }
            else
            {
                isMaxZoomSet = false;
                ScreenHandler.SetZoom(1);
                ScreenHandler.Controls.BtnSetZoom.Text = "Set Zoom x10";
            }
        }

        private void Smoother_Click(object sender, EventArgs e)
        {
            colorService.MakeSmoother();
        }

        protected void ClearArea_Click(object sender, EventArgs e)
        {
            action.Clear();
            colorsPanelHandler.DisplayColorSquares(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);

            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void GetBackOrgPart_Click(object sender, EventArgs e)
        {
            action.GetBackOrgPart();
            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void GetBackObjOrgPart_Click(object sender, EventArgs e)
        {
            action.GetBackObjOrgPart();
            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void Accept_Click(object sender, EventArgs e)
        {
            if (action.IsDrawingModActive || isObjectImage)
            {
                colorService.imageObject.Rect.X = ScreenHandler.objectDrawer.adjustedLocation.X;
                colorService.imageObject.Rect.Y = ScreenHandler.objectDrawer.adjustedLocation.Y;

                colorService.imageObject.AcceptedRect.X = ScreenHandler.objectDrawer.adjustedLocation.X;
                colorService.imageObject.AcceptedRect.Y = ScreenHandler.objectDrawer.adjustedLocation.Y;

                action.Accept();
                fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
            }

            isObjectImage = false;
            action.IsDrawingModActive = false;
            ScreenHandler.Controls.AcceptBtn.Visible = false;
            ScreenHandler.Controls.RejectBtn.Visible = false;
        }

        protected void Reject_Click(object sender, EventArgs e)
        {
            isObjectImage = false;
            action.IsDrawingModActive = false;
            ScreenHandler.Controls.AcceptBtn.Visible = false;
            ScreenHandler.Controls.RejectBtn.Visible = false;

            fileService.ReloadBackupImage();
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            action.RestartPoints();
            action.IsDrawingModActive = false;

            fileService.ReloadBackupImage();
        }

        protected void Editor_MouseDown(object sender, MouseEventArgs e)
        {
            ScreenHandler.UpdateMousePossition(e.Location);

            if (e.Button == MouseButtons.Left)
            {
                if (action.IsDrawingModActive)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);
                    //point = ScreenHandler.ScreenZoomTranslator.GetSnappedPixelPoint(point);
                    drowingModKeyDown = true;
                    action.SetSelectedColor(point);
                }
                else if (isObjectImage)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);

                    drowingModKeyDown = true;
                    ScreenHandler.DrawObject(point);
                }
                else if (!isAreaSelection)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(e.Location);

                    isAreaSelection = true;
                    ScreenHandler.ClearAreaSelectionDrawing();
                    action.SetPointsSelection(point);
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                startPoint = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(e.Location);

                isColorSelection = true;
                ScreenHandler.ClearColorSelectionDrawing();

                action.CreateColorsSelection(startPoint);
            }

            ScreenHandler.Controls.DisplayLabel(e.X, e.Y);
        }

        protected void Editor_MouseMove(object sender, MouseEventArgs e)
        {
            var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);

            if (action.IsDrawingModActive)
            {
                point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);

                var zoomedPoint = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenZoomOnly(e.Location);

                ScreenHandler.DrawColorRect(zoomedPoint, action.DrawingColor, action.BrushSize);

                if (drowingModKeyDown)
                {
                    var onePixCorrectionPoint = new Point(e.Location.X, e.Location.Y);
                    action.SetSelectedColor(onePixCorrectionPoint);
                }
            }
            if (isAreaSelection)
            {
                ScreenHandler.DrawAreaSelectionRect(ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinates(e.Location));
            }

            if (isColorSelection)
            {
                ScreenHandler.DrawColorSelectionRect(ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinates(e.Location));
                var pont = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(e.Location);
                ScreenHandler.CalcColorSelectionRect(pont);
            }

            if (isObjectImage)
            {
                if (drowingModKeyDown)
                {
                    point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);
                    ScreenHandler.DrawObject(point);
                }
            }

            action.OnMove(this.CreateGraphics(), e, point);
            ScreenHandler.Controls.DisplayLabel(e.X, e.Y);
        }

        protected void Editor_MouseUp(object sender, MouseEventArgs e)
        {
            ScreenHandler.Controls.DisplayLabel(e.X, e.Y);

            if (e.Button == MouseButtons.Left)
            {
                if (action.IsDrawingModActive)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);
                    ScreenHandler.DrawLine(e.Location, action.DrawingColor, action.BrushSize);
                    action.SetSelectedColor(point);
                    drowingModKeyDown = false;
                }
                else if (isObjectImage)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(e.Location);
                    ScreenHandler.DrawObject(point);
                    drowingModKeyDown = false;
                }
                else if (isAreaSelection)
                {
                    var point = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(e.Location);

                    //if (!ScreenHandler.areaSelectionDrawer.ShapePoints.First().Equals(ScreenHandler.areaSelectionDrawer.ShapePoints.Last()))
                    //{
                    //    ScreenHandler.areaSelectionDrawer.ShapePoints.Add(ScreenHandler.areaSelectionDrawer.ShapePoints.First());
                    //}

                    //var areaPoints = new List<ColorPoint>();
                    //foreach (var shapePoints in ScreenHandler.areaSelectionDrawer.ShapePoints)
                    //{
                    //    var zoomedpoint =  new Point(shapePoints.X / ScreenHandler.ScreenZoomTranslator.ZoomMultiplier, shapePoints.Y / ScreenHandler.ScreenZoomTranslator.ZoomMultiplier);
                    //    //var zoomedpoint = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(shapePoints);
                    //    areaPoints.Add(new ColorPoint(zoomedpoint, Color.Green,1));
                    //}

                    var areaPoints = ScreenHandler.areaSelectionDrawer.AddMissingShapePoints(ScreenHandler.ScreenZoomTranslator.ZoomMultiplier);

                    action.FinalizeSelection(point, areaPoints);
                    isAreaSelection = false;
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                var endPoint = ScreenHandler.ScreenZoomTranslator.TranslateScreenToScreenCoordinatesZoom(e.Location);
                action.FinalizeColorSelection(startPoint, endPoint);
                colorsPanelHandler.DisplayColorSquares(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);
                isColorSelection = false;
            }
        }

        protected void ImagePanel_MouseWheel(object sender, MouseEventArgs e)
        {
            if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
            {
                ScreenHandler.MakeZoom(e.Delta);
            }
            else
            {
                int newVScrollValue = ScreenHandler.Controls.Screen.VerticalScroll.Value - e.Delta;
                newVScrollValue = Math.Max(0, Math.Min(newVScrollValue, ScreenHandler.Controls.Screen.VerticalScroll.Maximum));
                ScreenHandler.Controls.Screen.VerticalScroll.Value = newVScrollValue;
            }
        }

        protected void BtnLoadImage_Click(object sender, EventArgs e)
        {
            fileService.LoadImageDialog();
        }

        protected void BtnLoadObjectImage_Click(object sender, EventArgs e)
        {
            fileService.LoadImageObjectDialog();
            isObjectImage = true;
        }

        protected void BtnSaveImage_Click(object sender, EventArgs e)
        {
            fileService.SaveImageWithDrawings();
        }
    }
}
