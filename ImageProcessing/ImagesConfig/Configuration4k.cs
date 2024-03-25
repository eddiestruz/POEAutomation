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
    public class Configuration4k : BaseConfigurationResolution
    {
        public override string Path => "4k";

        public override ImageFinder StashVerificationLocation => new ImageFinder(StashVerification, 200, 400, 65, 110);
        public override ImageFinder StashesDropDownArrow => new ImageFinder(StashDropDownImage, 200, 400, 65, 110);
        public override ImageFinder StashTabLoading => new ImageFinder(StashTabLoadingImage, 40, 250, 170, 350);
    }
}
