using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using PhotoEditor.Abstraction;

namespace PhotoEditor
{
    public abstract partial class EditorBase : Form
    {
        protected Button AcceptBtn => this.Accept;
        protected Button RejectBtn => this.Reject;
        protected int zoomFactor => this.trackBar1.Value;


        protected IAction action;
        protected ColorService colorService;
        protected ScrollBarHandler scrollBarHandler;
        protected ColorsPanelHandler colorsPanelHandler;
        protected AcceptRejectHandler AcceptRejectHandler;

        int prevX = 0;
        int prevY = 0;

        public EditorBase()
        {
            InitializeComponent();
            SetObjectsSizesAndLocations();

            colorService = new ColorService();
            action = new ClearSpecificColor(colorService, this.Width, this.Height);
            action.DrawingColor = Color.Black;

            scrollBarHandler = new ScrollBarHandler(this, action, colorService, trackBar1, this.CreateGraphics());
            colorsPanelHandler = new ColorsPanelHandler(action);
            AcceptRejectHandler = new AcceptRejectHandler(action, colorService, this.Accept, this.Reject, scrollBarHandler);
        }

        protected abstract void Editor_MouseDown(object sender, MouseEventArgs e);
        protected abstract void Editor_MouseMove(object sender, MouseEventArgs e);
        protected abstract void Editor_MouseUp(object sender, MouseEventArgs e);
        protected abstract void ClearObject_Click(object sender, EventArgs e);
        protected abstract void GetBackOrgPart_Click(object sender, EventArgs e);
        protected abstract void KeyDowns(object sender, KeyEventArgs e);
        
        private void SetObjectsSizesAndLocations()
        {
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(KeyDowns);

            int startX = Screen.PrimaryScreen.Bounds.Width - 300;
            this.Accept.Location = new Point(startX, 5);
            this.Reject.Location = new Point(startX + 60, 5);
            this.trackBar1.Location = new Point(startX + 150, 5);

            this.AutoScroll = true;
            // Set the virtual size of the form (larger than the screen)
            this.AutoScrollMinSize = new Size(2000, 1500);
            // Optional: Set the start position of the form
            this.StartPosition = FormStartPosition.CenterScreen;
            // Set a basic size for the form window (not the scrollable area)
            this.ClientSize = new Size(800, 600);

            this.WindowState = FormWindowState.Maximized; // Maximize the form
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; // Remove the border
            this.Bounds = Screen.PrimaryScreen.Bounds; // Make the form cover the entire screen

            int buttonX = (Screen.PrimaryScreen.Bounds.Width - this.button1.Width) / 2; // Center horizontally
            int buttonY = Screen.PrimaryScreen.Bounds.Height - this.button1.Height - 30; // 10 pixels above the screen bottom

            this.MousePoss.Location = new Point(50, buttonY + 5);
            this.button1.Location = new Point(250, buttonY);
            this.UploadObject.Location = new Point(350, buttonY);

            int startingPoss = buttonX - 100;
            this.ClearSelection.Location = new Point(startingPoss, buttonY);
            startingPoss += 100;
            this.ClearObject.Location = new Point(startingPoss, buttonY);
            startingPoss += 100;
            this.GetBackOrgPart.Location = new Point(startingPoss, buttonY);
            startingPoss += 350;
            this.Undo.Location = new Point(startingPoss, buttonY);
        }

        public void MoveObjects(int xAdd, int yAdd)
        {
            int newX = -xAdd + prevX;
            int newY = -yAdd + prevY;

            this.Accept.Location = new Point(this.Accept.Location.X + newX, this.Accept.Location.Y + newY);
            this.Reject.Location = new Point(this.Reject.Location.X + newX, this.Reject.Location.Y + newY);
            this.trackBar1.Location = new Point(this.trackBar1.Location.X + newX, this.trackBar1.Location.Y + newY);

            this.MousePoss.Location = new Point(this.MousePoss.Location.X + newX, this.MousePoss.Location.Y + newY);
            this.button1.Location = new Point(this.button1.Location.X + newX, this.button1.Location.Y + newY);
            this.UploadObject.Location = new Point(this.UploadObject.Location.X + newX, this.UploadObject.Location.Y + newY);

            this.ClearSelection.Location = new Point(this.ClearSelection.Location.X + newX, this.ClearSelection.Location.Y + newY);
            this.ClearObject.Location = new Point(this.ClearObject.Location.X + newX, this.ClearObject.Location.Y + newY);
            this.GetBackOrgPart.Location = new Point(this.GetBackOrgPart.Location.X + newX, this.GetBackOrgPart.Location.Y + newY);
            this.Undo.Location = new Point(this.Undo.Location.X + newX, this.Undo.Location.Y + newY);

            prevX = xAdd;
            prevY = yAdd;
        }


       

        private void Upload_Click(object sender, EventArgs e)
        {
            action.LoadImage(this.CreateGraphics());
        }

        private void UploadObject_Click(object sender, EventArgs e)
        {
            action.LoadImageObject(this.CreateGraphics());

            int size = trackBar1.Value == 0 ? 1 : trackBar1.Value;
            colorService.imageObject.Image = (Bitmap)scrollBarHandler.ZoomPicture(colorService.imageObject.Image, new Size(size, size));

            this.Accept.Visible = true;
            this.Reject.Visible = true;
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            action.RestartPoints();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            scrollBarHandler.ZoomPicture(CreateGraphics());
            this.AutoScrollMinSize = new Size(2000 * action.ZoomMultiplier, 1500 * action.ZoomMultiplier);
            this.Width = scrollBarHandler.NewWidth + 10;
            this.Height = scrollBarHandler.NewHeight + 10;
        }

        private void Editor_Scroll(object sender, ScrollEventArgs e)
        {
            scrollBarHandler.Editor_Scroll(CreateGraphics(), this.AutoScrollPosition, this.Width, this.Height);
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            AcceptRejectHandler.Accept(CreateGraphics());
        }

        private void Reject_Click(object sender, EventArgs e)
        {
            AcceptRejectHandler.Undo(CreateGraphics());
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            AcceptRejectHandler.Undo(CreateGraphics());
        }

        protected void DisplayLabel(int X, int Y)
        {
            string txt = string.Empty;

            if (action.SelectedPoints != null)
            {
                txt = $"sPoints={action.SelectedPoints.Count}";
            }

            MousePoss.Text = $"X: {X} Y: {Y} (sx:{scrollBarHandler.scrolX},sy:{scrollBarHandler.scrolY})   Zoom x{trackBar1.Value},\n{txt}";
        }
    }
}
