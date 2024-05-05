using System;
using System.Collections.Generic;
using System.Threading;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Security;
using MouseAndKeyBoardActions;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;
using ManaFistBooster.Builds;
using ManaFistBooster.GuardResques;
using LogProject;
using ManaFistBoosterClassLibrary.ScreenResolutions;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas;
using POEAutomation.Areas;
using ManaFistBooster;
using POEAutomation.Areas.Abstraction;
using POENotifications;
using ManaFistBoosterClassLibrary.KeysImplementation;

namespace POEAutomation
{
    public static class Program
    {
        public static ILogger Logger;

        public static bool IsProgWorking = true;
        public static bool IsReachedTown = false;
        public static bool IsTownFoundSuccessfully = false;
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

        public static string LastStep = "";
        public static System.Media.SoundPlayer player = new System.Media.SoundPlayer(System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Beeps\button-6.wav");
        public static Color[,] SarnPortalImg;
        public static Color[,] BloodAqueductPortal;

        //RF Build
        public static AreaIdentifierPicks UsedBuild;
        //RF Summoner
        //public static AreaIdentifierPicks UsedBuild = new AreaIdentifierPicks(BuildNum.Summoner, @"Snap\InOrOutTown\RaiseZombie\ZombieInSide.jpg", @"Snap\InOrOutTown\RaiseZombie\ZombieOutSide.jpg");

        //public static ManaFistBooster.Flask2 Flask = new ManaFistBooster.Flask2();
        public static Thread ThreadDropPicksThread = new Thread(DropPicksThread);
        public static Thread ThreadOpenGoldBoxes = new Thread(OpenGoldBoxes);
        public static Thread ThreadOpenPurpleBoxes = new Thread(OpenPurpleBoxes);
        public static Thread ThreadOpenGrayBoxes = new Thread(OpenGrayBoxes);
        public static Thread ThreadOpenChests = new Thread(new ParameterizedThreadStart(OpenChests));
        public static Thread ThreadTrunk = new Thread(new ParameterizedThreadStart(OpenChests));

        public static DateTime FlaskOneLastDrinkTime = DateTime.Now;
        public static DateTime FlaskTwoLastDrinkTime = DateTime.Now;

        public static IImageConfigurationResolution ImageConfig;
        public static BasicAiActions BasicAi;
        public static HighGate highGate;
        public static Sarn sarn;
        public static HideOut HideOut;
        public static PoeProccessHandler poeProccess;
        public static KeysPressing KeyPressListener = new KeysPressing();

        [STAThread]
        static void Main(string[] args)
        {
            //creating Grind filter into SwapFilter from a given EndGame.filter
            FilesHandling.ConvertFileToGrind(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter", @"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilters\SwapFilter.filter");

            Logger = new Logger(@"C:\Users\Eddie\Desktop\SellsToVendor\log.txt");

            string StrPAth = @"C:\Program Files (x86)\Grinding Gear Games\Path of Exile\logs\Client.txt";
            string targetPath = @"C:\Users\Eddie\Documents\My Games\Path of Exile\Eddie\Client.txt";
            var clientHandler = new ClientHandler(StrPAth, targetPath);

            IKeys keysProvider = new SendInputWrapper();

            MoltenShellResqueGuard moltenShellResqueGuard = new MoltenShellResqueGuard(Logger);
            var build = new MeleCyclone(keysProvider, moltenShellResqueGuard);
            UsedBuild = new AreaIdentifierPicks(BuildNum.RF, @"Snap\InOrOutTown\RF\RFSkillIconInTown.jpg", @"Snap\InOrOutTown\RF\RFOutSide.jpg", build, Logger);

            ImageConfig = ConfigurationResolutionFactory.GetInstance("1920Window");
            ManaFistBooster.Screen.requestedRes = ExistingResolutions.Screen1920Window;

            BasicAi = new BasicAiActions(ImageConfig);
            highGate = new HighGate(BasicAi, ImageConfig, clientHandler);
            sarn = new Sarn(BasicAi, ImageConfig, clientHandler);
            HideOut = new HideOut(BasicAi, ImageConfig, clientHandler);
            poeProccess = new PoeProccessHandler(ImageConfig);
            MakeActions makeActions = new MakeActions();

            IArea Area = new BloodEqueduc(ImageConfig, build, BasicAi, HideOut, makeActions, highGate, sarn, poeProccess);
            Rootins rootins = new Rootins(Area, highGate, sarn, ImageConfig, Logger);

            KeyPressListener.StartKeysListening();
            KeyPressListener.SubscribeKeyPress(ActiveDeActiveProgram);

            Thread.Sleep(3000);

            // poeProccess.ReStartPathOfExileGame();

            //TryGetDataOfItemInCell();
            //Logistic.Handlers.Inventory.OpenWantedStashAndPutItemsToIt(new StashHandler(), 0, new List<Logistic.Handlers.Item>(), "Currency");
            //HideOut.StoreAndSellItems(new StashHandler());

            ///Jewels Related
            //SeleniumProj.PoeWebData.GetUsageOfJewels();
            //Data.GetAllWeaponModsToFile();  
            //ORBS.CraftingItems craftItem = new ORBS.CraftingItems();
            //craftItem.CobaltJewel.CraftGoodMod();
            //craftItem.GhastlyEyeJewel.CraftGoodMod();

            WaitUntilGraphShowRequested();
            NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Color[,] PrevScreenImage = NewScreenImage;
            Color[,] Chest = ImageAnalyzer.GetImage("Chest.jpg");
            Color[,] Trunk = ImageAnalyzer.GetImage("Trunk.jpg");
            Color[,] BitchMapItemImg = ImageAnalyzer.GetImage(@"BitchMapItem.jpg");
            //StashDropDownImage = ImageAnalyzer.GetImage(@"StushesDropDownArrow.jpg");
            Color[,] MapDeviceImg = ImageAnalyzer.GetImage(@"MapDevice.jpg");
            Color[,] InMapDeviceActivateBtnImg = ImageAnalyzer.GetImage(@"InMapDeviceActivateBtn.jpg");
            Color[,] BitchNameImg = ImageAnalyzer.GetImage(@"BitchName.jpg");

            SarnPortalImg = ImageAnalyzer.GetImage(@"SarnPortalEnterence.jpg");

            InitializeThreads();
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", "---App Started---" + Environment.NewLine);
            player.Play();

            //Rootins.SellChaosSets(5);    

            bool IsAllGood = true;
            for (int i = 0; i < 5000; i++)
            {
                //Rootins.StartNewMap(StashVerification, BitchMapItemImg, StashDropDownImage, MapDeviceImg, InMapDeviceActivateBtnImg, BitchNameImg);
                //Rootins.BeachMapGoGoGo(GemLevelUpPlusIcon);
                IsAllGood = rootins.StartAreaRun(IsAllGood);
            }
        }

        private static void ActiveDeActiveProgram(Keys key, IntPtr lParam, IntPtr wParam)
        {
            if (key == Keys.P)
            {
                if (IsProgWorking == false)
                {
                    IsProgWorking = true;
                    lock (MouseAndKeyBoardActions.KeysPressing.thisLock)
                    {
                        IsProgWorking = !IsProgWorking;
                        Thread.Sleep(100);
                    }
                }
                else
                    IsProgWorking = false;
            }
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
        public static void InitializeThreads()
        {
            ThreadDropPicksThread.Name = "DropPicks";
            ThreadOpenGoldBoxes.Name = "OpenGoldBoxes";
            ThreadOpenPurpleBoxes.Name = "OpenPurpleBoxes";
            ThreadOpenGrayBoxes.Name = "OpenGrayBoxes";

            //ThreadOpenChests.Name = "OpenChests";
            //ThreadTrunk.Name = "OpenTrunk";
            //ThreadOpenChests.SetApartmentState(ApartmentState.STA);
            //ThreadTrunk.SetApartmentState(ApartmentState.STA);

            ThreadDropPicksThread.Start();
            ThreadOpenGoldBoxes.Start();
            ThreadOpenPurpleBoxes.Start();
            ThreadOpenGrayBoxes.Start();

        }

        public static void DropPicksThread()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                    BasicAi.CheckAndPickItemIfExistBasedOnGreenRow(NewScreenImage);
                Thread.Sleep(250);

            }
        }

        public static void OpenGoldBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                    BasicAi.CheckAndPickItemIfExistBasedOnGoldRow(NewScreenImage);
                Thread.Sleep(250);

            }
        }

        public static void OpenPurpleBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                    BasicAi.CheckAndPickItemIfExistBasedOnPurpleRow((Color[,])NewScreenImage);
                Thread.Sleep(250);
            }
        }

        public static void OpenGrayBoxes()
        {
            while (true)
            {
                if (Program.IsReachedTown == false)
                    BasicAi.CheckAndPickItemIfExistBasedOnGrayRow(NewScreenImage);
                Thread.Sleep(250);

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
                    BasicAi.OpenChestIfExist(NewScreenImage, Chest);
                Thread.Sleep(250);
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

        public static SecureString ToSecureString(this string source)
        {
            if (string.IsNullOrWhiteSpace(source))
                return null;
            else
            {
                SecureString result = new SecureString();
                foreach (char c in source.ToCharArray())
                    result.AppendChar(c);
                return result;
            }
        }

        public static void TryGetDataOfItemInCell()
        {
            string ClipBoardTxt = $@"Item Class: Divination Cards
Rarity: Divination Card
Humility
--------
Stack Size: 1/9
--------
Tabula Rasa
--------
 

";

            var TheItem = new Logistic.Handlers.Item(ClipBoardTxt, "Inventory", 20, 20);

            TheItem.itemData = POEMods.ItemMods.GetItemModsValuesAndTiersFromCopyPast(ClipBoardTxt);
        }
    }
}
