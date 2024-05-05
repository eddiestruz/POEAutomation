using ImageProcessing;
using PhotoEditor.Abstraction.RectDrawing;
using PhotoEditor.DisplayRelated;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PhotoEditor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var colorService = new ColorService();
            //var pointsSelection = new PointsSelection(colorService, 200, 100);
            //int ZoomMultiplier = 1;
            //var scrollAddon = new System.Drawing.Point(0, 0);

            //colorService.imagePixels = new Color[200, 100];

            //ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgPrev.jpg", colorService.imagePixels);
            
            //var selectedRows = pointsSelection.InitSelectedRows(pointsSelection.SelectedPoint, ZoomMultiplier, scrollAddon);
            //pointsSelection.GetBackOrgPart(selectedRows);
            //colorService.DisposeImage();

            //ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            ////LoadAndDrawImage(graphics, $@"{colorService.persistingPath}\ImgAfter.jpg");
            //colorService.LoadImage($@"{colorService.persistingPath}\ImgAfter.jpg");



            //var t = new Thread((ThreadStart)(() =>
            //{
            //    var picform = new Form1();
            //    picform.ShowDialog();
            //}));

            //t.SetApartmentState(ApartmentState.STA);
            //t.Start();
            //t.Join();
            //Console.WriteLine("editor started");
            //Console.ReadKey();

            var t = new Thread((ThreadStart)(() =>
            {
                Editor editor = new Editor();
                editor.ShowDialog();
            }));

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            Console.WriteLine("editor started");
            Console.ReadKey();

        }
    }
}
