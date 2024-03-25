using ImageProcessing;
using ImageProcessing.ImagesConfig.Abstactrion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.ImagesConfig
{
    public class Configuration1680 : BaseConfigurationResolution
    {
        public override string Path => "1680";

        public override ImageFinder StashVerificationLocation => new ImageFinder(StashVerification, 200, 400, 65, 110);
        public override ImageFinder StashesDropDownArrow => new ImageFinder(StashDropDownImage, 200, 400, 65, 110);

        public override ImageFinder StashTabLoading => new ImageFinder(StashTabLoadingImage, 40, 250, 170, 350);
        public override ImageFinder TradeWindowOpen => new ImageFinder(TradeWindowImg, 400, 650, 80, 140);
        public override ImageFinder AccepTradeWindowtBtn => new ImageFinder(AcceptBtn, 200, 335, 750, 850);
        public override ImageFinder CancelSendedTradeBtn => new ImageFinder(CancelSendedTradeBtnImg, 260, 500, 790, 890);
        public override ImageFinder CancelBtnOnTradeWindow => new ImageFinder(CancelBtnOnTradeWindowImg, 655, 870, 730, 850);

        public override NotedPoints Points
        {
            get
            {
                if (m_Points == null)
                    m_Points = new NotedPoints1680();
                return m_Points;
            }
        }
    }
}
