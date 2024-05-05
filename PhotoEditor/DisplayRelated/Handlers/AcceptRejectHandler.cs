using ImageProcessing;
using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class AcceptRejectHandler
    {
        IAction action;
        ColorService colorService;

        Button acceptbtn;
        Button rejectbtn;

        ScrollBarHandler scrollBarHandler;

        private Point scrollPoint => new Point(scrollBarHandler.scrolX, scrollBarHandler.scrolY);

        public AcceptRejectHandler(IAction action, ColorService colorService, Button acceptbtn, Button rejectbtn, ScrollBarHandler scrollBarHandler)
        {
            this.action = action;
            this.colorService = colorService;
            this.acceptbtn = acceptbtn;
            this.rejectbtn = rejectbtn;
            this.scrollBarHandler = scrollBarHandler;
        }

        public void Undo(Graphics graphics)
        {
            action.RestartPoints();
            action.IsDrawing = false;

            ReloadBackupImage(graphics);

            acceptbtn.Visible = false;
            rejectbtn.Visible = false;
        }

        internal void Accept(Graphics graphics)
        {
            action.Accept(graphics, scrollPoint);
            acceptbtn.Visible = false;
            rejectbtn.Visible = false;
        }

        private void ReloadBackupImage(Graphics graphics)
        {
            colorService.DisposeImage();
            action.LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgPrev.jpg", scrollPoint);

            colorService.DisposeImage();
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);

            colorService.DisposeImage();
            action.LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg", scrollPoint);
        }
    }
}
