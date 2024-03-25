using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;

namespace Logistic
{
    public partial class Handlers
    {
        public static int StashSize = 26;
        public static bool IsPickItemBlocked;
        public static bool IsProgWorking = true;
        public static StashHandle.ShatshesMaps StashPages = new StashHandle.ShatshesMaps();

        static IImageConfigurationResolution config = ConfigurationResolutionFactory.GetInstance();

        public static Color[,] StashImg = config.StashImg;
        public static Color[,] StashVerification = config.StashVerification;
        public static Color[,] StashDropDownImage = config.StashDropDownImage;
        public static Color[,] AcceptBtn = config.AcceptBtn;
        public static Color[,] StashTabLoadingImage = config.StashTabLoadingImage;
    }
}
