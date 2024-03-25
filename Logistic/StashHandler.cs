using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;
using MouseAndKeyBoardActions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Logistic
{
    public class StashHandler
    {
        public StashMap[] StashesPages = new StashMap[26];
        IImageConfigurationResolution config;

        ImageFinder IsStashOpenVerification;
        ImageFinder StashesDropDownArrow;

        int StashIndex = 1;
        public bool IsScannedThisRoundInventory = false;

        public StashHandler(string resolutionName = null)
        {
            config = ConfigurationResolutionFactory.GetInstance(resolutionName);

            IsStashOpenVerification = config.StashVerificationLocation;

            StashesDropDownArrow = config.StashesDropDownArrow;
            for (int i = 0; i < StashesPages.Length; i++)
                StashesPages[i] = new StashMap(config);
        }

        public List<Handlers.Item> OpenWantedStashAndPutItemsToIt(int StashIndexToOpen, List<Handlers.Item> ItemsList, string ItemTypesToPut)
        {
            OpenWantedTab(StashIndexToOpen, ItemTypesToPut);

            if (IsScannedThisRoundInventory == false)
            {
                ItemsList = Handlers.Inventory.GetItemsToStush(ItemTypesToPut);
                IsScannedThisRoundInventory = true;
            }
            else
                ItemsList = Handlers.Inventory.GetItemsToStush(ItemsList, ItemTypesToPut);
            if (!ItemTypesToPut.Equals("Currency"))
                StashesPages[StashIndexToOpen].UpdateStash();

            return ItemsList;
        }

        private void OpenWantedTab(int StashIndex, string ItemTypesToPut)
        {
            if (ItemTypesToPut.Equals("Currency"))
                OpenCurrencyStashPage();
            else
                OpenStashPage(StashIndex);
        }

        public int GetStashIndexAmount()
        {
            return StashIndex;
        }

        public List<Handlers.Item> PutCurrencyToStashAndScanItems()
        {
            IsScannedThisRoundInventory = false;
            List<Handlers.Item> ItemsList = new List<Handlers.Item>();
            ItemsList = OpenWantedStashAndPutItemsToIt(0, ItemsList, "Currency");
            while (StashesPages[StashIndex].IsStashFull == true)
                StashIndex++;
            return ItemsList;
        }

        public void OpenStashPage(int StashIndex)
        {
            OpenStushesListAndScrollDown(StashesDropDownArrow.ImgMatrix);
            SelectStushMouseClick(StashIndex);
            Thread.Sleep(100);

            int counter = 0;
            //while (StashTabLoading.CheckIfImageAppear() && counter < 10)
            //{
            Thread.Sleep(1000);
            counter++;
            //}
        }

        public void OpenCurrencyStashPage()
        {
            OpenStushesListAndScrollUp(StashesDropDownArrow.ImgMatrix);
            SelectStashMouseClick();
            //Thread.Sleep(100);

            int counter = 0;
            //while (StashTabLoading.CheckIfImageAppear() && counter < 10)
            //{
            Thread.Sleep(1000);
            counter++;
            //}
        }

        private void SelectStashMouseClick()
        {
            MouseActions.ClickOnPoint(config.Points.FirstStashOnSideBar);
        }

        public void SelectStushMouseClick(int NumberStush)
        {
            int height = config.Points.StashOnSideBarHeight;

            int H = 215 + height * NumberStush + (height / 2);
            int W = config.Points.StashOnSideBarW;
            MouseActions.ClickOnPoint(W, H);
        }

        public void OpenStushesListAndScrollUp(Color[,] StushesDropDownArrow)
        {
            MouseAndKeyBoardActions.MouseActions.SetCursorPosProtected(700, 700);
            Color[,] NewScreenImage2 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point LocationWP = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage2, StushesDropDownArrow, 0.8, 500, 700, 130, 190);
            if (LocationWP.X != -1 && LocationWP.Y != -1)
            {
                //MouseAndKeyBoardActions.MouseActions.ClickOnPoint(LocationWP.Y + 30, LocationWP.X + 15);
                MouseAndKeyBoardActions.MouseActions.SetCursorPosProtected(LocationWP.Y + 90, LocationWP.X + 15);
            }
            Thread.Sleep(100);
            ScrollUpToFirstStash();
        }

        public void OpenStushesListAndScrollDown(Color[,] StushesDropDownArrow)
        {
            //MouseActions.SetCursorPosProtected(700, 700);
            //Color[,] NewScreenImage2 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //Point dropDownArrowLocation = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage2, StushesDropDownArrow, 0.8, 500, 700, 130, 190);
            //if (dropDownArrowLocation.X != -1 && dropDownArrowLocation.Y != -1)
            //{
            //    //MouseActions.ClickOnPoint(LocationWP.Y + 15, LocationWP.X + 15);
            //    MouseAndKeyBoardActions.MouseActions.SetCursorPos(dropDownArrowLocation.Y + 90, dropDownArrowLocation.X + 15);
            //}
            //Thread.Sleep(100);

            ScrollDownToLastStush();
        }

        public void ScrollDownToLastStush()
        {
            
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashButtomScrollBar);
            Thread.Sleep(100);
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashButtomScrollBar);
            Thread.Sleep(100);
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashButtomScrollBar);
            Thread.Sleep(100);
        }

        public void ScrollUpToFirstStash()
        {
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashTopScrollBar);
            Thread.Sleep(100);
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashTopScrollBar);
            Thread.Sleep(100);
            //for (int i = 0; i < 200; i++)
            //{
            //    SendKeys.SendWait("{UP}");
            //    Thread.Sleep(10);
            //}
        }

        public bool OpenStash(Color[,] StashImg, Color[,] StashOpenedVerification)
        {
            return OpenStash(StashImg, StashOpenedVerification, 250, 400, 500, 900);
        }

        public bool OpenStash(Color[,] StashImg, Color[,] StashOpenedVerification, int HStart, int HEnd, int WStart, int WEnd)
        {
            Color[,] NewScreenImage11 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool IsOK = false;
            bool IsOKReal = false;
            int counter = 0;

            //ImageAnalyzer.SaveImage(@"C:\Users\Eddie\Desktop\temp\ttt.jpg",NewScreenImage11);

            Point StashLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage11, StashImg, 0.9, HStart, HEnd, WStart, WEnd);
            if (StashLocation.X != -1 && StashLocation.Y != -1)
            {
                //Thread.Sleep(10000);
                MouseActions.ClickOnPoint(StashLocation);
                MouseActions.SetCursorPosProtected(700, 700);
                //Thread.Sleep(10000);

                while (IsOK != true)
                {
                    Thread.Sleep(500);
                    NewScreenImage11 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    StashLocation = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage11, StashOpenedVerification, 170, 400, 0, 120);
                    if (StashLocation.X != -1 && StashLocation.Y != -1)
                    {
                        IsOK = true;
                        IsOKReal = true;
                    }
                    counter++;
                    if (counter > 5)
                    {
                        IsOK = true;
                        IsOKReal = false;
                        Console.WriteLine(DateTime.Now + " | issues find stash, count higher than 5");
                        File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues find stash, count higher than 5 " + Environment.NewLine);
                    }
                }
            }
            Thread.Sleep(100);
            return IsOKReal;
        }

        public Handlers.Item CopyItem()
        {
            return TryGetDataOfItemInCell();
        }

        public static Handlers.Item TryGetDataOfItemInCell()
        {
            int counter = 0;
            bool isItemGetTheData = false;
            while (!isItemGetTheData && counter < 10)
            {
                try
                {
                    Thread.Sleep(90);
                    KeysPressing.SendKeys("^(c)");
                    Thread.Sleep(90);
                    string ClipBoardTxt = Clipboard.GetText();
                    Thread.Sleep(70);

                    Handlers.Item TheItem = new Handlers.Item(ClipBoardTxt);

                    isItemGetTheData = true;
                    return TheItem;
                }
                catch (Exception)
                {
                    counter++;
                    Thread.Sleep(90);
                    if (counter > 9)
                    {
                    }
                }
            }

            throw new Exception("Cant get items data");
        }

        public void SetMouseHoverStashCell(int Row, int Col)
        {
            MouseAndKeyBoardActions.MouseActions.SetCursorPosProtected(config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell, config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell);
        }

        public void MouseClickOnStashCell(int Row, int Col)
        {
            //MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell, config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell);
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell, 141 + Row * config.Points.CellSize + config.Points.MidCell);
        }

        public void SetMouseHoverInventoryCell(int Row, int Col)
        {
            MouseActions.SetCursorPosProtected(1089 + Col * config.Points.CellSize + config.Points.MidCell, 562 + Row * config.Points.CellSize + config.Points.MidCell);
        }

        public void MouseClickOnInventoryCell(int Row, int Col)
        {
            MouseActions.ClickOnPoint(1089 + Col * config.Points.CellSize + config.Points.MidCell, 562 + Row * config.Points.CellSize + config.Points.MidCell);
        }

        public void GetItemFromStashToInventory(int StashRowNum, int StashColNum, Point InventorySetPoint)
        {
            MouseClickOnStashCell(StashRowNum, StashColNum);
            Thread.Sleep(200);
            MouseAndKeyBoardActions.MouseActions.ClickOnPoint(InventorySetPoint);
            //bool isContainAnItem = stashHander.CheckIfCellContainItem(StushScreen, dataFromClientLine.itemLocation.Y, dataFromClientLine.itemLocation.X);
        }

        public bool CheckIfCellContainItem(Color[,] StushScreen, int Row, int Col)
        {
            Color CenterCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
            Color UperCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + 10, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
            Color DownCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + 36, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
            Color LeftCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + 10];
            Color RightCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + 36];

            if (CenterCellPixel.R <= 15 && CenterCellPixel.G <= 15 && CenterCellPixel.B <= 15 &&
                UperCellPixel.R <= 15 && UperCellPixel.G <= 15 && UperCellPixel.B <= 15 &&
                DownCellPixel.R <= 15 && DownCellPixel.G <= 15 && DownCellPixel.B <= 15 &&
                LeftCellPixel.R <= 15 && LeftCellPixel.G <= 15 && LeftCellPixel.B <= 15 &&
                RightCellPixel.R <= 15 && RightCellPixel.G <= 15 && RightCellPixel.B <= 15)
            {
                return false;
            }
            return true;
        }

        public bool CheckIfStashOpen()
        {
            return IsStashOpenVerification.CheckIfImageAppear();
        }


        //public int PutItemsToStash()
        //{
        //    List<Handlers.Item> ItemsList = PutCurrencyToStashAndScanItems();

        //    //goldrimItemsSetter.
        //    //foreach (var item in ItemsList)
        //    //{
        //    //    if (item.ItemFullName.ToLower().Contains("goldrim"))
        //    //    {
        //    //        goldrimItemsSetter.add();
        //    //    }
        //    //}

        //    ItemsList = OpenWantedStashAndPutItemsToIt(StashIndex, ItemsList, "All");

        //    return GetStashIndexAmount();
        //}

        //public bool[,] GetItemStushPAgeBoolMap()
        //{
        //    Color[,] StushScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
        //    bool[,] StushMap = new bool[12, 12];
        //    for (int i = 0; i < 12; i++)
        //    {
        //        for (int j = 0; j < 12; j++)
        //        {
        //            StushMap[i, j] = CheckIfCellContainItem(StushScreen, i, j);
        //        }
        //    }
        //    return StushMap;
        //}
    }
}
