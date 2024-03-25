using ImageProcessing.ImagesConfig.Abstactrion;
using MouseAndKeyBoardActions;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace POEAutomation.AIImplementation
{
    public class PoeProccessHandler
    {
        public IImageConfigurationResolution ImageConfiguration;

        const string PathOfExileProccessName = "PathOfExile";

        public PoeProccessHandler(IImageConfigurationResolution imageConfiguration)
        {
            this.ImageConfiguration = imageConfiguration;
        }

        public bool ReStartGameLoginAndStartNewInstanceUntilWorks()
        {
            bool IsAllGood = false;
            int counter = 0;
            while (IsAllGood != true)
            {
                IsAllGood = ReStartGameLoginAndStartNewInstance();
                if (IsAllGood == true)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Game Restarted! All Good!" + Environment.NewLine);
                    return true;
                }
                if (counter > 3)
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

        public bool ReStartGameLoginAndStartNewInstance()
        {
            bool IsOk = ReStartPathOfExileGame();
            LoginAndStartPlay();

            return IsOk;
        }

        public bool ReStartPathOfExileGame()
        {
            Program.IsProgWorking = false;
            bool IsGameOn = CheckifGameOn();
            if (IsGameOn == true)
                ClosePathOfExileGame();
            StartPathOfExileGame();

            Thread.Sleep(3000);
            Program.IsProgWorking = true;
            MouseActions.ClickOnPoint(40, 10);
            Program.IsProgWorking = false;

            bool IsGameLoadedSuccessfully = ImageConfiguration.PathOfExileWindowGrayTitleLocation.CheckIfImageAppear() || ImageConfiguration.PathOfExileWindowGrayTitleLocation.CheckIfImageAppear();
            if (IsGameLoadedSuccessfully != true)
            {
                Thread.Sleep(2000);

                KeysPressing.SendKeys("%({ENTER})");

                KeysPressing.ReleaseAltUp();
                Thread.Sleep(5000);
            }

            KeysPressing.PressWindowUpKeys();
            Thread.Sleep(3000);

            IsGameLoadedSuccessfully = ImageConfiguration.PathOfExileWindowGrayTitleLocation.CheckIfImageAppear() || ImageConfiguration.PathOfExileWindowGrayTitleLocation.CheckIfImageAppear();

            Program.IsProgWorking = true;
            return IsGameLoadedSuccessfully;
        }

        public void StartPathOfExileGame()
        {
            Process myProcess = new Process();
            myProcess.StartInfo.FileName = $@"C:\Program Files (x86)\Grinding Gear Games\Path of Exile\{PathOfExileProccessName}.exe";
            myProcess.StartInfo.WorkingDirectory = Path.GetDirectoryName(myProcess.StartInfo.FileName);
            myProcess.StartInfo.Verb = "runas";
            myProcess.StartInfo.Arguments = "";
            myProcess.StartInfo.UseShellExecute = false;
            myProcess.StartInfo.UserName = Environment.UserName;
            myProcess.StartInfo.Password = Program.ToSecureString("wwhite");
            myProcess.StartInfo.WindowStyle = ProcessWindowStyle.Maximized;
            myProcess.Start();
        }

        public void ClosePathOfExileGame()
        {
            foreach (var process in Process.GetProcessesByName(PathOfExileProccessName))
            {
                process.Kill();
            }
        }

        public void LoginAndStartPlay()
        {
            MouseActions.ClickOnPoint(550, 550);
            Thread.Sleep(5000);

            KeysPressing.SendKeys("{Enter}");
            Thread.Sleep(5000);
            KeysPressing.SendKeys("{Enter}");

            Thread.Sleep(15000);
        }

        public bool CheckifGameOn()
        {
            Process[] pname = Process.GetProcessesByName(PathOfExileProccessName);
            if (pname.Length == 0)
                return false;
            return true;
        }

        //public bool WaitLaunchBtnIfUpdateWindowAppearAndClickIt()
        //{
        //    if (CheckIfUpdateWindowExist() == true)
        //    {
        //        bool IsBtnAppeared = WaitUntilLaunchBtnWillAppear();
        //        Point LaunchPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen()), imag.UpdateWindowLaunch, 1, 630, 680, 1070, 1200);
        //        Thread.Sleep(1000);
        //        Program.IsProgWorking = true;
        //        MouseActions.ClickOnPoint(LaunchPoint, 10);
        //        Program.IsProgWorking = false;
        //        return IsBtnAppeared;
        //    }
        //    return true;
        //}

        //public static bool CheckIfUpdateWindowExist()
        //{
        //    Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
        //    var UpdateWindowPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, Program.UpdateWindowLanguage, 1, 330, 370, 510, 580);
        //    if (UpdateWindowPoint.X == -1 && UpdateWindowPoint.Y == -1)
        //        return true;
        //    return false;
        //}
    }
}
