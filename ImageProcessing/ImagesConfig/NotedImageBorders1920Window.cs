using System.Drawing;

namespace ImageProcessing.ImagesConfig
{
    public class NotedImageBorders1920Window : NotedImageBorders
    {
        //new ImageBorders(HS,HE, WS,WE);
        public override ImageBorders StashImgBorders => new ImageBorders(0,220, 200, 400);

        public override ImageBorders TradeWindowImgBorders => new ImageBorders(0, 220, 200, 400);

        public override ImageBorders TradeWindowAcceptBtnBorders => new ImageBorders(760, 830, 300, 520);
    }
}