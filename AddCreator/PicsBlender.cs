using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisioForge.Libs.TagLib;

namespace AddCreator
{
    public class PicsBlender
    {
        private static void BlendPics(Bitmap bg, Bitmap front, int deltaLeft, int deltaTop)
        {
            for (int y = 0; y < front.Height; y++)
            {
                for (int x = 0; x < front.Width; x++)
                {
                    var pixel = front.GetPixel(x, y);

                    if (pixel.R >= 255 && pixel.B >= 255 && pixel.G >= 255)
                    {
                        Color newColor = bg.GetPixel(x+deltaLeft,y+deltaTop);
                        front.SetPixel(x,y, newColor);
                    }
                }
            }
        }

        public static void BlendPics(PictureBox back, PictureBox front)
        {
            int leftdelta = Math.Abs(front.Left - back.Left);

            int topdelta = Math.Abs(front.Top - back.Top);

            BlendPics((Bitmap)back.Image, (Bitmap)front.Image, leftdelta, topdelta);
        }
    }
}
