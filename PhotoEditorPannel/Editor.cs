using ImageProcessing;
using PhotoEditor;
using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoEditorPannel
{
    public partial class Editor : Form
    {
        IAction action;

        protected FileService fileService;

        protected ColorsPanelHandler colorsPanelHandler;
        protected ContrastHandler contrastHandler;
        protected ObjectSizeHandler objectSizeHandler;
        protected CilinderRotateHandler cilinderRotateHandler;
        protected ColorService colorService;
        protected ScreenHandler ScreenHandler;

        private bool drowingModKeyDown = false;

        private bool isAreaSelection = false;
        private bool isColorSelection = false;
        private bool isObjectImage = false;
        private bool isMaxZoomSet = false;

        private Point startPoint;

        private Point? _lastPoint = null;
        private const int MinBrushMoveDistance = 2;
        private DateTime _lastDrawTime = DateTime.MinValue;
        private readonly TimeSpan _minRedrawInterval = TimeSpan.FromMilliseconds(16); // ~60 FPS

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
            contrastHandler = new ContrastHandler(ScreenHandler, colorService, action);
            cilinderRotateHandler = new CilinderRotateHandler(ScreenHandler, colorService, action);
            objectSizeHandler = new ObjectSizeHandler(ScreenHandler, colorService, action);
            fileService = new FileService(ScreenHandler, colorService, action);
        }

        private void SetupEvents()
        {
            ScreenHandler.Controls.btnLoadImage.Click += BtnLoadImage_Click;
            ScreenHandler.Controls.BtnSetZoom.Click += BtnSetZoom_Click;
            ScreenHandler.Controls.BtnRotate.Click += BtnRotate_Click;

            ScreenHandler.Controls.btnLoadObjectImage.Click += BtnLoadObjectImage_Click;
            ScreenHandler.Controls.btnSaveImage.Click += BtnSaveImage_Click;
            ScreenHandler.Controls.btnClear.Click += ClearArea_Click;
            ScreenHandler.Controls.btnBringToFront.Click += BringToFront_Click;

            ScreenHandler.Controls.GetBackOrgPart.Click += GetBackOrgPart_Click;
            ScreenHandler.Controls.GetBackObjOrgPart.Click += GetBackObjOrgPart_Click;

            ScreenHandler.Controls.AcceptBtn.Click += Accept_Click;
            ScreenHandler.Controls.RejectBtn.Click += Reject_Click;
            ScreenHandler.Controls.btnUndo.Click += Undo_Click;
            ScreenHandler.Controls.btnContrastSmoother.Click += Smoother_Click;
            ScreenHandler.Controls.btnContrastChanger.Click += Contrast_Click;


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

        private void BtnRotate_Click(object sender, EventArgs e)
        {
            cilinderRotateHandler.DisplayMenu(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);

            //colorService.imagePixels = colorService.RotatePerspectiveVertical(colorService.imagePixels, 85f);
            //colorService.image = colorService.CreateBitmapFromPixels(colorService.imagePixels);

            //fileService.RefreshScreen();
        }

        private void Smoother_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            colorService.MakeSmoother();
        }

        private void Contrast_Click(object sender, EventArgs e)
        {
            contrastHandler.DisplayMenu(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();
            colorsPanelHandler.HideMenu(this);
        }

        protected void ClearArea_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            action.Clear();
            colorsPanelHandler.DisplayColorSquares(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);

            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void BringToFront_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            action.BringToFront();


            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void GetBackOrgPart_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            action.GetBackOrgPart();
            fileService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        protected void GetBackObjOrgPart_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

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
                    _lastPoint = null;
                    action.SetSelectedColor(point);

                    ScreenHandler.DrawLine(e.Location, action.DrawingColor, action.BrushSize);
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

                if (drowingModKeyDown && ShouldUpdate(point))
                {
                    action.SetSelectedColor(point);
                    _lastPoint = point;
                    var now = DateTime.Now;
                    if ((now - _lastDrawTime) > _minRedrawInterval)
                    {
                        ScreenHandler.DrawLine(e.Location, action.DrawingColor, action.BrushSize);
                        _lastDrawTime = now;
                    }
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
                    _lastPoint = null;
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

                    var areaPoints = ScreenHandler.areaSelectionDrawer.AddMissingShapePoints(ScreenHandler.ScreenZoomTranslator.ZoomMultiplier);

                    action.FinalizeSelection(point, areaPoints);
                    isAreaSelection = false;
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                contrastHandler.HideMenu();
                cilinderRotateHandler.HideMenu();
                objectSizeHandler.HideMenu();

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
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            fileService.LoadImageDialog();
        }

        protected void BtnLoadObjectImage_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();

            fileService.LoadImageObjectDialog();
            objectSizeHandler.DisplayMenu(this, ScreenHandler.Controls.AcceptBtn, ScreenHandler.Controls.RejectBtn);
            isObjectImage = true;
        }

        protected void BtnSaveImage_Click(object sender, EventArgs e)
        {
            contrastHandler.HideMenu();
            cilinderRotateHandler.HideMenu();
            objectSizeHandler.HideMenu();

            fileService.SaveImageWithDrawings();
        }

        private bool ShouldUpdate(Point newPoint)
        {
            if (_lastPoint == null)
                return true;

            var dx = newPoint.X - _lastPoint.Value.X;
            var dy = newPoint.Y - _lastPoint.Value.Y;
            return dx * dx + dy * dy >= MinBrushMoveDistance * MinBrushMoveDistance;
        }



    }
}
