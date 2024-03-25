using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MouseAndKeyBoardActions;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Security;
using System.Drawing;
using ImageProcessing;
using WinProcessProvider;
using ImageProcessing.ImagesConfig;

namespace Logistic
{
    public class PoeActions
    {
        //public static Color[,] ChatOpenImg = ImageAnalyzer.GetImage(Environment.CurrentDirectory + @"\Data\Images\ChatOpen.jpg");
        //public static ImageFinder ChatWindowOpen = new ImageFinder(ChatOpenImg, 0, 800, 400, 460);

        private static ImageFinder m_ChatWindowOpen;

        public static ImageFinder ChatWindowOpen
        {
            get
            {
                if (m_ChatWindowOpen == null)
                {
                    var config = ConfigurationResolutionFactory.GetInstance();
                    m_ChatWindowOpen = config.ChatWindowOpen;
                }
                return m_ChatWindowOpen;
            }
        }

        public static WinProcess winProcess = new WinProcess();

        private const string ProcessName = "PathOfExile";
        private const string ProcessName64 = "PathOfExile_x64";

        public static void GoToHideOut()
        {
            CloseChatIfOpen();
            GoToHideOut("");
        }

        public static void GoToDelve()
        {
            CloseChatIfOpen();
            GoToDelve("");
        }

        private static void GoToDelve(string CharName)
        {
                CloseChatIfOpen();
                KeysPressing.SendKeys("{Enter}");
                Thread.Sleep(50);
               
                KeysPressing.SendMessageUsingClipBoard("/delve " + CharName);
                Thread.Sleep(50);
                KeysPressing.SendKeys("{Enter}");
        }

        public static void InviteCharToParty(string CharName)
        {
            CloseChatIfOpen();

            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(50);

            KeysPressing.SendMessageUsingClipBoard("/invite " + CharName);

            Thread.Sleep(50);
            KeysPressing.SendKeys("{Enter}");
        }
        public static void KickCharFromParty(string CharName)
        {
            CloseChatIfOpen();

            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(50);
            //KeysPressing.SendKeys("/kick " + CharName);
            KeysPressing.SendMessageUsingClipBoard("/kick " + CharName);
            Thread.Sleep(50);
            KeysPressing.SendKeys("{Enter}");
        }

        public static void GoToHideOut(string CharName)
        {
            CloseChatIfOpen();
            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(50);
            //KeysPressing.SendKeys("/hideout " + CharName);
            KeysPressing.SendMessageUsingClipBoard("/hideout " + CharName);
            Thread.Sleep(50);
            KeysPressing.SendKeys("{Enter}");
        }

        public static void TradeWith(string CharName)
        {
            CloseChatIfOpen();
            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(50);
            //KeysPressing.SendKeys("/tradewith " + CharName);
            KeysPressing.SendMessageUsingClipBoard("/tradewith " + CharName);
            Thread.Sleep(50);
            KeysPressing.SendKeys("{Enter}");
        }
        public static void PmMessageOnChat(string message)
        {
            CloseChatIfOpen();
            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(50);

            KeysPressing.SendMessageUsingClipBoard(message);
            Thread.Sleep(50);
            KeysPressing.SendKeys("{Enter}");
        }

        public static bool ReStartGameLoginAndGoToHideOutAndOpenTheStashUntilItWorks()
        {
            bool IsAllGood = false;
            int counter = 0;
            while (IsAllGood != true)
            {

                IsAllGood = ReStartGameLoginAndGoToHideOutAndOpenTheStash();
                if (IsAllGood == true)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Game Restarted! All Good!" + Environment.NewLine);
                    return true;
                }
                if (counter > 4)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Failed To Restart the Game Several Times" + Environment.NewLine);
                    Console.ReadKey();
                }
                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Fail to Restart! Will Try again in 20min" + Environment.NewLine);
                Thread.Sleep(1000 * 60 * 20);
                counter++;
            }
            return false;
        }

        private static bool ReStartGameLoginAndGoToHideOutAndOpenTheStash()
        {
            bool IsOk = ReStartPathOfExileGame();
            if (IsOk)
            {
                LoginAndStartPlay();
                GoToHideOut();
                Thread.Sleep(3000);
            }
            return IsOk;
        }

        private static bool ReStartPathOfExileGame()
        {
            Color[,] PathOfExileWindowTitle = ImageAnalyzer.GetImage(Environment.CurrentDirectory + @"\Data\Images\PathOfExileWindowTitle.jpg");
            Color[,] PathOfExileWindowGrayTitle = ImageAnalyzer.GetImage(Environment.CurrentDirectory + @"\Data\Images\PathOfExileWindowGrayTitle.jpg");

            //MainProg.IsProgWorking = false;
            bool IsGameOn = CheckifGameOn();
            if (IsGameOn == true)
                ClosePathOfExileGame();
            StartPathOfExileGame();

            Thread.Sleep(3000);
            //Program.IsProgWorking = true;
            SetFocusOnPOE();
            //Program.IsProgWorking = false;

            bool IsGameLoadedSuccessfully = WaitUntilImgAppear(PathOfExileWindowTitle, 7000, 100, 1, 0, 30, 0, 100);
            if (IsGameLoadedSuccessfully == false)
            {
                bool IsGameLoadedSuccessfully2 = WaitUntilImgAppear(PathOfExileWindowGrayTitle, 1000, 100, 1, 0, 30, 0, 100);
            }
            Thread.Sleep(3000);

            // Program.IsProgWorking = true;
            return IsGameLoadedSuccessfully;
        }

        public static void SetFocusOnPOE()
        {
            MouseActions.ClickOnPoint(160, 10);
        }

        private static void LoginAndStartPlay()
        {
            MouseActions.ClickOnPoint(550, 550);
            Thread.Sleep(5000);
            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(5000);
            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(25000);
        }

        private static bool CheckifGameOn()
        {
            return winProcess.CheckifRunning(ProcessName);
        }

        private static void ClosePathOfExileGame()
        {
            winProcess.KillProcess(ProcessName64);
            winProcess.KillProcess(ProcessName);
        }

        public static void StartPathOfExileGame()
        {
            string fileName = $@"C:\Program Files (x86)\Grinding Gear Games\Path of Exile\{ProcessName}";
            winProcess.StartNewProcess(fileName, ProcessWindowStyle.Maximized, true);
        }

        private static bool WaitUntilImgAppear(Color[,] Image, int WaitTimeBeforeFailInMiliSec, int SleepInMiliSec, double WantedMatch, int Hstart, int Hend, int Wstart, int Wend)
        {
            int counter = 0;
            Point WindowTitlePoint = new Point(-1, -1);
            while (WindowTitlePoint.X == -1 && WindowTitlePoint.Y == -1)
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                WindowTitlePoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, Image, WantedMatch, Hstart, Hend, Wstart, Wend);
                if (WindowTitlePoint.X != -1 && WindowTitlePoint.Y != -1)
                    return true;
                Thread.Sleep(SleepInMiliSec);
                counter++;
                if (counter > WaitTimeBeforeFailInMiliSec / SleepInMiliSec)
                    break;
            }
            return false;
        }

        private static void CloseChatIfOpen()
        {
            bool isChatOpen = ChatWindowOpen.CheckIfImageAppear();
            if (isChatOpen)
            {
                KeysPressing.SendKeys("{Enter}");
                Thread.Sleep(100);
            }
        }
    }
}
