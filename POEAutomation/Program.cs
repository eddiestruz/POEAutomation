using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using AForge.Imaging;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace POEAutomation
{
    public class Program
    {
        public static bool IsProgWorking = true;

        public static bool IsReachedTown = false;
        public static bool IsResqueWasUsed = false;
        public static bool IsTooManyPicks = false;
        public static bool IsSomethingFound = false;
        public static bool IsPickItemBlocked = false;

        public static bool Is3SecTimoutRequested = false;
        public static int NumberPicksInARow = 0;
        public static Color[,] NewScreenImage;

        public static bool IsSeatoTheEast = false;
        public static bool IsSeatoTheWest = false;

        public static int CountBoxLoopTries = 0;
        public static bool IgnoreBoxes = false;
        public static int StashSize = 26;
        public static StashHandle.ShatshesMaps StashPages = new StashHandle.ShatshesMaps();

        public static bool ShowGraph = false;
        public static Point CurrentLocation = new Point(470, 840);
        public static List<Point> LocationHisory = new List<Point>();
        public static List<Point> LocationBorders = new List<Point>();

        public static System.Media.SoundPlayer player = new System.Media.SoundPlayer(System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Beeps\button-6.wav");
        public static Color[,] PortalScrollImg;
        public static Color[,] SarnPortalImg;
        public static Color[,] BloodAqueductPortal;
        public static Color[,] StashImg = ImageAnalyzer.GetImage(@"Stush.jpg");
        public static Color[,] StashVerification = ImageAnalyzer.GetImage(@"IsStashOpenVerification.jpg");
        public static Color[,] StashDropDownImage = ImageAnalyzer.GetImage(@"StushesDropDownArrow.jpg");
        public static Color[,] RFSkillIconInTown = ImageAnalyzer.GetImage("RFSkillIconInTown.jpg");
        public static Color[,] NewInstanceBtn = ImageAnalyzer.GetImage("NewInstanceBtn.jpg");

        public static Color[,] VendorPetrusAndVanjaImg = ImageAnalyzer.GetImage("VendorPetarusAndVanja.jpg");
        public static Color[,] VendorHarganImg = ImageAnalyzer.GetImage("VendorHargan.jpg");
        public static Color[,] VendorSellItemsImg = ImageAnalyzer.GetImage("VendorSellItemsImg.jpg");
        public static Color[,] AcceptBtn = ImageAnalyzer.GetImage("AcceptBtn.jpg");
        public static Color[,] WayPointImg = ImageAnalyzer.GetImage("WayPoint.jpg");
        public static Color[,] SkullImg = ImageAnalyzer.GetImage("SkullImg.jpg");
        public static Color[,] SarnTextInTown = ImageAnalyzer.GetImage("SarnTextInTown.jpg");
        public static Color[,] StashTabLoadingImage = ImageAnalyzer.GetImage("StashTabLoadingImage.jpg");
        public static Color[,] DestroyItemBtnImg = ImageAnalyzer.GetImage("DestroyItemBtn.jpg");
       
        //public static Color[,] InventoryCellBorderVertical = ImageAnalyzer.GetImage("InventoryCellBorderVertical.jpg");
        public static Color[,] InventoryCellBorderHorizontal = ImageAnalyzer.GetImage("InventoryCellBorderHorizontal.jpg");

        public static Thread ThreadDropPicksThread = new Thread(DropPicksThread);
        public static Thread ThreadOpenGoldBoxes = new Thread(OpenGoldBoxes);
        public static Thread ThreadOpenPurpleBoxes = new Thread(OpenPurpleBoxes);
        public static Thread ThreadOpenGrayBoxes = new Thread(OpenGrayBoxes);
        public static Thread ThreadOpenChests = new Thread(new ParameterizedThreadStart(OpenChests));
        public static Thread ThreadTrunk = new Thread(new ParameterizedThreadStart(OpenChests));

        public static DateTime FlaskOneLastDrinkTime = DateTime.Now;
        public static DateTime FlaskTwoLastDrinkTime = DateTime.Now;
        [STAThread]
        static void Main(string[] args)
        {

            Thread.Sleep(2000);

            //ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\SellsToVendor\ZZ-Sold-"+ DateTime.Now.Hour +"-" + DateTime.Now.Minute +"-" + DateTime.Now.Second + ".jpg");
            //Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            ////Color[,] sea = ImageAnalyzer.GetImage("Sea.jpg");

            //int rownum = 1;
            //int colnum = 1;
            //bool isborderup = Inventory.CheckCellUpperBorder(Screen, rownum, colnum);
            //bool isborderdown = Inventory.CheckCellUpperBorder(Screen, rownum, colnum);
            //bool isborderleft = Inventory.CheckCellLeftBorder(Screen, rownum, colnum);
            //bool isborderright = Inventory.CheckCellRightBorder(Screen, rownum, colnum);

            //Point aaa = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(StashNotFound, StashImg);

            //======================================================================================
            //Start Pouse/Resume key
            KeysPressing.StartPressKeyInNewThread();
            //Initialize     
            SetFilter();
            WaitUntilGraphShowRequested();
            NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Color[,] PrevScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Color[,] Chest = ImageAnalyzer.GetImage("Chest.jpg");
            Color[,] Trunk = ImageAnalyzer.GetImage("Trunk.jpg");
            Color[,] BitchMapItemImg = ImageAnalyzer.GetImage(@"BitchMapItem.jpg");
            StashDropDownImage = ImageAnalyzer.GetImage(@"StushesDropDownArrow.jpg");
            Color[,] MapDeviceImg = ImageAnalyzer.GetImage(@"MapDevice.jpg");
            Color[,] InMapDeviceActivateBtnImg = ImageAnalyzer.GetImage(@"InMapDeviceActivateBtn.jpg");
            Color[,] BitchNameImg = ImageAnalyzer.GetImage(@"BitchName.jpg");
            Color[,] GemLevelUpPlusIcon = ImageAnalyzer.GetImage(@"GemLevelUpPlusIcon.jpg");
            PortalScrollImg = ImageAnalyzer.GetImage(@"PortalScrollImg.jpg");
            SarnPortalImg = ImageAnalyzer.GetImage(@"SarnPortalEnterence.jpg");
            BloodAqueductPortal = ImageAnalyzer.GetImage(@"BloodAqueductPortal.jpg");

            //var watch = System.Diagnostics.Stopwatch.StartNew();
            ////NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //Point aa = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, DestroyItemBtnImg,850,1100,450,580);
            //MouseActions.ClickOnPoint(aa,10);
            //watch.Stop();
            //var elapsedMs = watch.ElapsedMilliseconds;
          
            InitializeThreads(NewScreenImage, Chest, Trunk);
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", "---App Started---" + Environment.NewLine);
            player.Play();
            for (int i = 0; i < 5000; i++)
            {
                //Rootins.StartNewMap(StashVerification, BitchMapItemImg, StashDropDownImage, MapDeviceImg, InMapDeviceActivateBtnImg, BitchNameImg);
                //Rootins.BeachMapGoGoGo(GemLevelUpPlusIcon);
                Rootins.BloodEquaducGoGoGo(RFSkillIconInTown, GemLevelUpPlusIcon);
                Rootins.StartBloodEquaducNewInstance(RFSkillIconInTown, StashImg, StashVerification);
            }
        }
        public static void SetFilter()
        {
            string Filename = @"C:\Users\Eddie\Documents\My Games\Path of Exile\Eddie - SFilter.filter";
            string SourceFilename = @"C:\Users\Eddie\Documents\My Games\Path of Exile\Eddie - FullGrind.filter";
            if (File.Exists(Filename))
            {
                File.Delete(Filename);
            }
            File.Copy(SourceFilename, Filename, true);
        }
        [STAThreadAttribute]
        public static void WaitUntilGraphShowRequested()
        {
            Thread WindowForm = new Thread(new ParameterizedThreadStart(WindowStarter));
            WindowForm.Start();
        }
        [STAThreadAttribute]
        public static void WindowStarter(object Obj)
        {
            while (true)
            {
                while (ShowGraph != true)
                    Thread.Sleep(1000);
                ShowGraph = false;
                Application.Run(new MovementMapForm());
            }

        }
        public static void WriteLoopTimeMessage(DateTime StartTime, string Message)
        {
            string Seconds = GetStringSecondsDisplay((DateTime.Now - StartTime).Seconds);
            Console.WriteLine("_____________________________________________");
            Console.WriteLine(DateTime.Now + Message + (DateTime.Now - StartTime).Minutes + " : " + Seconds);
            Console.WriteLine("_____________________________________________");
        }
        public static string GetStringSecondsDisplay(int SecParam)
        {
            string Seconds;
            if (SecParam < 10)
                Seconds = "0" + SecParam;
            else
                Seconds = SecParam.ToString();
            return Seconds;
        }
        [STAThreadAttribute]
        public static void InitializeThreads(Color[,] NewScreenImage, Color[,] Chest, Color[,] Trunk)
        {
            ThreadDropPicksThread.Name = "DropPicks";
            ThreadOpenGoldBoxes.Name = "OpenGoldBoxes";
            ThreadOpenPurpleBoxes.Name = "OpenPurpleBoxes";
            ThreadOpenGrayBoxes.Name = "OpenGrayBoxes";
            ThreadOpenChests.Name = "OpenChests";
            ThreadTrunk.Name = "OpenTrunk";
            //ThreadDropPicksThread.SetApartmentState(ApartmentState.STA);
            //ThreadOpenGoldBoxes.SetApartmentState(ApartmentState.STA);
            //ThreadOpenPurpleBoxes.SetApartmentState(ApartmentState.STA);
            //ThreadOpenGrayBoxes.SetApartmentState(ApartmentState.STA);
            ThreadOpenChests.SetApartmentState(ApartmentState.STA);
            ThreadTrunk.SetApartmentState(ApartmentState.STA);
            ThreadDropPicksThread.Start();
            ThreadOpenGoldBoxes.Start();
            ThreadOpenPurpleBoxes.Start();
            ThreadOpenGrayBoxes.Start();
            //ThreadOpenChests.Start(new object[] { NewScreenImage, Chest });
            //ThreadTrunk.Start(new object[] { NewScreenImage, Trunk });
        }
        public static void DropPicksThread()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                {
                    AI.CheckAndPickItemIfExistBasedOnGreenRow(NewScreenImage);
                    Thread.Sleep(250);
                }
            }
        }
        public static void OpenGoldBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                {
                    AI.CheckAndPickItemIfExistBasedOnGoldRow(NewScreenImage);
                    Thread.Sleep(250);
                }
            }
        }
        public static void OpenPurpleBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                {
                    AI.CheckAndPickItemIfExistBasedOnPurpleRow((Color[,])NewScreenImage);
                    Thread.Sleep(250);
                }
            }
        }
        public static void OpenGrayBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                {
                    AI.CheckAndPickItemIfExistBasedOnGrayRow(NewScreenImage);
                    Thread.Sleep(250);
                }
            }
        }
        public static void OpenChests(object ImageObj)
        {
            object[] Images = (object[])ImageObj;
            Color[,] NewScreenImage2 = (Color[,])Images[0];
            Color[,] Chest = (Color[,])Images[1];
            while (true)
            {
                if (Program.IsReachedTown == false)
                {
                    AI.OpenChestIfExist(NewScreenImage, Chest);
                    Thread.Sleep(250);
                }
            }
        }
        public static void PlayMediaSound()
        {
            Thread t3 = new Thread(() => PlayMediaSoundCall());
            t3.Start();
        }
        public static void PlayMediaSoundCall()
        {
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Beeps\button-6.wav");
            player.Play();
        }
    }
}
