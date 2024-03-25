using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistic
{
    public class StashMap
    {
        IImageConfigurationResolution m_Configuration;

        public ImageFinder StashVerification;
        public Handlers.Item[,] Stash = new Handlers.Item[12, 12];
        public bool IsStashFull = false;

        public StashMap(IImageConfigurationResolution configuration)
        {
            m_Configuration = configuration;
            StashVerification = m_Configuration.GetImageFinder("IsStashOpenVerification.jpg");

            for (int i = 0; i < Stash.GetLength(0); i++)
                for (int j = 0; j < Stash.GetLength(1); j++)
                    Stash[i, j] = new Handlers.Item();
        }
        public void UpdateStash()
        {
            Color[,] SnapUpdatedScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            int countFreeCells = 0;
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    Stash[i, j].IsCellContainAnItem = CheckIfCellContainItem(SnapUpdatedScreen, i, j);
                    if (Stash[i, j].IsCellContainAnItem == false)
                        countFreeCells++;
                }
            }
            if (countFreeCells <= 24)
            {
                if (Handlers.Inventory.VerifyStashStillOpen(StashVerification.ImgMatrix))
                {
                    ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\StashFull\ZZ-Sold-" + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + ".jpg");
                    IsStashFull = true;
                }
            }
        }
        public bool CheckIfCellContainItem(Color[,] StushScreen, int Row, int Col)
        {
            Color CenterCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 23];
            Color UperCellPixel = StushScreen[172 + Row * 48 + 10, 16 + Col * 48 + 23];
            Color DownCellPixel = StushScreen[172 + Row * 48 + 36, 16 + Col * 48 + 23];
            Color LeftCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 10];
            Color RightCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 36];

            if (CenterCellPixel.R <= 10 && CenterCellPixel.G <= 10 && CenterCellPixel.B <= 10 &&
                UperCellPixel.R <= 10 && UperCellPixel.G <= 10 && UperCellPixel.B <= 10 &&
                DownCellPixel.R <= 10 && DownCellPixel.G <= 10 && DownCellPixel.B <= 10 &&
                LeftCellPixel.R <= 10 && LeftCellPixel.G <= 10 && LeftCellPixel.B <= 10 &&
                RightCellPixel.R <= 10 && RightCellPixel.G <= 10 && RightCellPixel.B <= 10)
            {
                return false;
            }
            return true;
        }

    }
}
