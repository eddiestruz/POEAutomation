using ImageProcessing.ImagesConfig.Abstactrion;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas.Abstraction;
using POENotifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation.Areas.TownAreas
{
    public class HideOut : TownAreaBase
    {
        public HideOut(BasicAiActions BasicAi, IImageConfigurationResolution imageConfiguration,ClientHandler clientHandler) : base(BasicAi, imageConfiguration, clientHandler)
        {
        }

        public override bool ClickOnVendor()
        {
            bool isVendorFound = ImageConfiguration.HideOutVendor.ClickOnImage();
            if (!isVendorFound)
                isVendorFound = ImageConfiguration.HideOutVendor.ClickOnImageFullscreen();

            if (!isVendorFound)
                return false;

            Thread.Sleep(3000);
            return true;
        }
    }
}
