using PhotoEditorPannel;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.Control;

namespace PhotoEditor
{
    public class ControlsHandler
    {
        public DoubleBufferedPanel Screen => ScreenZoomTranslator.Screen;
        public Label MousePoss;
        public Button btnLoadImage;
        public Button btnLoadObjectImage;
        public Button btnClear;
        public Button btnBringToFront;

        public Button btnSaveImage;
        public Button GetBackOrgPart;
        public Button GetBackObjOrgPart;
        public Button AcceptBtn;
        public Button RejectBtn;
        public Button btnUndo;
        public Button btnContrastSmoother;
        public Button btnContrastChanger;
        public Button btnRotateChanger;

        public Button BtnSetZoom;
        public Button BtnRotate;

        public ControlCollection Controls;

        public int ScrolledX => -Screen.AutoScrollPosition.X;
        public int ScrolledY => -Screen.AutoScrollPosition.Y;

        private ScreenZoomTranslator ScreenZoomTranslator;

        public ControlsHandler(ControlCollection controls, ScreenZoomTranslator screenZoomTranslator)
        {
            this.Controls = controls;
            this.ScreenZoomTranslator = screenZoomTranslator;
        }

        public void DisplayLabel(int X, int Y)
        {
            string txt = string.Empty;

            MousePoss.Text = $"X: {X} Y: {Y} (sx:{ScrolledX},sy:{ScrolledY})   Zoom x{ScreenZoomTranslator.ZoomMultiplier},\n{txt}";
        }

        public void InitializePossitions()
        {
            ScreenZoomTranslator.Screen = AddControl(ScreenZoomTranslator.Screen, 0, 0, new Size(ScreenZoomTranslator.ScreenTargetWidth, ScreenZoomTranslator.ScreenTargetHeight), string.Empty);
            AcceptBtn = new Button();
            RejectBtn = new Button();

            int xPoss = 30;
            int yPoss = 942;
            int yPoss2ndRow = 982;

            btnLoadImage = AddControl(btnLoadImage, xPoss, yPoss, new Size(100, 30), "Load Image");
            BtnRotate = AddControl(BtnRotate, xPoss, yPoss2ndRow, new Size(100, 30), "Rotate Image");
            
            xPoss += 110;
            btnLoadObjectImage = AddControl(btnLoadObjectImage, xPoss, yPoss, new Size(100, 30), "Load Object");

            xPoss += 110;
            btnSaveImage = AddControl(btnSaveImage, xPoss, yPoss, new Size(100, 30), "Save Image");

            xPoss += 110;
            BtnSetZoom = AddControl(BtnSetZoom, xPoss, yPoss, new Size(100, 30), "Set Max Zoom");

            xPoss += 110;
            MousePoss = AddControl(MousePoss, xPoss, yPoss+10, new Size(220, 30), string.Empty);

            xPoss = 740;
            btnBringToFront = AddControl(btnBringToFront, xPoss, yPoss, new Size(150, 30), "Bring To Front");

            xPoss += 160;
            btnClear = AddControl(btnClear, xPoss, yPoss, new Size(150, 30), "Clear Selected");
            xPoss += 160;
            GetBackOrgPart = AddControl(GetBackOrgPart, xPoss, yPoss, new Size(150, 30), "Get Back Original");
            xPoss += 160;
            GetBackObjOrgPart = AddControl(GetBackObjOrgPart, xPoss, yPoss, new Size(150, 30), "Get Back Org Obj");
            xPoss += 160;
            btnUndo = AddControl(btnUndo, xPoss, yPoss, new Size(150, 30), "Undo");
            xPoss += 160;
            btnContrastSmoother = AddControl(btnContrastSmoother, xPoss, yPoss, new Size(150, 30), "Smooth");
            xPoss += 160;
            btnContrastChanger = AddControl(btnContrastChanger, xPoss, yPoss, new Size(150, 30), "Contrast");
            btnRotateChanger = AddControl(btnRotateChanger, xPoss, yPoss, new Size(150, 30), "Rotate");
            
            //Panel
            xPoss = 1700;
            AcceptBtn = AddControl(AcceptBtn, xPoss, 30, new Size(50, 30), "V");
            xPoss = 1780;
            RejectBtn = AddControl(RejectBtn, xPoss, 30, new Size(50, 30), "X");
            AcceptBtn.Visible = false;
            RejectBtn.Visible = false;
        }

        private T AddControl<T>(T control, int xPoss, int yPoss, Size size, string text) where T : Control, new()
        {
            control = new T
            {
                Location = new Point(xPoss, yPoss),
                Size = size,
                Text = text
            };

            if (control is DoubleBufferedPanel panel)
            {
                panel.AutoScroll = true;
                panel.BorderStyle = BorderStyle.FixedSingle;
            }

            this.Controls.Add(control);

            return control;
        }
    }
}
