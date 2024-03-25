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
    public class Configuration1920 : BaseConfigurationResolution
    {
        public override string Path => "1920";

        //public override ImageFinder IsStashOpenVerification => new ImageFinder($@"{Path}\IsStashOpenVerification.jpg", 190, 490, 40, 90);//V
        public override ImageFinder StashesDropDownArrow => new ImageFinder(StashDropDownImage, 560, 710, 80, 140); //V
        public override ImageFinder StashTabLoading => new ImageFinder(StashTabLoadingImage, 50, 300, 150, 550);//V
        public override ImageFinder ChatWindowOpen => new ImageFinder(ChatOpenImg, 0, 800, 400, 460);//V

        public Configuration1920()
        {
            
        }
    }
}
