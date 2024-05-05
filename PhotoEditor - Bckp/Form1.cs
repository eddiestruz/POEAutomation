using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoEditor
{
    public partial class Form1 : Form
    {
        private Bitmap drawingBitmap;
        private List<Point> points = new List<Point>();

        public Form1()
        {
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(2000, 1500); // Set a larger scrollable area
            this.Paint += DrawingForm_Paint;
            //this.MouseDown += DrawingForm_MouseDown;
            //this.MouseMove += DrawingForm_MouseMove;

            InitializeDrawingSurface();
        }


        private void InitializeDrawingSurface()
        {
            drawingBitmap = new Bitmap(@"C:\Users\Eddie\Desktop\Project - Copy\1.jpg");
            //drawingBitmap = new Bitmap(2000, 1500); // Create a bitmap to fit the scrollable area
            using (Graphics g = Graphics.FromImage(drawingBitmap))
            {
                g.Clear(Color.White);  // Clear with white background

                Rectangle rectangle = new Rectangle(0, 0, drawingBitmap.Width, drawingBitmap.Height);
                g.DrawImage(drawingBitmap, rectangle);
            }
        }

        private void DrawingForm_Paint(object sender, PaintEventArgs e)
        {
            // Adjust the graphics clipping area
            Point scrolledPoint = new Point(this.AutoScrollPosition.X, this.AutoScrollPosition.Y);
            e.Graphics.DrawImage(drawingBitmap, scrolledPoint);
        }

        private void DrawingForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                points.Add(new Point(e.X - this.AutoScrollPosition.X, e.Y - this.AutoScrollPosition.Y)); // Correct for scrolling
            }
        }

        private void DrawingForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && points.Count > 0)
            {
                Point lastPoint = points[points.Count - 1];
                Point currentPoint = new Point(e.X - this.AutoScrollPosition.X, e.Y - this.AutoScrollPosition.Y);
                using (Graphics g = Graphics.FromImage(drawingBitmap))
                {
                    g.DrawLine(Pens.Black, lastPoint, currentPoint); // Draw line to the bitmap
                }
                points.Add(currentPoint);
                Invalidate(); // Invalidate to trigger a repaint
            }
        }
    }
}
