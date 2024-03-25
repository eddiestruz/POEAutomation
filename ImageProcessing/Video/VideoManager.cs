using ImageProcessing.Drawing;
using MediaToolkit;
using MediaToolkit.Model;
using MediaToolkit.Options;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessing.Video
{
    public class VideoManager
    {

        ImageDrawing m_ImageDrawing;

        public VideoManager()
        {
            m_ImageDrawing = new ImageDrawing();
        }

        public void RemoveDarkPointFromImage(string imagePath, string imageNewPath)
        {
            ImageDrawing m_ImageDrawing = new ImageDrawing();

            var image = m_ImageDrawing.RemoveDarkPoints(imagePath, imageNewPath);

            image.Save(imageNewPath);
        }

        public void RotateImage(string imagePath, string imageNewPath, float angle)
        {
            ImageDrawing m_ImageDrawing = new ImageDrawing();

            var image = m_ImageDrawing.RotateImage(imagePath, angle);

            image.Save(imageNewPath);
        }

        public void CropImages(string imagesPath)
        {
            //TT Window Face Resolution
            Rectangle cropArea = new Rectangle(0, 228, 590, 547);

            var files = GetAllfilesFromDirectory(imagesPath);
            Directory.CreateDirectory($@"{imagesPath}/Done");

            foreach (var file in files)
            {
                var bmp = new Bitmap($@"{imagesPath}/{file}");

                try
                {
                    var image = m_ImageDrawing.CropImage(bmp, cropArea);
                    image.Save($"{imagesPath}/Done/{file}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($@"error croping image: {imagesPath}/{file}");
                }
            }

        }

        public void CreateScreenShotsFromAllVideos()
        {
            string videosPath = $@"C:\Users\Eddie\Desktop\temp\create photo\Photos";
            string outputDirectory = @"C:\Users\Eddie\Desktop\temp\create photo\Photos\Out";

            DirectoryInfo d = new DirectoryInfo(videosPath);

            var files = d.GetFiles("*", SearchOption.AllDirectories)
                         .Where(x => x.Name.ToLower().EndsWith(".mov") || x.Name.ToLower().EndsWith(".mp4"))
                         .ToList();

            foreach (var file in files)
            {
                PersistManyImagesFromVideo(file.FullName, outputDirectory);
            }
        }

        public void RemoveWhitePointsFromPics(string adsPath)
        {
            string PathToSaveImages = $@"{adsPath}\WhiteColors";
            Directory.CreateDirectory(PathToSaveImages);

            DirectoryInfo d = new DirectoryInfo(adsPath);
            var images = d.GetFiles("*.jpg", SearchOption.AllDirectories)
                                   .Where(x => !x.Name.Contains(@"text.jpg"))
                                   .ToList();

            foreach (var imageFile in images)
            {
                Image image = Image.FromFile(imageFile.FullName);
                string fileName = Path.GetFileNameWithoutExtension(imageFile.Name);

                var newImage = m_ImageDrawing.RemoveWhitePoints(imageFile.FullName, PathToSaveImages);
                newImage.Save($@"{PathToSaveImages}\{fileName}.jpg");
            }

        }

        public void CreatImageCalendar(string month)
        {
            string backImagePath = $@"C:\Users\Eddie\Desktop\temp\Chanel\calendar\{month}.jpg";
            string frontImagePath = $@"C:\Users\Eddie\Desktop\temp\Chanel\calendar\{month}text.png";
            string topImagePath = $@"C:\Users\Eddie\Desktop\temp\Chanel\calendar\calendar.jpg";

            string outputDirectory = @"C:\Users\Eddie\Desktop\temp\Chanel\calendar\out";

            ImageDrawing m_ImageDrawing = new ImageDrawing();

            Image photoImg = Image.FromFile(backImagePath);
            Image calendarImg = Image.FromFile(frontImagePath);
            Image topImage = Image.FromFile(topImagePath);

            var photoImgB = m_ImageDrawing.ResizeImage(photoImg, 851, 1280);
            var calendarImgB = m_ImageDrawing.ResizeImage(calendarImg, 851, 450);
            var topImageB = m_ImageDrawing.ResizeImage(topImage, 851, 65);


            calendarImgB = m_ImageDrawing.SetOpacity(calendarImgB, 0.6f);
            topImageB = m_ImageDrawing.SetOpacity(topImageB, 0.4f);

            Image photoCander = m_ImageDrawing.PutImageInsideImageButtom(photoImgB, calendarImgB);
            photoCander = m_ImageDrawing.PutImageInsideImageTop(photoCander, topImageB);

            photoCander = m_ImageDrawing.AddWaterMark(photoCander, 0.4f, 851, 172);
            photoCander.Save($@"{outputDirectory}\marked_{month}.jpg");

        }

        public void CreatImagesForCalendar()
        {
            Image image = Image.FromFile(@"C:\Users\Eddie\Desktop\temp\Chanel\create photo\videosAd.png");
            AddWaterMark(image, @"C:\Users\Eddie\Desktop\temp\Chanel\create photo", "videosAd_marked", 0.3f);
            for (int i = 1; i < 13; i++)
            {
                CreatImageCalendar(i.ToString());
            }
        }

        public void CreateAdLeftAndRightWithBlank(string imagePath, string backgroundImagePath)
        {
            ImageDrawing m_ImageDrawing = new ImageDrawing();

            var image = m_ImageDrawing.CreateAdLeftAndRight(imagePath, backgroundImagePath);

            image.Save($@"C:\Users\Eddie\Desktop\temp\Chanel\Bank\bank clips\clips4sale\found\Ad");
        }

        public void CreateAdLeftAndRight(string leftImagePath, string rightImagePath, string backgroundImagePath, int width, int height)
        {
            ImageDrawing m_ImageDrawing = new ImageDrawing();

            var image = m_ImageDrawing.CreateAdLeftAndRight(leftImagePath, rightImagePath, backgroundImagePath, width, height);

            image.Save($@"C:\Users\Eddie\Desktop\temp\create photo\Photos\Out\finalLeftAndRight.jpg");
        }

        public void CreatImageAdWithIconAndWaterMark()
        {
            string backImagePath = @"C:\Users\Eddie\Desktop\temp\create photo\photos\add.jpg";
            string frontImagePath = @"C:\Users\Eddie\Desktop\temp\create photo\photos\text.jpg";
            string outputDirectory = @"C:\Users\Eddie\Desktop\temp\create photo\photos\out";

            ImageDrawing m_ImageDrawing = new ImageDrawing();

            var backImage = m_ImageDrawing.ResizeImage(backImagePath, 900, 1400);

            Bitmap myBitmap = new Bitmap(frontImagePath);
            //myBitmap.MakeTransparent();

            //Image img = backImage;
            Image img = m_ImageDrawing.PutImageInsideImage(backImage, myBitmap);
            //Image img = m_ImageDrawing.PutImageInsideImageAtButton(backImage, frontImagePath);

            Image borderedImg = m_ImageDrawing.DrawBitmapWithBorder(img, Color.White, 10);
            //borderedImg.Save(@"C:\Users\Eddie\Desktop\temp\create photo\photos\aaa.jpg");

            var borderedImgWithWaterMArk = m_ImageDrawing.AddWaterMark(borderedImg, 0.2f);
            borderedImg.Save($@"{outputDirectory}\borderedImgWithWaterMArk.jpg");

            var borderedImgWithBackground = m_ImageDrawing.PutImageInsideImage(@"C:\Users\Eddie\Desktop\temp\create photo\BackgroundPortrait.png"
                                                                              , borderedImg, false);

            m_ImageDrawing.SaveImage(borderedImgWithBackground, $@"{outputDirectory}\result.jpg");
            var smallImage = m_ImageDrawing.ResizeImage(borderedImg, 300, 400);

            //AddWaterMarks(outputDirectory);

            borderedImg = m_ImageDrawing.AddWaterMark(borderedImgWithBackground, 0.2f);
            //borderedImg = m_ImageDrawing.AddWaterMarkAtButtom(borderedImgWithBackground, 0.3f);
            borderedImg.Save($@"{outputDirectory}\resultWithWaterMark.jpg");
        }

        public void CreatImageWithBordersAndBackground()
        {
            DirectoryInfo d = new DirectoryInfo(@"C:\Users\Eddie\Desktop\temp\create photo\photos");
            var images = d.GetFiles("*", SearchOption.AllDirectories)
                                   .Where(x => !x.Name.Contains(@"text.jpg") && (x.Name.Contains(@".jpg") || x.Name.Contains(@".png")))
                                   .ToList();

            foreach (var image in images)
            {
                string backImagePath = image.FullName;// @"C:\Users\Eddie\Desktop\temp\create photo\photos\add.jpg";

                //string frontImagePath = @"C:\Users\Eddie\Desktop\temp\create photo\photos\text.jpg";
                string outputDirectory = @"C:\Users\Eddie\Desktop\temp\create photo\photos\out";

                ImageDrawing m_ImageDrawing = new ImageDrawing();

                //All
                //int W = 900;
                //int H = 1400;
                //K
                int W = 960;
                int H = 1280;

                var backImage = m_ImageDrawing.ResizeImage(backImagePath, W, H);

                //Bitmap myBitmap = new Bitmap(frontImagePath);
                //myBitmap.MakeTransparent();

                //Image img = backImage;
                Image img = new Bitmap(backImage);
                //Image img = m_ImageDrawing.PutImageInsideImageAtButton(backImage, frontImagePath);

                Image borderedImg = m_ImageDrawing.DrawBitmapWithBorder(img, Color.White, 10);
                //borderedImg.Save(@"C:\Users\Eddie\Desktop\temp\create photo\photos\aaa.jpg");

                var borderedImgWithBackground = m_ImageDrawing.PutImageInsideImage(@"C:\Users\Eddie\Desktop\temp\create photo\BackgroundPortrait.png"
                                                                                  , borderedImg, false);

                m_ImageDrawing.SaveImage(borderedImgWithBackground, $@"{outputDirectory}\result.jpg");
                var smallImage = m_ImageDrawing.ResizeImage(borderedImg, 300, 400);

                //AddWaterMarks(outputDirectory);

                borderedImg = m_ImageDrawing.AddWaterMark(borderedImg, 0.2f);
                borderedImg.Save($@"{outputDirectory}\{image.Name}_finalRes2.jpg");

                borderedImg = m_ImageDrawing.AddWaterMark(borderedImgWithBackground, 0.2f);
                //borderedImg = m_ImageDrawing.AddWaterMarkAtButtom(borderedImgWithBackground, 0.3f);
                borderedImg.Save($@"{outputDirectory}\{image.Name}_finalRes.jpg");
            }
        }

        public void CreatAdsForAllVideos()
        {
            string clipsPath = @"C:\Users\Eddie\Desktop\temp\create photo\Photos";
            string outputDirectory = @"C:\Users\Eddie\Desktop\temp\create photo\Photos\out";

            //CleanPath(outputDirectory);

            PersistAllImagesFromVideos(clipsPath, outputDirectory);

            AddPlayIconAndBordersToAllImages(clipsPath);

            //m_ImageDrawing.SaveImage(image, resultImagePath); 
            //var smallImage = m_ImageDrawing.ResizeImage(image, 300, 400);

            string pathAd = @"C:\Users\Eddie\Desktop\temp\create photo\Photos";
            string imagespath = outputDirectory;
            CreateAddsForAllInMath(pathAd, imagespath);

            string AdsPath = $@"C:\Users\Eddie\Desktop\temp\create photo\Photos";
            string waterMarkPath = @"C:\Users\Eddie\Desktop\temp\create photo\watermark.jpg";
            AddWaterMarks(AdsPath, waterMarkPath, 0.3f);
        }

        public void AddPlayIconAndBordersToAllImages(string outputDirectory)
        {
            DirectoryInfo d = new DirectoryInfo(outputDirectory);
            var images = d.GetFiles("*.jpg", SearchOption.AllDirectories);

            foreach (var imageFile in images)
            {
                AddplayIconeBordersAndPersist(outputDirectory, imageFile);
            }
        }

        public void AddWaterMarks(string adsPath, string waterMarkPath, float transparent)
        {
            Directory.CreateDirectory($@"{adsPath}\Marked");

            DirectoryInfo d = new DirectoryInfo(adsPath);
            var images = d.GetFiles("*.jpg", SearchOption.AllDirectories)
                                   .Where(x => !x.Name.Contains(@"text.jpg"))
                                   .ToList();

            foreach (var imageFile in images)
            {
                Image image = Image.FromFile(imageFile.FullName);
                string fileName = Path.GetFileNameWithoutExtension(imageFile.Name);

                AddWaterMark(image, adsPath, fileName, transparent, 0, 0, waterMarkPath);
            }
        }

        public void AddWaterMark(Image image, string path, string inageName, float trasnparent, int resizeWidth = 0, int resizeHieght = 0, string waterMarkPath = "")
        {
            image = m_ImageDrawing.AddWaterMark(image, trasnparent, resizeWidth, resizeHieght, waterMarkPath);
            image.Save($@"{path}\Marked\{inageName}.jpg");

        }

        public void CreateAddsForAllInMath(string imagespath, string pathAd)
        {
            Directory.CreateDirectory(pathAd);

            DirectoryInfo d = new DirectoryInfo(imagespath);
            var images = d.GetFiles("*.jpg", SearchOption.AllDirectories);
            foreach (var imageFile in images)
            {
                var img = CreateAd($@"{imagespath}\{imageFile.Name}");
                img.Save($@"{pathAd}\Ad_{imageFile.Name}");
            }
        }

        public void PutImageInsideImage(string frontImagePath, string backImagePath2, string resultPath)
        {
            Image frontImage = Image.FromFile(frontImagePath);
            Image backImage = Image.FromFile(backImagePath2);

            //frontImage = m_ImageDrawing.ResizeImage(frontImage, backImage.Width, backImage.Height);
            //Image backImageFixed = m_ImageDrawing.ResizeImage(backImage, 500, 500);
            //backImageFixed.Save(@"C:\Users\Eddie\Downloads\3.jpg");
            Image frontImageFixed = m_ImageDrawing.ResizeImage(frontImage, backImage.Width, backImage.Height);
            //frontImageFixed.Save(@"C:\Users\Eddie\Downloads\3.jpg");
            var res = m_ImageDrawing.PutImageInsideImageFullSize(backImage, frontImageFixed);

            res.Save(resultPath);
        }


        public void AddPlayIconAndBordersToImage(string imagePath)
        {
            var convertedImage = m_ImageDrawing.AddPlayIconAndBordersToImage(imagePath);

            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();

            FileInfo f = new FileInfo(imagePath);
            f.Delete();

            convertedImage.Save($"{imagePath}");
        }

        public void AddplayIconeBordersAndPersist(string outputDirectory, FileInfo imageFile)
        {
            var convertedImage = m_ImageDrawing.AddPlayIconAndBordersToImage(imageFile.FullName);
            string imageName = Path.GetFileNameWithoutExtension(imageFile.Name);

            convertedImage.Save($@"{outputDirectory}\{imageName}_Converted.jpg");

            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();

            imageFile.Delete();
        }

        public void PersistAllImagesFromVideos(string clipsPath, string imagesOutputPath)
        {
            DirectoryInfo d = new DirectoryInfo(clipsPath);
            var files = d.GetFiles("*", SearchOption.AllDirectories)
                                  .Where(x => x.Name.EndsWith(".MOV") || x.Name.EndsWith(".mov") || x.Name.EndsWith(".mp4"))
                                  .ToList();

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file.Name);
                PersistImageFromVideo(file.FullName, $@"{imagesOutputPath}\{fileName}.jpg");
            }
        }

        public void PersistImageFromVideoAddPlayIconAndBordersToImage(string clipsPath, string outputDirectory, string videoName, string photoName, int sec)
        {
            PersistImageFromVideo($@"{clipsPath}\{videoName}", $@"{outputDirectory}\{photoName}", sec);
            AddPlayIconAndBordersToImage($@"{outputDirectory}\{photoName}");
        }


        public void PersistImageFromVideo(string videopath, string imageFilePath, int secondsFromStart = 0)
        {
            using (var engine = new Engine())
            {
                var video = new MediaFile { Filename = videopath };

                engine.GetMetadata(video);

                PersistImage(imageFilePath, secondsFromStart, engine, video);
            }
        }

        public void PersistManyImagesFromVideo(string videopath, string imageFilePath, int lengthInSec = 320)
        {
            using (var engine = new Engine())
            {
                var video = new MediaFile { Filename = videopath };
                engine.GetMetadata(video);

                string fileName = Path.GetFileNameWithoutExtension(videopath);

                try
                {

                    for (int i = 0; i < lengthInSec && i <= Math.Round(video.Metadata.Duration.TotalSeconds, MidpointRounding.AwayFromZero); i++)
                    {
                        PersistImage($@"{imageFilePath}\{fileName}_{i}.jpg", i, engine, video);
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void PersistImage(string imageFilePath, int secondsFromStart, Engine engine, MediaFile video)
        {
            var options = new ConversionOptions { Seek = TimeSpan.FromSeconds(secondsFromStart) };
            var outputFile = new MediaFile { Filename = imageFilePath };

            engine.GetThumbnail(video, outputFile, options);
        }

        public Image CreateAd(string path)
        {
            return m_ImageDrawing.CreateAd(path);
        }


        public void PutFullImageOnImage(string backImagePath, string frontImagePath)
        {
            Bitmap background = new Bitmap(backImagePath);
            Bitmap videosImage = new Bitmap(frontImagePath);

            videosImage.MakeTransparent();
            Image finalImage = m_ImageDrawing.PutImageInsideImage(background, videosImage);
            finalImage.Save(@"C:\Users\Eddie\Desktop\temp\Chanel\create photo\videosAd.png");
        }

        public void CleanPath(string clipsPath)
        {
            System.IO.DirectoryInfo di = new DirectoryInfo(clipsPath);
            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }
        }

        public List<FileInfo> GetAllfilesFromDirectory(string path)
        {
            DirectoryInfo d = new DirectoryInfo(path);

            return d.GetFiles("*", SearchOption.AllDirectories)
                         .ToList();
        }
    }
}
