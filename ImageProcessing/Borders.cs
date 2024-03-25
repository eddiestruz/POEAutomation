using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessing
{
    public class ImageBorders
    {
        public int WidthStart { get; set; }
        public int WidthEnd { get; set; }
        public int HieghtStart { get; set; }
        public int HieghtEnd { get; set; }

        public ImageBorders()
        {

        }

        public ImageBorders(int hieghtStart, int hieghtEnd, int widthStart, int widthEnd)
        {
            WidthStart = widthStart;
            WidthEnd = widthEnd;
            HieghtStart = hieghtStart;
            HieghtEnd = hieghtEnd;
        }
    }
}
