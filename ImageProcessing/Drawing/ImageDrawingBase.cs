using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessing.Drawing
{
    public abstract class ImageDrawingBase
    {

        public Bitmap ResizeImage(string imagePath, int width, int height)
        {
            Image image = Image.FromFile(imagePath);
            return ResizeImage(image, width, height);
        }

        public Bitmap ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        public void SaveImage(Image boarderedImgWithPlay, string resultImagePath)
        {
            boarderedImgWithPlay.Save(resultImagePath);
        }

        public Image PutImageInsideImage(string backImagePath, string frontImagePath, bool trasparent)
        {
            Image backImg = Image.FromFile(backImagePath);
            return PutImageInsideImage(backImg, frontImagePath, trasparent);
        }

        public Image PutImageInsideImage(Image backImg, string frontImagePath, bool trasparent)
        {
            Image mrkImg = Image.FromFile(frontImagePath);
            return PutImageInsideImage(backImg, mrkImg, trasparent);
        }

        public Image PutImageInsideImage(string backImgPath, Image frontImage, bool trasparent)
        {
            Image backImg = Image.FromFile(backImgPath);
            return PutImageInsideImage(backImg, frontImage, trasparent);
        }

        protected Image PutImageInsideImageOnTheLeftSide(Image backImg, Image frontImage)
        {
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(frontImage, (int)(backImg.Width / 3.8333) - frontImage.Width / 2, backImg.Height / 2 - frontImage.Height / 2);
            return backImg;
        }

        protected Image PutImageInsideImageOnTheRightSide(Image backImg, Image frontImage)
        {
            Bitmap myBitmap = new Bitmap(frontImage);
            //myBitmap.MakeTransparent();

            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, (int)(backImg.Width * 7.3 / 10) - myBitmap.Width / 2, backImg.Height / 2 - myBitmap.Height / 2);
            return backImg;
        }

        public Image PutImageInsideImageFullSize(Image backImg, Image mrkImg, bool transparent = true)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            if (transparent)
                myBitmap.MakeTransparent();

            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, 0 , 0 );
            return backImg;
        }

        public Image PutImageInsideImage(Image backImg, Image mrkImg, bool transparent = true)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            if (transparent)
                myBitmap.MakeTransparent();

            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, backImg.Width/2 - myBitmap.Width/2, backImg.Height/2  - myBitmap.Height/2 );
            return backImg;
        }

        public Image PutImageInsideImageAtButton(Image backImg, string frontImagePath)
        {
            Image mrkImg = Image.FromFile(frontImagePath);
            return PutImageInsideImageAtButton(backImg, mrkImg);
        }

        public Image PutImageInsideImageAtButton(Image backImg, Image mrkImg)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            myBitmap.MakeTransparent();
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, backImg.Width / 2 - myBitmap.Width / 2, (int)(backImg.Height / 1.4) - myBitmap.Height / 2);
            return backImg;
        }

        public Image PutImageInsideImageAtTop(Image backImg, string frontImagePath)
        {
            Image mrkImg = Image.FromFile(frontImagePath);
            return PutImageInsideImageAtTop(backImg, mrkImg);
        }

        public Image PutImageInsideImageAtTop(Image backImg, Image mrkImg)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            myBitmap.MakeTransparent();
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, backImg.Width / 2 - myBitmap.Width / 2, backImg.Height / 5 - myBitmap.Height / 2);
            return backImg;
        }

        public Image PutImageInsideImageButtom(Image backImg, Image mrkImg)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            //myBitmap.MakeTransparent();
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, 0, backImg.Height - 390);
            return backImg;
        }

        public Image PutImageInsideImageTop(Image backImg, Image mrkImg)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            //myBitmap.MakeTransparent();
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, 0, 0);
            return backImg;
        }

        public Image PutImageInsideImagefULL(Image backImg, Image mrkImg)
        {
            Bitmap myBitmap = new Bitmap(mrkImg);
            myBitmap.MakeTransparent();
            Graphics g = Graphics.FromImage(backImg);
            g.DrawImage(myBitmap, 0, 0);
            return backImg;
        }

        public Image DrawBitmapWithBorder(Image image, Color color, int borderSize = 10)
        {
            int newWidth = image.Width + (borderSize * 2);
            int newHeight = image.Height + (borderSize * 2);

            Image newImage = new Bitmap(newWidth, newHeight);
            using (Graphics gfx = Graphics.FromImage(newImage))
            {
                using (Brush border = new SolidBrush(color))
                {
                    gfx.FillRectangle(border, 0, 0, newWidth, newHeight);
                }
                gfx.DrawImage(image, new Rectangle(borderSize, borderSize, image.Width, image.Height));
            }

            return newImage;
        }

        public Bitmap SetOpacity(Bitmap image, float opacity)
        {
            var colorMatrix = new ColorMatrix();
            colorMatrix.Matrix33 = opacity;
            var imageAttributes = new ImageAttributes();
            imageAttributes.SetColorMatrix(
                colorMatrix,
                ColorMatrixFlag.Default,
                ColorAdjustType.Bitmap);
            var output = new Bitmap(image.Width, image.Height);
            using (var gfx = Graphics.FromImage(output))
            {
                gfx.SmoothingMode = SmoothingMode.AntiAlias;
                gfx.DrawImage(
                    image,
                    new Rectangle(0, 0, image.Width, image.Height),
                    0,
                    0,
                    image.Width,
                    image.Height,
                    GraphicsUnit.Pixel,
                    imageAttributes);
            }
            return output;
        }
    }
}
