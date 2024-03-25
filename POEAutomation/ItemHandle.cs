using Logistic;
using MouseAndKeyBoardActions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Logistic.Handlers;

namespace POEAutomation
{
    class ItemHandle
    {
        public static void GetItemusingCtrlKey(Point ItemLocaiton)
        {
            KeysPressing.PressCtrlDown();
            MouseActions.ClickOnPoint(ItemLocaiton);
            Thread.Sleep(20);
            KeysPressing.ReleaseCtrlUp();
        }
    }
    //public class Item
    //{
    //    public string Rarity = "";
    //    public string ItemType = "";
    //    public bool IsTwoHanded = false;
    //    public bool IsOneHanded = false;

    //    public int ItemLEvel = 0;
    //    public bool IsIdentified = true;
    //    public bool IsCellContainAnItem = false;
    //    public string Location = "Inventory";
    //    public int CellRow = -1;
    //    public int CellCol = -1;

    //    public string ItemFullName = "";

    //    public Item()
    //    {
    //    }
    //    public Item(string ItemText)
    //    {
    //        try
    //        {
    //            ItemText = ItemText.Replace("\r\n", " ");
    //            string[] ItemInfo = Regex.Split(ItemText, "--------");

    //            this.ItemFullName = ItemInfo[0];
    //            this.GetRarity(ItemInfo[0]);
    //            this.GetType(ItemInfo[0]);
    //            this.GetItemLevel(ItemInfo);
    //            this.CheckIfIdentified(ItemInfo[ItemInfo.Length - 1]);
    //            this.CheckIfTwoHandedWeapon(ItemInfo[1]);
    //            this.CheckIfOneHandedWeapon(ItemInfo[1]);
    //        }
    //        catch (Exception)
    //        {
    //            Console.WriteLine("error on taking item data");
    //        }

    //    }
    //    public Item(int Row, int Col)
    //    {
    //        this.SetLocation("unkown", Row, Col);
    //    }
    //    public Item(string ItemText, string Location, int Row, int Col)
    //    {
    //        //string ItemText = Clipboard.GetText();
    //        try
    //        {
    //            ItemText = ItemText.Replace("\r\n", " ");
    //            string[] ItemInfo = Regex.Split(ItemText, "--------");

    //            this.GetRarity(ItemInfo[0]);
    //            this.GetType(ItemInfo[0]);
    //            this.GetItemLevel(ItemInfo);
    //            this.CheckIfIdentified(ItemInfo[ItemInfo.Length - 1]);
    //            this.CheckIfTwoHandedWeapon(ItemInfo[1]);
    //            this.CheckIfOneHandedWeapon(ItemInfo[1]);
    //            this.SetLocation(Location, Row, Col);

    //        }
    //        catch (Exception)
    //        {
    //            Console.WriteLine("error on taking item data");
    //        }

    //    }
    //    public void GetRarity(string TextRow)
    //    {
    //        string[] RowInfo = Regex.Split(TextRow, " ");
    //        Rarity = RowInfo[1];
    //    }
    //    public void GetType(string TextRow)
    //    {
    //        string[] RowInfo = Regex.Split(TextRow, " ");
    //        ItemType = RowInfo[RowInfo.Length - 2];

    //        if (ItemType == "hat" || ItemType == "helmet" || ItemType == "Burgonet" || ItemType == "Tricorne" || ItemType == "Cap" || ItemType == "Hood" || ItemType == "Pelt" || ItemType == "Circlet" || ItemType == "Cage" || ItemType == "Helm" || ItemType == "Sallet" || ItemType == "Bascinet" || ItemType == "Coif" || ItemType == "Crown" || ItemType == "Mask")
    //            ItemType = "Helmet";
    //        if (ItemType == "Gauntlets" || ItemType == "Gloves" || ItemType == "Mitts")
    //            ItemType = "Gloves";
    //        if (ItemType == "Greaves" || ItemType == "Boots" || ItemType == "Shoes" || ItemType == "Slippers")
    //            ItemType = "Boots";
    //        if (ItemType == "Vest" || ItemType == "Chestplate" || ItemType == "Plate" || ItemType == "Jerkin" || ItemType == "Leather" || ItemType == "Tunic" || ItemType == "Garb" || ItemType == "Robe" || ItemType == "Vestment" || ItemType == "Regalia" || ItemType == "Wrap" || ItemType == "Silks" || ItemType == "Brigandine" || ItemType == "Doublet" || ItemType == "Armour" || ItemType == "Lamellar" || ItemType == "Wyrmscale" || ItemType == "Dragonscale" || ItemType == "Coat" || ItemType == "Ringmail" || ItemType == "Chainmail" || ItemType == "Hauberk" || ItemType == "Jacket" || ItemType == "Raiment")
    //            ItemType = "Body";
    //        if (ItemType == "Belt" || ItemType == "Sash" || ItemType == "Vise")
    //            ItemType = "Belt";

    //    }
    //    public void GetItemLevel(string[] Text)
    //    {
    //        foreach (var TextRow in Text)
    //        {
    //            if (TextRow.Contains("Item Level:"))
    //            {
    //                string[] RowInfo = Regex.Split(TextRow, " ");
    //                string ILevelStr = RowInfo[RowInfo.Length - 2];
    //                ItemLEvel = int.Parse(ILevelStr.Replace(" ", ""));
    //                break;
    //            }
    //        }
    //    }
    //    public void CheckIfIdentified(string TextRow)
    //    {
    //        string RowInfo = TextRow.Replace(" ", "");
    //        if (RowInfo.Contains("Unidentified"))
    //            IsIdentified = false;
    //        else
    //            IsIdentified = true;
    //    }
    //    public void CheckIfTwoHandedWeapon(string TextRow)
    //    {
    //        if (TextRow.Contains("Two Handed") || TextRow.Contains("Bow"))
    //        {
    //            ItemType = "Two Handed Weapon";
    //            IsTwoHanded = true;
    //        }
    //        else
    //            IsTwoHanded = false;
    //    }
    //    public void CheckIfOneHandedWeapon(string TextRow)
    //    {
    //        //Eddie: care-throwing Gavels, therfore added ignore ("One Handed Mace")
    //        if ((TextRow.Contains("One Handed") || TextRow.Contains("Dagger")) && TextRow.Contains("One Handed Mace") == false)
    //        {
    //            ItemType = "One Handed Weapon";
    //            IsOneHanded = true;
    //        }
    //        else
    //            IsOneHanded = false;
    //    }
    //    public void SetLocation(string _Location, int _Row, int _Col)
    //    {
    //        Location = _Location;
    //        CellRow = _Row;
    //        CellCol = _Col;
    //    }
    //    public static List<Item> MinimizeITemsList(List<Item> OrgItemsList)
    //    {
    //        List<Item> ItemsList = new List<Item>();
    //        bool[,] Skip = new bool[5, 12];
    //        for (int i = 0; i < Skip.GetLength(0); i++)
    //            for (int j = 0; j < Skip.GetLength(1); j++)
    //                Skip[i, j] = false;

    //        for (int i = 0; i < OrgItemsList.Count; i++)
    //        {
    //            if (OrgItemsList[i].CellRow != -1 && OrgItemsList[i].CellCol != -1)
    //                if (Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] != true)
    //                {
    //                    try
    //                    {

    //                        if (OrgItemsList[i].ItemType.Contains("Ring") || OrgItemsList[i].ItemType.Contains("Amulet"))
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                        }
    //                        else if (OrgItemsList[i].ItemType.Contains("Belt"))
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
    //                        }
    //                        else if (OrgItemsList[i].ItemType.Contains("Helmet") || OrgItemsList[i].ItemType.Contains("Boots") || OrgItemsList[i].ItemType.Contains("Gloves") || OrgItemsList[i].ItemType.Contains("Shield") || OrgItemsList[i].ItemType.Contains("Claw"))
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
    //                        }
    //                        else if (OrgItemsList[i].ItemType.Contains("Body"))
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol + 1] = true;
    //                        }
    //                        else if (OrgItemsList[i].IsTwoHanded == true)
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol + 1] = true;
    //                            Skip[OrgItemsList[i].CellRow + 3, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 3, OrgItemsList[i].CellCol + 1] = true;
    //                        }
    //                        else if (OrgItemsList[i].IsOneHanded == true)
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
    //                        }
    //                        else if (OrgItemsList[i].Rarity.Contains("Divination"))
    //                        {
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            ItemsList.Add(OrgItemsList[i]);
    //                        }
    //                        else if (OrgItemsList[i].ItemType.Contains("Flask"))
    //                        {
    //                            ItemsList.Add(OrgItemsList[i]);
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
    //                        }
    //                        else
    //                        {
    //                            Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
    //                            ItemsList.Add(OrgItemsList[i]);
    //                        }
    //                    }
    //                    catch (Exception)
    //                    {
    //                        //Index might be higher than the stash if exist from stash
    //                        //didnt check into deeply though

    //                    }
    //                }
    //        }
    //        return ItemsList;
    //    }
    //}
    class ChaosSet
    {
        public bool IsBoots = false;
        public bool IsGloves = false;
        public bool IsHemlet = false;
        public bool IsBody = false;
        public bool IsTwoHandedWeapon = false;
        public bool IsBelt = false;
        public bool IsAmulet = false;
        public int NumberRings = 0;

        public bool CheckIfHaveAll()
        {
            if (IsBoots == true && IsGloves == true && IsHemlet == true && IsBody == true && IsTwoHandedWeapon == true && IsBelt == true && IsAmulet == true && NumberRings >= 2)
                return true;
            return false;
        }
        public bool CheckIfHaveAllJewleries()
        {
            if (IsBelt == true && IsAmulet == true && NumberRings >= 2)
                return true;
            return false;
        }
        public bool CheckIfTypeIsNeeded(string ItemType)
        {
            switch (ItemType)
            {
                case "Helmet":
                    if (IsHemlet == false)
                    {
                        IsHemlet = true;
                        return true;
                    }
                    break;
                case "Gloves":
                    if (IsGloves == false)
                    {
                        IsGloves = true;
                        return true;
                    }
                    break;
                case "Boots":
                    if (IsBoots == false)
                    {
                        IsBoots = true;
                        return true;
                    }
                    break;
                case "Body":
                    if (IsBody == false)
                    {
                        IsBody = true;
                        return true;
                    }
                    break;
                case "Belt":
                    if (IsBelt == false)
                    {
                        IsBelt = true;
                        return true;
                    }
                    break;
                case "Two Handed Weapon":
                    if (IsTwoHandedWeapon == false)
                    {
                        IsTwoHandedWeapon = true;
                        return true;
                    }
                    break;
                case "Ring":
                    if (NumberRings < 2)
                    {
                        NumberRings++;
                        return true;
                    }
                    break;
                case "Amulet":
                    if (IsAmulet == false)
                    {
                        IsAmulet = true;
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return false;
        }
    }
    public class StashHandle
    {
        //public static void OpenStashPage(int StashIndex, StashHandler stashHandler)
        //{
        //    StashHandle.OpenStushesListAndScrollDown(Program.StashDropDownImage);
        //    StashHandle.SelectStushMouseClick(StashIndex);
        //    Thread.Sleep(200);
        //}

        public static void SetMouseHoverStashCell(int Row, int Col)
        {
            MouseActions.SetCursorPosProtected(16 + Col * 48 + 23, 172 + Row * 48 + 23);
        }
        public static void MouseClickOnStashCell(int Row, int Col)
        {
            MouseActions.ClickOnPoint(16 + Col * 48 + 23, 172 + Row * 48 + 23);
        }
        public static bool CheckIfCellContainItem(Color[,] StushScreen, int Row, int Col)
        {
            Color CenterCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 23];
            Color UperCellPixel = StushScreen[172 + Row * 48 + 10, 16 + Col * 48 + 23];
            Color DownCellPixel = StushScreen[172 + Row * 48 + 36, 16 + Col * 48 + 23];
            Color LeftCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 10];
            Color RightCellPixel = StushScreen[172 + Row * 48 + 23, 16 + Col * 48 + 36];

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
            SetMouseHoverStashCell(Row, Col);
            KeysPressing.PressCtrlDown();
            Thread.Sleep(20);
            MouseClickOnStashCell(Row, Col);
            KeysPressing.ReleaseCtrlUp();
        }
        public static void GetItemToInventoryTriple(int Row, int Col)
        {
            for (int i = 0; i < 2; i++)
            {
                GetItemToInventory(Row, Col);
                Thread.Sleep(70);
            }
            KeysPressing.ReleaseCtrlUp();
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

            bool IsGotNeededFromPage = OpenStashAndGeRingsAmuletsBelts(stashHandler, ChaosRecepie);
            if (IsGotNeededFromPage == true)
                Inventory.GetItemToStush(2, 0);
            if (IsGotNeededFromPage == true)
                IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler, ChaosRecepie, "Helmet");
            if (IsGotNeededFromPage == true)
                IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler, ChaosRecepie, "Boots");
            if (IsGotNeededFromPage == true)
                IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler, ChaosRecepie, "Gloves");
            if (IsGotNeededFromPage == true)
                IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler, ChaosRecepie, "Body");
            if (IsGotNeededFromPage == true)
                IsGotNeededFromPage = OpenStashAndGetWantedType(stashHandler, ChaosRecepie, "TwoHandedWeapon");
            bool final = ChaosRecepie.CheckIfHaveAll();
            return final;
        }

        private static bool OpenStashAndGeRingsAmuletsBelts(StashHandler stashHandler, ChaosSet ChaosRecepie)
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
        private static bool OpenStashAndGetWantedType(StashHandler stashHandler, ChaosSet ChaosRecepie, string WantedType)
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
        public static void OpenStushesListAndScrollDown(Color[,] StushesDropDownArrow)
        {
            MouseActions.SetCursorPosProtected(700, 700);
            Color[,] NewScreenImage2 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point LocationWP = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage2, StushesDropDownArrow, 0.8, 500, 700, 130, 190);
            if (LocationWP.X != -1 && LocationWP.Y != -1)
                MouseActions.ClickOnPoint(LocationWP.Y + 30, LocationWP.X + 15);
            else
                Console.WriteLine();
            Thread.Sleep(100);
            ScrollDownToLastStush();

        }
        public static void ScrollDownToLastStush()
        {
            for (int i = 0; i < 200; i++)
            {
                SendKeys.SendWait("{DOWN}");
                Thread.Sleep(10);
            }
        }
        public static void SelectStushMouseClick(int NumberStush)
        {
            int H = 215 + 21 * NumberStush + (21 / 2);
            int W = 630;
            MouseActions.ClickOnPoint(W, H);
        }
        public static bool OpenStash(Color[,] StashImg, Color[,] StashOpenedVerification)
        {
            return OpenStash(StashImg, StashOpenedVerification, 250, 400, 500, 900);
        }
        public static bool OpenStash(Color[,] StashImg, Color[,] StashOpenedVerification, int HStart, int HEnd, int WStart, int WEnd)
        {
            Color[,] NewScreenImage11 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool IsOK = false;
            bool IsOKReal = false;
            int counter = 0;

            Point StashLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage11, StashImg, 0.9, HStart, HEnd, WStart, WEnd);
            if (StashLocation.X != -1 && StashLocation.Y != -1)
            {
                MouseActions.ClickOnPoint(StashLocation);
                MouseActions.SetCursorPos(700, 700);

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
                        Console.WriteLine(DateTime.Now + " |issues find stash, count higher than 5");
                        File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues find stash, count higher than 5 " + Environment.NewLine);
                    }
                }
            }
            Thread.Sleep(100);
            return IsOKReal;
        }
        public static void ExitStash()
        {
            SendKeys.SendWait("{Esc}");
            Thread.Sleep(100);
        }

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

            public void UpdateStash(Color[,] SnapUpdatedScreen)
            {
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
                    ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\StashFull\ZZ-Sold-" + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + ".jpg");
                    IsStashFull = true;
                }
            }

        }
        public static bool TryOpenStashOnce(Color[,] NewScreenImage11, Color[,] StashImg, Color[,] StashOpenedVerification, int HStart, int HEnd, int WStart, int WEnd)
        {
            Point StashLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage11, StashImg, 0.9, HStart, HEnd, WStart, WEnd);
            MouseActions.ClickOnPoint(StashLocation);
            Thread.Sleep(1000);
            NewScreenImage11 = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            StashLocation = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage11, StashOpenedVerification, 170, 400, 0, 120);
            if (StashLocation.X != -1 && StashLocation.Y != -1)
                return true;
            return false;
        }
        public class ShatshesMaps
        {
            public StashMap[] StashesPages = new StashMap[Program.StashSize];
            public ShatshesMaps()
            {
                for (int i = 0; i < StashesPages.Length; i++)
                    StashesPages[i] = new StashHandle.StashMap();
            }
        }

    }
    //class Inventory
    //{
    //    public static bool IsScannedThisRoundInventory = false;
    //    public static void OpenInventory()
    //    {
    //        SendKeys.SendWait(" ");
    //        Thread.Sleep(200);
    //    }
    //    public static void CloseInventory()
    //    {
    //        SendKeys.SendWait("{Esc}");
    //        Thread.Sleep(100);
    //    }
    //    public static void SetMouseHoverInventoryCell(int Row, int Col)
    //    {
    //        MouseActions.SetCursorPosProtected(1089 + Col * 48 + 23, 562 + Row * 48 + 23);
    //    }
    //    public static void MouseClickOnInventoryCell(int Row, int Col)
    //    {
    //        MouseActions.ClickOnPoint(1089 + Col * 48 + 23, 562 + Row * 48 + 23);
    //    }
    //    public static void MouseRightClickOnInventoryCell(int Row, int Col)
    //    {
    //        MouseActions.RightClickOnPoint(1089 + Col * 48 + 23, 562 + Row * 48 + 23);
    //    }
    //    public static bool CheckIfCellContainItem(Color[,] InventoryScreen, int Row, int Col)
    //    {
    //        Color CenterCellPixel = InventoryScreen[562 + Row * 48 + 23, 1089 + Col * 48 + 23];
    //        Color UperCellPixel = InventoryScreen[562 + Row * 48 + 10, 1089 + Col * 48 + 23];
    //        Color DownCellPixel = InventoryScreen[562 + Row * 48 + 36, 1089 + Col * 48 + 23];
    //        Color LeftCellPixel = InventoryScreen[562 + Row * 48 + 23, 1089 + Col * 48 + 10];
    //        Color RightCellPixel = InventoryScreen[562 + Row * 48 + 23, 1089 + Col * 48 + 36];

    //        if (CenterCellPixel.R <= 10 && CenterCellPixel.G <= 10 && CenterCellPixel.B <= 10 &&
    //            UperCellPixel.R <= 10 && UperCellPixel.G <= 10 && UperCellPixel.B <= 10 &&
    //            DownCellPixel.R <= 10 && DownCellPixel.G <= 10 && DownCellPixel.B <= 10 &&
    //            LeftCellPixel.R <= 10 && LeftCellPixel.G <= 10 && LeftCellPixel.B <= 10 &&
    //            RightCellPixel.R <= 10 && RightCellPixel.G <= 10 && RightCellPixel.B <= 10)
    //        {
    //            return false;
    //        }
    //        return true;
    //    }
    //    public static bool CheckCellUpperBorder(Color[,] InventoryScreen, int Row1, int Col1)
    //    {
    //        int UCountMatches = 0;
    //        for (int i = 0; i < 48; i++)
    //        {
    //            Color BorderPixel = InventoryScreen[560 + Row1 * 48, 1088 + Col1 * 48 + i];
    //            if (BorderPixel.R >= 10 && BorderPixel.R <= 85 && BorderPixel.G >= 10 && BorderPixel.G <= 70 && BorderPixel.B >= 5 && BorderPixel.B <= 50)
    //            {
    //                UCountMatches++;
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        return true;
    //    }
    //    public static bool CheckCellButtomBorder(Color[,] InventoryScreen, int Row1, int Col1)
    //    {
    //        int BCountMatches = 0;
    //        for (int i = 0; i < 48; i++)
    //        {
    //            Color BorderPixel = InventoryScreen[560 + Row1 * 48 + 48, 1088 + Col1 * 48 + i];
    //            if (BorderPixel.R >= 10 && BorderPixel.R <= 85 && BorderPixel.G >= 10 && BorderPixel.G <= 70 && BorderPixel.B >= 5 && BorderPixel.B <= 50)
    //            {
    //                BCountMatches++;
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }

    //        return true;
    //    }
    //    public static bool CheckCellLeftBorder(Color[,] InventoryScreen, int Row1, int Col1)
    //    {
    //        int UCountMatches = 0;
    //        for (int i = 0; i < 48; i++)
    //        {
    //            Color BorderPixel = InventoryScreen[560 + Row1 * 48 + i, 1088 + Col1 * 48];
    //            if (BorderPixel.R >= 10 && BorderPixel.R <= 85 && BorderPixel.G >= 1 && BorderPixel.G <= 70 && BorderPixel.B >= 1 && BorderPixel.B <= 50)
    //            {
    //                UCountMatches++;
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        return true;
    //    }
    //    public static bool CheckCellRightBorder(Color[,] InventoryScreen, int Row1, int Col1)
    //    {
    //        int UCountMatches = 0;
    //        for (int i = 0; i < 48; i++)
    //        {
    //            Color BorderPixel = InventoryScreen[560 + Row1 * 48 + i, 1088 + Col1 * 48 + 48];
    //            if (BorderPixel.R >= 10 && BorderPixel.R <= 85 && BorderPixel.G >= 1 && BorderPixel.G <= 70 && BorderPixel.B >= 1 && BorderPixel.B <= 50)
    //            {
    //                UCountMatches++;
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        return true;
    //    }
    //    public static bool[,] GetItemInventoryBoolMap()
    //    {
    //        Color[,] StushScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
    //        bool[,] StushMap = new bool[5, 12];

    //        for (int i = 0; i < 5; i++)
    //        {
    //            for (int j = 0; j < 12; j++)
    //            {
    //                //i==0 && j==0 Portals i==1 && j==0 Wisdoms 
    //                if (!(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                    StushMap[i, j] = Inventory.CheckIfCellContainItem(StushScreen, i, j);
    //            }
    //        }

    //        for (int i = 0; i < 5; i++)
    //        {
    //            for (int j = 0; j < 12; j++)
    //            {
    //                //i==0 && j==0 Portals i==1 && j==0 Wisdoms 
    //                if (!(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                {
    //                    if (StushMap[i, j] == true)
    //                    {
    //                        //if (i + 1 < 5)
    //                        //    if (StushMap[i + 1, j] == true)
    //                        //        if (CheckCellRightBorder(StushScreen, i, j) == false)
    //                        //            StushMap[i, j] = false;
    //                        //if (j + 1 < 12)
    //                        //    if (StushMap[i, j + 1] == true)
    //                        //        if (CheckCellButtomBorder(StushScreen, i, j) == false)
    //                        //            StushMap[i, j] = false;
    //                    }
    //                }
    //            }
    //        }


    //        return StushMap;
    //    }
    //    public static int CountHowManyInventoryNoneEmptyCells(bool[,] Map)
    //    {
    //        int CountNoneEmptyCells = 0;
    //        for (int i = 0; i < 5; i++)
    //            for (int j = 0; j < 12; j++)
    //                if (Map[i, j] == true && (!(i == 0 && j == 0) && !(i == 1 && j == 0)))
    //                    CountNoneEmptyCells++;
    //        return CountNoneEmptyCells;
    //    }
    //    public static int OpenGetAMountOfItemsInInventoryAndClose()
    //    {
    //        Program.IsPickItemBlocked = true;
    //        Thread.Sleep(100);
    //        OpenInventory();
    //        Thread.Sleep(200);
    //        int ItemsCount = CountHowManyInventoryNoneEmptyCells(GetItemInventoryBoolMap());
    //        CloseInventory();
    //        Program.IsPickItemBlocked = false;
    //        return ItemsCount;
    //    }
    //    public static List<Item> OpenWantedStashAndPutItemsThatFitToItIfFullSetOnIndex2(int StashIndex, int StashIndex2, List<Item> ItemsList, string ItemTypesToPut, Color[,] IsStashOpenVerification)
    //    {
    //        if (Program.StashPages.StashesPages[9].IsStashFull == false)
    //            ItemsList = OpenWantedStashAndPutItemsThatFitToIt(StashIndex, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);
    //        else
    //            ItemsList = OpenWantedStashAndPutItemsThatFitToIt(StashIndex2, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);
    //        return ItemsList;
    //    }
    //    public static List<Item> OpenWantedStashAndPutItemsThatFitToIt(int StashIndex, List<Item> ItemsList, string ItemTypesToPut, Color[,] IsStashOpenVerification)
    //    {
    //        //Thread.Sleep(3000);
    //        List<Item> FinalItemsList = new List<Item>();
    //        List<Item> WantedItemsList = new List<Item>();

    //        foreach (var item in ItemsList)
    //        {

    //            if (!(item.CellRow == 0 && item.CellCol == 0) && !(item.CellRow == 1 && item.CellCol == 0) && (Program.StashPages.StashesPages[StashIndex].IsStashFull != true
    //                && (item.IsIdentified == false || ItemTypesToPut.Contains("Gavel") || ItemTypesToPut.Contains("Ring-Amulet-Belt"))
    //                && item.Rarity != "Unique"
    //                && ((ItemTypesToPut.Contains(item.ItemType) || (ItemTypesToPut.Contains("Bool:IsTwoHanded")) && item.IsTwoHanded == true) && (item.Rarity.Contains("Rare") || ItemTypesToPut.Contains("Gavel") || ItemTypesToPut.Contains("Ring-Amulet-Belt")))))
    //                WantedItemsList.Add(item);
    //            else if (!(item.CellRow == 0 && item.CellCol == 0) && !(item.CellRow == 1 && item.CellCol == 0) && (Program.StashPages.StashesPages[StashIndex].IsStashFull != true
    //                && (ItemTypesToPut == "Currency" || (ItemTypesToPut.Contains("Divination") && item.Rarity.Contains("Divination")) || (ItemTypesToPut.Contains("Gem") && item.Rarity.Contains("Gem")) || (ItemTypesToPut == "Unique" && item.Rarity.Contains("Unique"))
    //                || (ItemTypesToPut.Contains("Jewel") && item.ItemType.Contains("Jewel"))
    //                || ItemTypesToPut.Contains(item.ItemType) && "Midnight-Noon-Dawn-Dusk-Key".Contains(item.ItemType))))
    //                WantedItemsList.Add(item);
    //            else
    //                FinalItemsList.Add(item);
    //        }
    //        WantedItemsList = OpenWantedStashAndPutItemsToIt(StashIndex, WantedItemsList, ItemTypesToPut, IsStashOpenVerification);

    //        return FinalItemsList;
    //    }
    //    public static List<Item> OpenWantedStashAndPutItemsToIt(int StashIndex, List<Item> ItemsList, string ItemTypesToPut, Color[,] IsStashOpenVerification)
    //    {
    //        if (Program.IsProgWorking)
    //        {
    //            if (Program.StashPages.StashesPages[StashIndex].IsStashFull != true)
    //            {
    //                bool IsOpenStashNeeded = CheckIfItemsOfaTypeExist(ItemsList, ItemTypesToPut);
    //                if (IsOpenStashNeeded == true)
    //                {
    //                    StashHandle.OpenStashPage(StashIndex);
    //                    if (IsScannedThisRoundInventory == false)
    //                    {
    //                        ItemsList = Inventory.GetItemsToStush(ItemTypesToPut);
    //                        IsScannedThisRoundInventory = true;
    //                    }
    //                    else
    //                        ItemsList = Inventory.GetItemsToStush(ItemsList, ItemTypesToPut);
    //                    Color[,] SnapUpdatedScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
    //                    if (AI.CheckStashLoadedCorrectly(SnapUpdatedScreen) == true)
    //                        Program.StashPages.StashesPages[StashIndex].UpdateStash(SnapUpdatedScreen);
    //                }
    //            }
    //        }
    //        return ItemsList;
    //    }
    //    public static List<Item> EmptyInventoryItemsToStushes(Color[,] IsStashOpenVerification)
    //    {
    //        List<Item> ItemsList = new List<Item>();
    //        IsScannedThisRoundInventory = false;

    //        if (VerifyStashStillOpen(IsStashOpenVerification))
    //            ItemsList = OpenWantedStashAndPutItemsToIt(0, ItemsList, "Currency", IsStashOpenVerification);
    //        else return ItemsList;
    //        IsScannedThisRoundInventory = true;
    //        ItemsList = Item.MinimizeITemsList(ItemsList);

    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(1, ItemsList, "Ring-Amulet-Belt", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(2, ItemsList, "Helmet", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(3, ItemsList, "Boots", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(4, ItemsList, "Gloves", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(5, ItemsList, "Body", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(6, ItemsList, "Bool:IsTwoHanded", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(7, ItemsList, "Divination-Gem-Jewel-Midnight-Noon-Dawn-Dusk-Key", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToIt(8, ItemsList, "Unique", IsStashOpenVerification);
    //        ItemsList = OpenWantedStashAndPutItemsThatFitToItIfFullSetOnIndex2(9, 10, ItemsList, "Gavel-Stone Hammer-Rock Breaker-Map", IsStashOpenVerification);

    //        return ItemsList;
    //    }
    //    public static bool IdentifyItems(List<Item> ItemList)
    //    {
    //        foreach (var Item in ItemList)

    //            if (Item.IsIdentified == false)
    //                IdentifyItem(Item.CellRow, Item.CellCol);
    //        return true;
    //    }
    //    public static bool IdentifyItem(int Row, int Col)
    //    {
    //        Inventory.MouseRightClickOnInventoryCell(1, 0);
    //        Thread.Sleep(50);
    //        Inventory.MouseClickOnInventoryCell(Row, Col);
    //        Thread.Sleep(50);
    //        return true;
    //    }
    //    public static bool SellItems(List<Item> ItemList)
    //    {
    //        foreach (var Item in ItemList)
    //            SellItem(Item.CellRow, Item.CellCol);
    //        Thread.Sleep(100);
    //        return ClickOnAcceptBtnUntilWorks();
    //    }
    //    public static bool SellItem(int Row, int Col)
    //    {
    //        SetMouseHoverInventoryCell(Row, Col);
    //        KeysPressing.PressCtrlDown();
    //        MouseClickOnInventoryCell(Row, Col);
    //        Thread.Sleep(20);
    //        MouseClickOnInventoryCell(Row, Col);
    //        KeysPressing.ReleaseCtrlUp();
    //        return true;
    //    }
    //    public static bool ClickOnAcceptBtnUntilWorks()
    //    {
    //        ImageAnalyzer.SnapScreen(@"C:\Users\Eddie\Desktop\SellsToVendor\ZZ-Sold-" + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + ".jpg");

    //        bool IsBtnExist = CheckIfAcceptBtnExist();
    //        int tries = 0;
    //        while (IsBtnExist == true && tries < 10)
    //        {
    //            bool IsBtnPress = ClickOnAcceptBtn();
    //            Thread.Sleep(100);
    //            IsBtnExist = CheckIfAcceptBtnExist();
    //            tries++;
    //        }
    //        if (tries >= 9)
    //            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues with accept btn, count higher than 9 " + Environment.NewLine);

    //        return IsBtnExist;
    //    }
    //    public static bool ClickOnAcceptBtn()
    //    {
    //        Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
    //        Point AcceptBtnLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, Program.AcceptBtn, 0.95, 0, 500, 500, 1050);
    //        if (AcceptBtnLocation.X == -1 && AcceptBtnLocation.Y == -1)
    //            return false;
    //        MouseActions.DoubleClickOnPoint(AcceptBtnLocation, 50, 20);
    //        MouseActions.SetCursorPosProtected(950, 500);
    //        return true;
    //    }
    //    public static bool WaitUntilAcceptBtnAppears()
    //    {
    //        bool IsLoaded = false;
    //        int tries = 0;
    //        while (IsLoaded != true)
    //        {
    //            Thread.Sleep(100);
    //            IsLoaded = Inventory.CheckIfAcceptBtnExist();
    //            tries++;
    //            if (tries > 20)
    //                return false;
    //        }
    //        return true;
    //    }
    //    public static bool CheckIfAcceptBtnExist()
    //    {
    //        Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
    //        Point AcceptBtnLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, Program.AcceptBtn, 0.95, 0, 500, 500, 1050);
    //        if (AcceptBtnLocation.X != -1 && AcceptBtnLocation.Y != -1)
    //            return true;
    //        return false;
    //    }
    //    public static bool VerifyStashStillOpen(Color[,] IsStashOpenVerification)
    //    {
    //        MouseActions.SetCursorPosProtected(600, 550);
    //        Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
    //        Point StushLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, IsStashOpenVerification, 0.9, 270, 340, 55, 120);
    //        if (StushLocation.X == -1 && StushLocation.Y == -1)
    //            return false;
    //        return true;
    //    }
    //    public static bool CheckIfItemsOfaTypeExist(List<Item> ItemsList, object TypeToMoveObj)
    //    {

    //        if (TypeToMoveObj is string)
    //        {
    //            string TypeToMove = (string)TypeToMoveObj;

    //            if (TypeToMove == "All" || TypeToMove == "Currency" || TypeToMove.Contains("Gavel-") || TypeToMove.Contains("Ring-Amulet"))
    //                return true;
    //            foreach (var TheItem in ItemsList)
    //                if (TypeToMove.Contains(TheItem.Rarity)
    //                    || (TypeToMove.Contains(TheItem.ItemType) && (TypeToMove.Contains("Currency") || TheItem.Rarity.Contains("Divination"))
    //                    || (TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false)
    //                    || (TypeToMove == "Bool:IsTwoHanded" && TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false && TheItem.IsTwoHanded == true))
    //                    || (TypeToMove.Contains("Jewel") && TheItem.ItemType.Contains("Jewel"))
    //                    || TypeToMove.Contains(TheItem.ItemType) && "Midnight-Noon-Dawn-Dusk-Key".Contains(TheItem.ItemType))
    //                    return true;
    //        }
    //        return false;
    //    }
    //    public static List<Item> GetItemsToStush(object type)
    //    {
    //        List<Item> ItemsList = new List<Item>();
    //        if (type is List<Item>)
    //            ItemsList = GetItemsToStush((List<Item>)type);
    //        if (type is string)
    //            ItemsList = GetItemsToStush((string)type);
    //        return ItemsList;
    //    }
    //    public static List<Item> GetItemsToStush()
    //    {
    //        bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();

    //        List<Item> ItemsList = new List<Item>();
    //        for (int i = 0; i < 5; i++)
    //        {
    //            for (int j = 0; j < 12; j++)
    //            {
    //                if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                {
    //                    Item TheItem = Inventory.GetDataOfItemInCell(i, j);
    //                    Inventory.GetItemToStush(i, j);
    //                }
    //            }
    //        }
    //        return ItemsList;
    //    }
    //    public static List<Item> GetItemsToStush(string TypeToMove)
    //    {
    //        //"Currency"
    //        bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
    //        List<Item> ItemsList = new List<Item>();
    //        for (int i = 0; i < 5; i++)
    //        {
    //            for (int j = 0; j < 12; j++)
    //            {
    //                if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                {
    //                    Item TheItem = Inventory.GetDataOfItemInCell(i, j);
    //                    if (TypeToMove.Contains(TheItem.Rarity) || TypeToMove.Contains(TheItem.ItemType) && (TypeToMove.Contains("Currency") || TheItem.Rarity.Contains("Divination") || (TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false) || (TypeToMove == "Bool:IsTwoHanded" && TheItem.Rarity.Contains("Rare") && TheItem.IsIdentified == false && TheItem.IsTwoHanded == true)))
    //                        Inventory.GetItemToStush(i, j);
    //                    else
    //                        ItemsList.Add(TheItem);
    //                }
    //            }
    //        }
    //        return ItemsList;
    //    }
    //    public static List<Item> GetCurrentItemsList()
    //    {
    //        bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
    //        List<Item> ItemsList = new List<Item>();
    //        for (int i = 0; i < 5; i++)
    //            for (int j = 0; j < 12; j++)
    //                if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                    ItemsList.Add(new Item(i, j));
    //        return ItemsList;
    //    }
    //    public static List<Item> GetInventoryItems()
    //    {
    //        bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
    //        List<Item> ItemsList = new List<Item>();
    //        for (int i = 0; i < 5; i++)
    //        {
    //            for (int j = 0; j < 12; j++)
    //            {
    //                if (InventoryMap[i, j] && !(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                {
    //                    Item TheItem = Inventory.GetDataOfItemInCell(i, j);
    //                    ItemsList.Add(TheItem);
    //                }
    //            }
    //        }
    //        return ItemsList;
    //    }
    //    public static List<Item> GetItemsToStush(List<Item> ItemsList)
    //    {
    //        return GetItemsToStush(ItemsList, "All");
    //    }
    //    public static List<Item> GetItemsToStush(List<Item> ItemsList, string TypeToMove)
    //    {
    //        foreach (var item in ItemsList)
    //        {
    //            Inventory.GetItemToStush(item.CellRow, item.CellCol);
    //        }
    //        bool[,] InventoryMap = Inventory.GetItemInventoryBoolMap();
    //        bool IsStillItemsInInventory = false;
    //        for (int i = 0; i < InventoryMap.GetLength(0); i++)
    //            for (int j = 0; j < InventoryMap.GetLength(0); j++)
    //                if (InventoryMap[i, j] == true && !(i == 0 && j == 0) && !(i == 1 && j == 0))
    //                {
    //                    IsStillItemsInInventory = true;
    //                    break;
    //                }
    //        if (IsStillItemsInInventory == false)
    //            return new List<Item>();
    //        return ItemsList;
    //    }
    //    public static void GetItemToStush(int Row, int Col)
    //    {
    //        SetMouseHoverInventoryCell(Row, Col);
    //        KeysPressing.PressCtrlDown();
    //        MouseClickOnInventoryCell(Row, Col);
    //        Thread.Sleep(50);
    //        MouseClickOnInventoryCell(Row, Col);
    //        KeysPressing.ReleaseCtrlUp();
    //        Thread.Sleep(10);
    //    }
    //    public static Item GetDataOfItemInCell(int Row, int Col)
    //    {
    //        Inventory.SetMouseHoverInventoryCell(Row, Col);
    //        Thread.Sleep(90);
    //        SendKeys.SendWait("^(c)");
    //        Thread.Sleep(90);
    //        string ClipBoardTxt = Clipboard.GetText();
    //        Thread.Sleep(70);
    //        Item TheItem = new Item(ClipBoardTxt, "Inventory", Row, Col);

    //        return TheItem;
    //    }
    //}
}
