using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;
using MouseAndKeyBoardActions;

namespace Logistic
{
    public partial class Handlers
    {
        public class Inventory
        {
            private static readonly Object locker = new Object();

            private static int HS = config.ImageBorders.TradeWindowAcceptBtnBorders.HieghtStart;
            private static int HE = config.ImageBorders.TradeWindowAcceptBtnBorders.HieghtEnd;
            private static int WS = config.ImageBorders.TradeWindowAcceptBtnBorders.WidthStart;
            private static int WE = config.ImageBorders.TradeWindowAcceptBtnBorders.WidthEnd;

            public static bool IsScannedThisRoundInventory = false;

            static IImageConfigurationResolution m_config;
            private static IImageConfigurationResolution Config
            {
                get
                {
                    if (m_config == null)
                        m_config = ConfigurationResolutionFactory.GetInstance();

                    return m_config;
                }
            }

            public static void OpenInventory()
            {
                SendKeys.SendWait(" ");
                Thread.Sleep(200);
            }

            public static void CloseInventory()
            {
                SendKeys.SendWait("{Esc}");
                Thread.Sleep(100);
            }

            public static void SetMouseHoverInventoryCell(int Row, int Col)
            {
                MouseActions.SetCursorPosProtected(Config.Points.InventoryColStart + Col * Config.Points.CellSize + Config.Points.MidCell, Config.Points.InventoryRowStart + Row * Config.Points.CellSize + Config.Points.MidCell);
            }

            public static void MouseClickOnInventoryCell(int Row, int Col)
            {
                MouseActions.ClickOnPoint(Config.Points.InventoryColStart + Col * Config.Points.CellSize + Config.Points.MidCell, Config.Points.InventoryRowStart + Row * Config.Points.CellSize + Config.Points.MidCell);
            }

            public static void MouseRightClickOnInventoryCell(int Row, int Col)
            {
                MouseActions.RightClickOnPoint(Config.Points.InventoryColStart + Col * Config.Points.CellSize + Config.Points.MidCell, Config.Points.InventoryRowStart + Row * Config.Points.CellSize + Config.Points.MidCell);
            }

            public static bool CheckIfCellContainItem(Color[,] InventoryScreen, int Row, int Col)
            {
                int rowBaseLen = Config.Points.InventoryRowStart + Row * Config.Points.CellSize;
                int colBaseLen = Config.Points.InventoryColStart + Col * Config.Points.CellSize;

                if (InventoryScreen.GetLength(0) <= rowBaseLen + 36)
                    return false;
                if (InventoryScreen.GetLength(1) <= colBaseLen + 36)
                    return false;

                Color CenterCellPixel = InventoryScreen[rowBaseLen + Config.Points.MidCell, colBaseLen + Config.Points.MidCell];
                Color UperCellPixel = InventoryScreen[rowBaseLen + 10, colBaseLen + Config.Points.MidCell];
                Color DownCellPixel = InventoryScreen[rowBaseLen + 36, colBaseLen + Config.Points.MidCell];
                Color LeftCellPixel = InventoryScreen[rowBaseLen + Config.Points.MidCell, colBaseLen + 10];
                Color RightCellPixel = InventoryScreen[rowBaseLen + Config.Points.MidCell, colBaseLen + 36];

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

            public static bool CheckIfCellContainItem(Color[,] InventoryScreen, Point LocationPoint)
            {
                Color CenterCellPixel = InventoryScreen[LocationPoint.X, LocationPoint.Y];
                Color UperCellPixel = InventoryScreen[LocationPoint.X - 13, LocationPoint.Y];
                Color DownCellPixel = InventoryScreen[LocationPoint.X + 13, LocationPoint.Y];
                Color LeftCellPixel = InventoryScreen[LocationPoint.X, LocationPoint.Y - 13];
                Color RightCellPixel = InventoryScreen[LocationPoint.X, LocationPoint.Y + 13];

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

            public static bool[,] GetItemInventoryBoolMap()
            {
                Color[,] StushScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                return GetItemInventoryBoolMap(StushScreen);
            }

            public static bool[,] GetItemInventoryBoolMap(Color[,] StushScreen)
            {
                bool[,] StushMap = new bool[5, 12];
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        //i==0 && j==0 Portals i==1 && j==0 Wisdoms 
                        if (!(i == 0 && j == 0) && !(i == 1 && j == 0))
                            StushMap[i, j] = Inventory.CheckIfCellContainItem(StushScreen, i, j);
                    }
                }
                return StushMap;
            }

            public static List<Point> GetInventoryEmptyCell(Color[,] screen, int NumOfCells)
            {
                int EmptyCellsFound = 0;
                List<Point> Points = new List<Point>();
                for (int j = 0; j < 12; j++)
                    for (int i = 0; i < 5; i++)
                        if (!Inventory.CheckIfCellContainItem(screen, i, j))
                        {
                            Points.Add(new Point(i * Config.Points.CellSize + Config.Points.InventoryRowStart + Config.Points.MidCell, j * Config.Points.CellSize + Config.Points.InventoryColStart + Config.Points.MidCell));
                            EmptyCellsFound++;
                            if (EmptyCellsFound >= NumOfCells)
                                return Points;
                        }
                return Points;
            }

            public static Point GetAnEmptySpaceForSix(Color[,] screen)
            {
                bool[,] inventoryMap = GetItemInventoryBoolMap(screen);
                for (int j = 0; j < 12; j++)
                    for (int i = 0; i < 5; i++)
                        if (CheckIfEmptySpaceForSix(inventoryMap, i, j))
                            return new Point(i * Config.Points.CellSize + Config.Points.InventoryRowStart + Config.Points.MidCell, j * Config.Points.CellSize + Config.Points.InventoryColStart + Config.Points.MidCell);
                return new Point(-1, -1);
            }

            private static bool CheckIfEmptySpaceForSix(bool[,] inventoryMap, int Rowi, int Colj)
            {
                if (Rowi - 2 >= 0 && Rowi + 1 < 5 && Colj + 1 < 12)
                {
                    if (!inventoryMap[Rowi, Colj] && !inventoryMap[Rowi - 1, Colj] && !inventoryMap[Rowi + 1, Colj] && //!inventoryMap[Rowi - 2, Colj] &&
                        !inventoryMap[Rowi, Colj + 1] && !inventoryMap[Rowi - 1, Colj + 1] && !inventoryMap[Rowi + 1, Colj + 1] /*&& !inventoryMap[Rowi - 2, Colj + 1])*/ )
                    {
                        return true;
                    }
                }
                return false;
            }

            public static int CountHowManyInventoryNoneEmptyCells(bool[,] Map)
            {
                int CountNoneEmptyCells = 0;
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 12; j++)
                        if (Map[i, j] == true && (!(i == 0 && j == 0) && !(i == 1 && j == 0)))
                            CountNoneEmptyCells++;
                return CountNoneEmptyCells;
            }

            public static int OpenGetAMountOfItemsInInventoryAndClose()
            {
                IsPickItemBlocked = true;
                Thread.Sleep(100);
                OpenInventory();
                Thread.Sleep(200);
                int ItemsCount = CountHowManyInventoryNoneEmptyCells(GetItemInventoryBoolMap());
                CloseInventory();
                IsPickItemBlocked = false;
                return ItemsCount;
            }

            public static List<Item> OpenWantedStashAndPutItemsThatFitToItIfFullSetOnIndex2(StashHandler stashHandler, int StashIndex, int StashIndex2, List<Item> ItemsList, string ItemTypesToPut, Color[,] IsStashOpenVerification)
            {
                if (StashPages.StashesPages[9].IsStashFull == false)
                    ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, StashIndex, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);
                else
                    ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, StashIndex2, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);
                return ItemsList;
            }

            public static List<Item> OpenWantedStashAndPutItemsThatFitToIt(StashHandler stashHandler, int StashIndex, List<Item> ItemsList, string ItemTypesToPut, Color[,] IsStashOpenVerification)
            {
                //Thread.Sleep(3000);
                List<Item> FinalItemsList = new List<Item>();
                List<Item> WantedItemsList = new List<Item>();

                foreach (var item in ItemsList)
                {

                    if (!(item.CellRow == 0 && item.CellCol == 0) && !(item.CellRow == 1 && item.CellCol == 0) && (StashPages.StashesPages[StashIndex].IsStashFull != true
                        && (item.IsIdentified == false || ItemTypesToPut.Contains("Gavel") || ItemTypesToPut.Contains("Ring-Amulet-Belt"))
                        && item.Rarity != "Unique"
                        && ((ItemTypesToPut.Contains(item.ItemType) || (ItemTypesToPut.Contains("Bool:IsTwoHanded")) && item.IsTwoHanded == true) && (item.Rarity.Contains("Rare") || ItemTypesToPut.Contains("Gavel") || ItemTypesToPut.Contains("Ring-Amulet-Belt")))))
                        WantedItemsList.Add(item);
                    else if (!(item.CellRow == 0 && item.CellCol == 0) && !(item.CellRow == 1 && item.CellCol == 0) && (StashPages.StashesPages[StashIndex].IsStashFull != true
                        && (ItemTypesToPut == "Currency" || (ItemTypesToPut.Contains("Divination") && item.Rarity.Contains("Divination")) || (ItemTypesToPut.Contains("Gem") && item.Rarity.Contains("Gem")) || (ItemTypesToPut == "Unique" && item.Rarity.Contains("Unique"))
                        || (ItemTypesToPut.Contains("Jewel") && item.ItemType.Contains("Jewel"))
                        || ItemTypesToPut.Contains(item.ItemType) && "Midnight-Noon-Dawn-Dusk-Key".Contains(item.ItemType))))
                        WantedItemsList.Add(item);
                    else
                        FinalItemsList.Add(item);
                }
                OpenWantedStashAndPutItemsToIt(stashHandler, StashIndex, WantedItemsList, ItemTypesToPut);

                return FinalItemsList;
            }

            public static List<Item> OpenWantedStashAndPutItemsToIt(StashHandler stashHandler, int StashIndex, List<Item> ItemsList, string ItemTypesToPut)
            {
                if (IsProgWorking)
                {
                    if (StashIndex == 0 || StashPages.StashesPages[StashIndex].IsStashFull != true)
                    {
                        bool IsOpenStashNeeded = CheckIfItemsOfaTypeExist(ItemsList, ItemTypesToPut);
                        if (IsOpenStashNeeded == true)
                        {
                            //Thread.Sleep(5000);
                            stashHandler.OpenStashPage(StashIndex);
                            if (IsScannedThisRoundInventory == false)
                            {
                                ItemsList = Inventory.GetItemsToStush(ItemTypesToPut);
                                IsScannedThisRoundInventory = true;
                            }
                            else
                                ItemsList = Inventory.GetItemsToStush(ItemsList, ItemTypesToPut);
                            Color[,] SnapUpdatedScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                            if (CheckStashLoadedCorrectly(SnapUpdatedScreen) == true)
                                StashPages.StashesPages[StashIndex].UpdateStash();
                        }
                    }
                }
                return ItemsList;
            }

            public static bool CheckStashLoadedCorrectly(Color[,] SnapUpdatedScreen)
            {
                return !ImageAnalyzer.FindStashLoadingScreenMatchPercent(SnapUpdatedScreen, StashTabLoadingImage);
            }

            public static List<Item> EmptyInventoryItemsToStushes(StashHandler stashHandler, Color[,] IsStashOpenVerification)
            {
                List<Item> ItemsList = new List<Item>();
                IsScannedThisRoundInventory = false;

                if (VerifyStashStillOpen(IsStashOpenVerification))
                    ItemsList = OpenWantedStashAndPutItemsToIt(stashHandler, 0, ItemsList, "Currency");
                else
                    return ItemsList;

                IsScannedThisRoundInventory = true;
                ItemsList = Item.MinimizeITemsList(ItemsList);

                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 1, ItemsList, "Ring-Amulet-Belt", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 2, ItemsList, "Helmet", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 3, ItemsList, "Boots", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 4, ItemsList, "Gloves", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 5, ItemsList, "Body", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 6, ItemsList, "Bool:IsTwoHanded", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 7, ItemsList, "Divination-Gem-Jewel-Midnight-Noon-Dawn-Dusk-Key", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToIt(stashHandler, 8, ItemsList, "Unique", IsStashOpenVerification);
                ItemsList = OpenWantedStashAndPutItemsThatFitToItIfFullSetOnIndex2(stashHandler, 9, 10, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);

                return ItemsList;
            }

            public static bool IdentifyItems(List<Item> ItemList)
            {
                foreach (var Item in ItemList)
                    if (Item.IsIdentified == false)
                        IdentifyItem(Item.CellRow, Item.CellCol);
                return true;
            }

            public static bool IdentifyItem(int Row, int Col)
            {
                Inventory.MouseRightClickOnInventoryCell(1, 0);
                Thread.Sleep(50);
                Inventory.MouseClickOnInventoryCell(Row, Col);
                Thread.Sleep(50);
                return true;
            }

            public static bool SellItems(List<Item> ItemList)
            {
                foreach (var Item in ItemList)
                    SellItem(Item.CellRow, Item.CellCol);
                Thread.Sleep(100);
                return ClickOnAcceptBtnUntilWorks();
            }

            public static bool SellItem(int Row, int Col)
            {
                lock (locker)
                {
                    SetMouseHoverInventoryCell(Row, Col);
                    KeysPressing.PressCtrlDown();
                    MouseClickOnInventoryCell(Row, Col);
                    Thread.Sleep(20);
                    MouseClickOnInventoryCell(Row, Col);
                    KeysPressing.ReleaseCtrlUp();
                }
                return true;
            }

            public static bool ClickOnAcceptBtnUntilWorks()
            {
                ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\SellsToVendor\ZZ-Sold-" + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + ".jpg");

                bool IsBtnExist = CheckIfAcceptBtnExist();
                int tries = 0;
                while (IsBtnExist == true && tries < 10)
                {
                    bool IsBtnPress = ClickOnAcceptBtn();
                    Thread.Sleep(100);
                    IsBtnExist = CheckIfAcceptBtnExist();
                    tries++;
                }
                if (tries >= 9)
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues with accept btn, count higher than 9 " + Environment.NewLine);

                return IsBtnExist;
            }

            public static bool ClickOnAcceptBtn()
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                //TradeWindowAcceptBtnBorders

                Point AcceptBtnLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, AcceptBtn, 0.95, WS, WE, HS, HE);
                if (AcceptBtnLocation.X == -1 && AcceptBtnLocation.Y == -1)
                    return false;
                MouseActions.DoubleClickOnPoint(AcceptBtnLocation, 50, 20);
                MouseActions.SetCursorPosProtected(950, 500);
                return true;
            }

            public static bool WaitUntilAcceptBtnAppears()
            {
                bool IsLoaded = false;
                int tries = 0;
                while (IsLoaded != true)
                {
                    Thread.Sleep(100);

                    IsLoaded = Inventory.CheckIfAcceptBtnExist();
                    tries++;
                    if (tries > 20)
                        return false;
                }
                return true;
            }

            public static bool CheckIfAcceptBtnExist()
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Point AcceptBtnLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, AcceptBtn, 0.95, WS, WE, HS, HE);

                if (AcceptBtnLocation.X != -1 && AcceptBtnLocation.Y != -1)
                    return true;
                return false;
            }

            public static bool VerifyStashStillOpen(Color[,] IsStashOpenVerification)
            {
                MouseActions.SetCursorPosProtected(600, 550);
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                int HS = config.ImageBorders.StashImgBorders.HieghtStart;
                int HE = config.ImageBorders.StashImgBorders.HieghtEnd;
                int WS = config.ImageBorders.StashImgBorders.WidthStart;
                int WE = config.ImageBorders.StashImgBorders.WidthEnd;

                Point StushLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, IsStashOpenVerification, 0.9, WS, WE, HS, HE);
                if (StushLocation.X == -1 && StushLocation.Y == -1)
                    return false;
                return true;
            }

            public static bool CheckIfItemsOfaTypeExist(List<Item> ItemsList, object TypeToMoveObj)
            {

                if (TypeToMoveObj is string)
                {
                    string TypeToMove = (string)TypeToMoveObj;

                    if (TypeToMove == "All" || TypeToMove == "Currency" || TypeToMove.Contains("Gavel-") || TypeToMove.Contains("Ring-Amulet"))
                        return true;
                    foreach (var TheItem in ItemsList)
                        if (TypeToMove.Contains(TheItem.Rarity)
                            || (TypeToMove.Contains(TheItem.ItemType) && (TypeToMove.Contains("Currency") || TheItem.Rarity.Contains("Divination"))
                            || (TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false)
                            || (TypeToMove == "Bool:IsTwoHanded" && TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false && TheItem.IsTwoHanded == true))
                            || (TypeToMove.Contains("Jewel") && TheItem.ItemType.Contains("Jewel"))
                            || TypeToMove.Contains(TheItem.ItemType) && "Midnight-Noon-Dawn-Dusk-Key".Contains(TheItem.ItemType))
                            return true;
                }
                return false;
            }

            public static List<Item> GetItemsToStush(string TypeToMove)
            {
                //"Currency"
                bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
                List<Item> ItemsList = new List<Item>();
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 7; j++) //was j < 12
                    {
                        if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
                        {
                            Item TheItem = Inventory.GetDataOfItemInCell(i, j);
                            if (TypeToMove.Equals("All") || TypeToMove.Contains(TheItem.Rarity) || TypeToMove.Contains(TheItem.ItemType) && (TypeToMove.Contains("Currency") || TheItem.Rarity.Contains("Divination") || (TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false) || (TypeToMove == "Bool:IsTwoHanded" && TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false && TheItem.IsTwoHanded == true)))
                                Inventory.GetItemToStush(i, j);
                            else
                                ItemsList.Add(TheItem);
                        }
                    }
                }
                return ItemsList;
            }

            public static List<Item> GetCurrentItemsList()
            {
                bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
                List<Item> ItemsList = new List<Item>();
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 12; j++)
                        if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
                            ItemsList.Add(new Item(i, j));
                return ItemsList;
            }

            public static List<Item> GetItemsToStush(List<Item> ItemsList, string TypeToMove)
            {
                foreach (var item in ItemsList)
                {
                    Inventory.GetItemToStush(item.CellRow, item.CellCol);
                }
                bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
                bool IsStillItemsInInventory = false;
                for (int i = 0; i < InventoryMap.GetLength(0); i++)
                    for (int j = 0; j < InventoryMap.GetLength(0); j++)
                        if (InventoryMap[i, j] == true && !(i == 0 && j == 0) && !(i == 1 && j == 0))
                        {
                            IsStillItemsInInventory = true;
                            break;
                        }
                if (IsStillItemsInInventory == false)
                    return new List<Item>();
                return ItemsList;
            }

            public static void GetItemToStush(int Row, int Col)
            {
                lock (locker)
                {
                    SetMouseHoverInventoryCell(Row, Col);
                    KeysPressing.PressCtrlDown();
                    Thread.Sleep(20);
                    MouseClickOnInventoryCell(Row, Col);
                    Thread.Sleep(100);
                    MouseClickOnInventoryCell(Row, Col);
                    Thread.Sleep(20);
                    KeysPressing.ReleaseCtrlUp();
                    Thread.Sleep(100);
                    KeysPressing.PressCtrlDown();
                    KeysPressing.ReleaseCtrlUp();
                }
            }

            public static Item GetDataOfItemInCell(int Row, int Col)
            {
                Inventory.SetMouseHoverInventoryCell(Row, Col);
                return TryGetDataOfItemInCell(Row, Col);
            }

            public static Item TryGetDataOfItemInCell(int Row, int Col)
            {
                int counter = 0;
                bool isItemGetTheData = false;
                while (!isItemGetTheData && counter < 10)
                {
                    try
                    {
                        Thread.Sleep(90);
                        SendKeys.SendWait("^(c)");
                        Thread.Sleep(90);
                        string ClipBoardTxt = Clipboard.GetText();
                        Thread.Sleep(70);
                        Item TheItem = new Item(ClipBoardTxt, "Inventory", Row, Col);
                        TheItem.itemData = POEMods.ItemMods.GetItemModsValuesAndTiersFromCopyPast(ClipBoardTxt);

                        isItemGetTheData = true;
                        return TheItem;
                    }
                    catch (Exception ex)
                    {
                        counter++;
                        Thread.Sleep(90);
                        if (counter > 9)
                        {
                        }
                    }
                }

                //throw new Exception("Cant get items data");
                //Write Log

                return new Item();
            }
        }
    }
}
