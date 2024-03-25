using System.Drawing;

namespace ImageProcessing.ImagesConfig
{
    public class NotedImageBorders
    {
        //new ImageBorders(HS,HE, WS,WE);
        public virtual ImageBorders StashImgBorders => new ImageBorders(0,220, 200, 400);

        public virtual ImageBorders TradeWindowImgBorders => new ImageBorders(0, 220, 200, 400);

        public virtual ImageBorders TradeWindowAcceptBtnBorders => new ImageBorders(830, 900, 300, 520);
    }
}