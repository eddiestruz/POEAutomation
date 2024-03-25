using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using ImageProcessing;
using MouseAndKeyBoardActions;

namespace Logistic
{
    public partial class Handlers
    {
        public class StashHandle
        {
            private static readonly Object locker = new Object();
            public static Color[,] StashDropDownImage = ImageAnalyzer.GetImage(@"StushesDropDownArrow.jpg");

            //public static void OpenCurrencyStashPage()
            //{
            //    StashHandle.OpenStushesListAndScrollUp(StashDropDownImage);
            //    StashHandle.SelectStashMouseClick();
            //    Thread.Sleep(200);
            //}

            public static void SetMouseHoverStashCell(int Row, int Col)
            {
                MouseAndKeyBoardActions.MouseActions.SetCursorPosProtected(config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell, config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell);
            }

            public static void MouseClickOnStashCell(int Row, int Col)
            {
                MouseAndKeyBoardActions.MouseActions.ClickOnPoint(config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell, config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell);
            }

            public static bool CheckIfCellContainItem(Color[,] StushScreen, int Row, int Col)
            {
                Color CenterCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
                Color UperCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + 10, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
                Color DownCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + 36, config.Points.StashRowStart + Col * config.Points.CellSize + config.Points.MidCell];
                Color LeftCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + 10];
                Color RightCellPixel = StushScreen[config.Points.StashColStart + Row * config.Points.CellSize + config.Points.MidCell, config.Points.StashRowStart + Col * config.Points.CellSize + 36];

                if (CenterCellPixel.R <= 10 && CenterCellPixel.G <= 10 && CenterCellPixel.B <= 10 &&
                    UperCellPixel.R <= 10 && UperCellPixel.G <= 10 && UperCellPixel.B <= 10 &&
                    DownCellPixel.R <= 10 && DownCellPixel.G <= 10 && DownCellPixel.B <= 10 &&
                    LeftCellPixel.R <= 10 && LeftCellPixel.G <= 10 && LeftCellPixel.B <= 10 &&
                    RightCellPixel.R <= 10 && RightCellPixel.G <= 10 && RightCellPixel.B <= 10)
                {
                    return false;
                }
                return true;
            }

            public static Item GetDataOfItemInCell(int Row, int Col)
            {
                StashHandle.SetMouseHoverStashCell(Row, Col);
                Thread.Sleep(90);
                SendKeys.SendWait("^(c)");
                Thread.Sleep(90);
                string ClipBoardTxt = Clipboard.GetText();
                Thread.Sleep(70);
                Item TheItem = new Item(ClipBoardTxt, "Stash", Row, Col);

                return TheItem;
            }

            public static void GetItemToInventory(int Row, int Col)
            {
                lock (locker)
                {
                    SetMouseHoverStashCell(Row, Col);
                    KeysPressing.PressCtrlDown();
                    Thread.Sleep(20);
                    MouseClickOnStashCell(Row, Col);
                    KeysPressing.ReleaseCtrlUp();
                }
            }

            public static void GetItemToInventoryTriple(int Row, int Col)
            {
                for (int i = 0; i < 2; i++)
                {
                    GetItemToInventory(Row, Col);
                    Thread.Sleep(70);
                }
                //KeysPressing.ReleaseCtrlUp();
            }

            public static bool[,] GetItemStushPAgeBoolMap()
            {
                Color[,] StushScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                bool[,] StushMap = new bool[12, 12];

                for (int i = 0; i < 12; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        StushMap[i, j] = StashHandle.CheckIfCellContainItem(StushScreen, i, j);
                    }
                }
                return StushMap;
            }

            public static bool GetItemsFromChaosRecepieFromStushPage(StashHandler stashHandler)
            {
                ChaosSet ChaosRecepie = new ChaosSet();

                bool IsGotNeededFromPage = OpenStashAndGeRingsAmuletsBelts(stashHandler ,ChaosRecepie);
                if (IsGotNeededFromPage == true)
                    Inventory.GetItemToStush(2, 0);
                if (IsGotNeededFromPage == true)
                    IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler ,ChaosRecepie, "Helmet");
                if (IsGotNeededFromPage == true)
                    IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler ,ChaosRecepie, "Boots");
                if (IsGotNeededFromPage == true)
                    IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler ,ChaosRecepie, "Gloves");
                if (IsGotNeededFromPage == true)
                    IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler ,ChaosRecepie, "Body");
                if (IsGotNeededFromPage == true)
                    IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler ,ChaosRecepie, "TwoHandedWeapon");
                bool final = ChaosRecepie.CheckIfHaveAll();
                return final;
            }

            private static bool OpenStashAndGeRingsAmuletsBelts(StashHandler stashHandler ,ChaosSet ChaosRecepie)
            {
                stashHandler.OpenStashPage(1);
                bool[,] StushMap = StashHandle.GetItemStushPAgeBoolMap();
                for (int i = 0; i < 12; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (StushMap[i, j])
                        {
                            Item TheItem = StashHandle.GetDataOfItemInCell(i, j);
                            bool IsNeeded = ChaosRecepie.CheckIfTypeIsNeeded(TheItem.ItemType);
                            if (IsNeeded == true)
                            {
                                StashHandle.GetItemToInventoryTriple(i, j);
                                if (ChaosRecepie.CheckIfHaveAllJewleries())
                                    return true;
                            }
                        }
                    }
                }
                return false;
            }

            private static bool OpenStashAndGetWantedType(StashHandler stashHandler ,ChaosSet ChaosRecepie, string WantedType)
            {
                switch (WantedType)
                {
                    case "Helmet":
                        stashHandler.OpenStashPage(2);
                        break;
                    case "Boots":
                        stashHandler.OpenStashPage(3);
                        break;
                    case "Gloves":
                        stashHandler.OpenStashPage(4);
                        break;
                    case "Body":
                        stashHandler.OpenStashPage(5);
                        break;
                    case "TwoHandedWeapon":
                        stashHandler.OpenStashPage(6);

                        break;
                    default:
                        throw new Exception(WantedType + "No Such Type");
                }
                Thread.Sleep(200);
                bool[,] StushMap = StashHandle.GetItemStushPAgeBoolMap();
                for (int i = 0; i < 12; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (StushMap[i, j])
                        {
                            Item TheItem = StashHandle.GetDataOfItemInCell(i, j);
                            bool IsNeeded = ChaosRecepie.CheckIfTypeIsNeeded(TheItem.ItemType);
                            if (IsNeeded == true)
                            {
                                StashHandle.GetItemToInventoryTriple(i, j);
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            //public static void OpenStushesListAndScrollDown(Color[,] StushesDropDownArrow)
            //{
            //    MouseActions.SetCursorPosProtected(700, 700);
            //    Color[,] NewScreenImage2 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //    Point LocationWP = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage2, StushesDropDownArrow, 0.8, 500, 700, 130, 190);
            //    if (LocationWP.X != -1 && LocationWP.Y != -1)
            //        MouseActions.ClickOnPoint(LocationWP.Y + 30, LocationWP.X + 15);

            //    Thread.Sleep(100);
            //    ScrollDownToLastStush();

            //}

            //public static void OpenStushesListAndScrollUp(Color[,] StushesDropDownArrow)
            //{
            //    MouseAndKeyBoardActions.MouseActions.SetCursorPosProtected(700, 700);
            //    Color[,] NewScreenImage2 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //    Point LocationWP = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage2, StushesDropDownArrow, 0.8, 500, 700, 130, 190);
            //    if (LocationWP.X != -1 && LocationWP.Y != -1)
            //        MouseAndKeyBoardActions.MouseActions.ClickOnPoint(LocationWP.Y + 30, LocationWP.X + 15);

            //    Thread.Sleep(100);
            //    ScrollUpToFirstStash();
            //}

            //public static void ScrollUpToFirstStash()
            //{
            //    for (int i = 0; i < 200; i++)
            //    {
            //        SendKeys.SendWait("{UP}");
            //        Thread.Sleep(10);
            //    }
            //}

            //public static void ScrollDownToLastStush()
            //{
            //    for (int i = 0; i < 200; i++)
            //    {
            //        SendKeys.SendWait("{DOWN}");
            //        Thread.Sleep(10);
            //    }
            //}

            //public static void SelectStushMouseClick(int NumberStush)
            //{
            //    int H = 215 + 21 * NumberStush + (21 / 2);
            //    int W = 630;
            //    MouseActions.ClickOnPoint(W, H);
            //}

            //public static void SelectStashMouseClick()
            //{
            //    int H = 155;
            //    int W = 630;
            //    MouseActions.ClickOnPoint(W, H);
            //}

            public class StashMap
            {
                public Item[,] Stash = new Item[12, 12];
                public bool IsStashFull = false;
                public StashMap()
                {
                    for (int i = 0; i < Stash.GetLength(0); i++)
                        for (int j = 0; j < Stash.GetLength(1); j++)
                            Stash[i, j] = new Item();
                }
                public void UpdateStash()
                {
                    Color[,] SnapUpdatedScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

                    int countFreeCells = 0;
                    for (int i = 0; i < 12; i++)
                    {
                        for (int j = 0; j < 12; j++)
                        {
                            Stash[i, j].IsCellContainAnItem = StashHandle.CheckIfCellContainItem(SnapUpdatedScreen, i, j);
                            if (Stash[i, j].IsCellContainAnItem == false)
                                countFreeCells++;
                        }
                    }
                    if (countFreeCells <= 6)
                    {
                        if (Inventory.VerifyStashStillOpen(StashVerification))
                        {
                            ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\StashFull\ZZ-Sold-" + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + ".jpg");
                            IsStashFull = true;
                        }
                    }
                }


            }

            public class ShatshesMaps
            {
                public StashMap[] StashesPages = new StashMap[StashSize];
                public ShatshesMaps()
                {
                    for (int i = 0; i < StashesPages.Length; i++)
                        StashesPages[i] = new StashHandle.StashMap();
                }
            }
        }
    }
}
