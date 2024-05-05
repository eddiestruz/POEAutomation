using System.Drawing;

namespace ImageProcessing.Drawing
{
    public class ImageDrawing : ImageDrawingBase
    {
        const string BackgroundImagePath = @""; //@"C:\Users\Eddie\Desktop\temp\create photo\Background.png";
        const string BlankImagePath = @""; //@"C:\Users\Eddie\Desktop\temp\create photo\blank.png";
        const string PlayImagePath = @""; //@"C:\Users\Eddie\Desktop\temp\create photo\test\PlayTransparent2.png";
        string waterMarkPath = @""; //@"C:\Users\Eddie\Desktop\temp\create photo\watermark.jpg";


        const int Height = 1280;
        const int Width = 720;
        const int BorderSize = 10;

        Image BackgroundImage;
        Image PlayImage;

        public ImageDrawing()
        {
            //BackgroundImage = Image.FromFile(BackgroundImagePath);
            //PlayImage = Image.FromFile(PlayImagePath);
        }

        public Image CropImage(Bitmap img, Rectangle cropArea)
        {
            return img.Clone(cropArea, img.PixelFormat);
        }

        public Image RotateImage(string imagePath, float angle)
        {
            Bitmap bmp = new Bitmap(imagePath);
            Bitmap rotatedImage = new Bitmap(bmp.Width, bmp.Height);
            rotatedImage.SetResolution(bmp.HorizontalResolution, bmp.VerticalResolution);

            using (Graphics g = Graphics.FromImage(rotatedImage))
            {
                // Set the rotation point to the center in the matrix
                g.TranslateTransform(bmp.Width / 2, bmp.Height / 2);
                // Rotate
                g.RotateTransform(angle);
                // Restore rotation point in the matrix
                g.TranslateTransform(-bmp.Width / 2, -bmp.Height / 2);
                // Draw the image on the bitmap
                g.DrawImage(bmp, new Point(0, 0));
            }

            return rotatedImage;
        }

        public Image AddWaterMark(Image image, float trancperentPersent, int resizeWidth = 0, int resizeHieght = 0, string requestedWaterMarkPath = "")
        {
            if (!string.IsNullOrEmpty(requestedWaterMarkPath))
                waterMarkPath = requestedWaterMarkPath;

            Bitmap myBitmap = new Bitmap(waterMarkPath);

            if (resizeWidth != 0 && resizeHieght != 0)
                myBitmap = ResizeImage(myBitmap, resizeWidth, resizeHieght);


            myBitmap.MakeTransparent();
            myBitmap = SetOpacity(myBitmap, trancperentPersent);
            Image finalImage = PutImageInsideImage(image, myBitmap);

            return finalImage;
        }

        public Image AddWaterMarkAtButtom(Image image, float trancperentPersent, int resizeWidth = 0, int resizeHieght = 0, string requestedWaterMarkPath = "")
        {
            //Bitmap myBitmap = new Bitmap(mrkImg);
            //myBitmap.MakeTransparent();
            //Graphics g = Graphics.FromImage(backImg);
            //g.DrawImage(myBitmap, backImg.Width / 2 - myBitmap.Width / 2, (int)(backImg.Height / 1.4) - myBitmap.Height / 2);
            //return backImg;

            if (!string.IsNullOrEmpty(requestedWaterMarkPath))
                waterMarkPath = requestedWaterMarkPath;

            Bitmap myBitmap = new Bitmap(waterMarkPath);

            if (resizeWidth != 0 && resizeHieght != 0)
                myBitmap = ResizeImage(myBitmap, resizeWidth, resizeHieght);

            myBitmap.MakeTransparent();
            myBitmap = SetOpacity(myBitmap, trancperentPersent);
            Image finalImage = PutImageInsideImageAtButton(image, myBitmap);

            return finalImage;
        }

        public Image AddPlayIconAndBordersToImage(string imagePath)
        {
            var image = ResizeImage(imagePath, Width, Height);

            Image imgWithPlay = PutImageInsideImage(image, PlayImagePath, true);
            Image boarderedImgWithPlay = DrawBitmapWithBorder(imgWithPlay, Color.White, BorderSize);

            return boarderedImgWithPlay;
        }

        public Image RemoveDarkPoints(string imagePath, string imageSavedPath)
        {
            var backgroundImage = Image.FromFile(imagePath);

            var image = ResizeImage(backgroundImage, backgroundImage.Width, backgroundImage.Height);

            var cleanImage = ChangeColorDarkToWhite(image);

            cleanImage.Save(imageSavedPath);
            return cleanImage;
        }


        public Image RemoveWhitePoints(string imagePath, string imageSavedPath)
        {
            var backgroundImage = Image.FromFile(imagePath);

            var image = ResizeImage(backgroundImage, backgroundImage.Width, backgroundImage.Height);

            var cleanImage = ChangeColorWhiteToUpperPixel(image);

            return cleanImage;
        }

        public static Bitmap ChangeColorWhiteToUpperPixel(Bitmap scrBitmap)
        {  
            Color actualColor;
            //make an empty bitmap the same size as scrBitmap
            Bitmap newBitmap = new Bitmap(scrBitmap.Width, scrBitmap.Height);

            int countChanges = 0;
            for (int i = 0; i < scrBitmap.Width; i++)
            {
                var prevColor = scrBitmap.GetPixel(i, 0);
                for (int j = 1; j < scrBitmap.Height; j++)
                {
                    //get the pixel from the scrBitmap image
                    actualColor = scrBitmap.GetPixel(i, j);
                    if (actualColor.B >= 200 && actualColor.G >= 200 && actualColor.R >= 200)
                    {
                        newBitmap.SetPixel(i, j, prevColor);
                        countChanges++;
                    }
                    else
                    {
                        newBitmap.SetPixel(i, j, actualColor);
                        prevColor = actualColor;
                    }
                }
            }
            return newBitmap;
        }

        public static Bitmap ChangeColorDarkToWhite(Bitmap scrBitmap)
        {
            //You can change your new color here. Red,Green,LawnGreen any..
            Color newColor = Color.White;
            Color actualColor;
            //make an empty bitmap the same size as scrBitmap
            Bitmap newBitmap = new Bitmap(scrBitmap.Width, scrBitmap.Height);
            for (int i = 0; i < scrBitmap.Width; i++)
            {
                for (int j = 0; j < scrBitmap.Height; j++)
                {
                    //get the pixel from the scrBitmap image
                    actualColor = scrBitmap.GetPixel(i, j);
                    if (actualColor.B < 120 && actualColor.G < 120 && actualColor.R < 120)
                        newBitmap.SetPixel(i, j, newColor);
                    else
                        newBitmap.SetPixel(i, j, actualColor);
                }
            }
            return newBitmap;
        }

        public Image CreateAdLeftAndRight(string imagePath, string backgroundImagePath)
        {
            var backgroundImage = Image.FromFile(backgroundImagePath);

            var image = ResizeImage(imagePath, Width, Height);
            var blankImage = ResizeImage(BlankImagePath, 1012, 1352);

            Image addImage = PutImageInsideImageOnTheLeftSide(backgroundImage, image);

            addImage = PutImageInsideImageOnTheRightSide(addImage, blankImage);

            //Image boarderedImgWithPlay = DrawBitmapWithBorder(imgWithPlay, BorderSize);

            return addImage;
        }

        public Image CreateAdLeftAndRight(string leftImagePath, string rightImagePath, string backgroundImagePath, int width, int height)
        {
            var backgroundImage = Image.FromFile(backgroundImagePath);

            var leftImage = ResizeImage(leftImagePath, width, height);
            var rightImage = ResizeImage(rightImagePath, width, height);

            Image addImage = PutImageInsideImageOnTheLeftSide(backgroundImage, leftImage);

            addImage = PutImageInsideImageOnTheRightSide(addImage, rightImage);

            //Image boarderedImgWithPlay = DrawBitmapWithBorder(imgWithPlay, BorderSize);

            return addImage;
        }

        public Image CreateAd(string imagePath, Image backgroundImage)
        {
            var image = ResizeImage(imagePath, Width, Height);
            var blankImage = ResizeImage(BlankImagePath, 912, 1252);

            Image addImage = PutImageInsideImageOnTheLeftSide(backgroundImage, image);

            addImage = PutImageInsideImageOnTheRightSide(addImage, blankImage);

            //Image boarderedImgWithPlay = DrawBitmapWithBorder(imgWithPlay, BorderSize);

            return addImage;
        }

        public Image CreateAd(string imagePath)
        {
            return CreateAd(imagePath, BackgroundImage);
        }
    }
}
