using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class ScrollBarHandler
    {
        IAction action;
        ColorService colorService;
        TrackBar trackBar1;

        public int NewWidth;
        public int NewHeight;

        public int scrolX;
        public int scrolY;

        EditorBase form;

        public Point scrollPoint => new Point(scrolX, scrolY);

        public ScrollBarHandler(EditorBase form, IAction action, ColorService service, TrackBar trackBar1, Graphics graphics)
        {
            this.form = form;
            this.action = action;
            this.colorService = service;
            this.trackBar1 = trackBar1;

            initTrackBar(graphics);
        }

        public void initTrackBar(Graphics graphics)
        {
            trackBar1.Minimum = 0;
            trackBar1.Maximum = 20;

            trackBar1.SmallChange = 1;
            trackBar1.LargeChange = 1;

            trackBar1.UseWaitCursor = false;

            action.RefreshScreen(graphics, scrollPoint);
        }

        public void ZoomPicture(Graphics graphics)
        {
            if (trackBar1.Value != 0)
            {
                if (colorService.image != null)
                {
                    colorService.image = (Bitmap)ZoomPicture(colorService.image, new Size(trackBar1.Value, trackBar1.Value));
                }
                if (colorService.imageObject.Image != null)
                {
                    colorService.imageObject.Image = (Bitmap)ZoomPicture(colorService.imageObject.Image, new Size(trackBar1.Value, trackBar1.Value));
                }
            }

            graphics.Clear(SystemColors.Control);
            action.RefreshScreen(graphics, scrollPoint);
        }

        public void Editor_Scroll(Graphics graphics,Point AutoScrollPosition, int formWidth, int formH)
        {
            int newW = formWidth + (-1 * scrolX);
            //if (newW < NewWidth)
            //{
                scrolX = AutoScrollPosition.X;
            //}
            //else
            //{
            //    newW = NewWidth;
            //}

            //int newH = formH + (-1 * scrolY);
            //if (newH < NewHeight)
            //{
                scrolY = AutoScrollPosition.Y;
            //}
            //else
            //{
            //    newH = NewHeight;
            //}

            form.MoveObjects(scrolX, scrolY);
            
            action.RefreshScreen(graphics, scrollPoint);
        }

        public Image ZoomPicture(Image img, Size size)
        {
            NewWidth = img.Width * size.Width / action.ZoomMultiplier;
            NewHeight = img.Height * size.Height / action.ZoomMultiplier;

            //var bm = new Bitmap(img, Convert.ToInt32(NewWidth), Convert.ToInt32(NewHeight));

            //Graphics gpu = Graphics.FromImage(bm);
            //gpu.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            action.ZoomMultiplier = size.Width;

            //return bm;

            return img;
        }
      
    }
}
