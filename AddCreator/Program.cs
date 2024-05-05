using System;
using System.Linq;
using System.Drawing;
using ImageProcessing.Drawing;
using System.IO;
using System.Diagnostics;
using MediaToolkit;
using MediaToolkit.Model;
using MediaToolkit.Options;
using ImageProcessing.Video;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace AddCreator
{
    public class Program
    {
        static void Main(string[] args)
        {
            //PicksForm picksForm = new PicksForm();
            //picksForm.ShowDialog();

            string videoScreenShotsPath = @"C:\Users\Eddie\Desktop\temp\Chanel\Bank\video screens";

            VideoManager videoManager = new VideoManager();
            ImageDrawing m_ImageDrawing = new ImageDrawing();

            string leftImg = @"C:\Users\Eddie\Desktop\temp\create photo\Photos\1.jpg";
            string rightImg = @"C:\Users\Eddie\Desktop\temp\create photo\Photos\2.jpg";
            string backGroundImg = @"C:\Users\Eddie\Desktop\temp\create photo\background.jpg";

            //videoManager.CropImages(@"C:\Users\Eddie\Desktop\temp\create photo\pics");

            //videoManager.RemoveDarkPointFromImage(@"C:\Users\Eddie\Downloads\Untitled.jpg", @"C:\Users\Eddie\Downloads\Untitled2.jpg");
            videoManager.PutImageInsideImage(@"C:\Users\Eddie\Desktop\Project - Copy\miss1.jpg", @"C:\Users\Eddie\Desktop\Project - Copy\BackGround.jpg", @"C:\Users\Eddie\Desktop\Project - Copy\res.jpg");

            videoManager.RotateImage(@"C:\Users\Eddie\Desktop\temp\create photo\WaterMarkVelo.jpg",
                                     @"C:\Users\Eddie\Desktop\temp\create photo\WaterMarkVeloRot.jpg",65);

            videoManager.CreateAdLeftAndRight(leftImg, rightImg, backGroundImg, 520, 800 );

            videoManager.CreatImageWithBordersAndBackground();

            videoManager.CreatImageAdWithIconAndWaterMark();


            videoManager.CreatImagesForCalendar();


            videoManager.CreatAdsForAllVideos();

            videoManager.CreateScreenShotsFromAllVideos();


            string pathAd = @"C:\Users\Eddie\Desktop\temp\Chanel\Bank\free bank\temp\Ads";
            string imagespath = @"C:\Users\Eddie\Desktop\temp\Chanel\Bank\free bank\temp";
            videoManager.CreateAddsForAllInMath(imagespath, pathAd);

            string AdsPath = $@"C:\Users\Eddie\Desktop\temp\create photo\Photos\Out";
            string waterMarkPath = @"C:\Users\Eddie\Desktop\temp\create photo\WaterMark MysticMiss.jpg";
            videoManager.AddWaterMarks(AdsPath, waterMarkPath, 1f);
            videoManager.RemoveWhitePointsFromPics($@"{AdsPath}\marked");
        }
    }
}
