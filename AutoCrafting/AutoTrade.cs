using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using LogProject;
using MouseAndKeyBoardActions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using static Logistic.Handlers;

namespace ORBS
{
    public class AutoTrade
    {
        IImageConfigurationResolution m_Configuration;
        Color[,] ChaosonCursorImg;
        ImageFinder ChaosonCursor;
        private int totalChaosAmount = 0;
        private Logger m_Logger;

        public int TotalChaosAmount
        {
            get
            {
                totalChaosAmount = 0;
                if (OrbsInInventory != null && OrbsInInventory.Count > 0)
                    totalChaosAmount = (from Orb in OrbsInInventory select Orb.Amount).Sum();
                return totalChaosAmount;
            }
            private set { }
        }
        public List<OrbVisual> OrbsInInventory = new List<OrbVisual>();
        public List<OrbVisual> OrbsForTrade = new List<OrbVisual>();
        List<Point> newOrbLocationList = new List<Point>();
        public OrbVisual SmallChaosOrbStack { get; set; }
        public OrbVisual StackedDeck { get; set; }

        public AutoTrade(string resolutionName, Logger logger)
        {
            m_Configuration = ConfigurationResolutionFactory.GetInstance(resolutionName);
            ChaosonCursorImg = m_Configuration.LoadImage("ChaosonCursor.jpg");

            SmallChaosOrbStack = new OrbVisual("Chaos", $@"Orbs\{m_Configuration.Path}\SmallChaosOrb.jpg");
            SmallChaosOrbStack.RefreshLocationPoint();

            StackedDeck = new OrbVisual("StackedDeck", $@"Orbs\{m_Configuration.Path}\StackedDeck.jpg");
            StackedDeck.RefreshLocationPoint();

            ChaosonCursor = new ImageFinder(ChaosonCursorImg, 670, 720, 575, 615);

            m_Logger = logger;
        }

        public void SplitOrbFromPointToPoint(OrbVisual OrgOrb, Point SplitToLocation, int SplitAmount)
        {
            Logistic.Handlers.ItemHandle.SplitItemusingShiftKey(OrgOrb.LocationPoint, SplitToLocation, SplitAmount);

            MouseActions.SetCursorPosProtected(847, 478);

            Thread.Sleep(1500);

            bool isSplitOk = false;
            int countTries = 0;
            while (!isSplitOk && countTries < 7)
            {
                isSplitOk = CheckSplitDoneOkElseRetry(SplitToLocation);
                countTries++;
                if (countTries == 6)
                {
                    throw new Exception("error counted many tries");
                }
            }

            //ClickOnLocationIfChaosStuckOnCursor(SplitToLocation);

            OrbVisual ChaosOrbStack2 = new OrbVisual("Chaos", $@"Orbs\{m_Configuration.Path}\ChaosOrb.jpg");
            ChaosOrbStack2.LocationPoint = SplitToLocation;
            ChaosOrbStack2.Amount = SplitAmount;
            OrbsInInventory.Add(ChaosOrbStack2);
        }

        private static bool CheckSplitDoneOkElseRetry(Point SplitToLocation)
        {
            bool isCellOcupied = CheckIfCellOcuipied(SplitToLocation);
            if (!isCellOcupied)
            {
                MouseActions.ClickOnPoint(SplitToLocation);
                Thread.Sleep(500);
                return false;
            }
            return true;
        }

        private static bool CheckIfCellOcuipied(Point newLocation)
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool isCellOcupied = Logistic.Handlers.Inventory.CheckIfCellContainItem(Screen, newLocation);
            return isCellOcupied;
        }

        private void ClickOnLocationIfChaosStuckOnCursor(Point SplitToLocation)
        {
            if (CheckIfChaosAppearsOnCursor())
            {
                KeysPressing.PressReleaseKeys();
                MouseActions.ClickOnPoint(SplitToLocation);
            }
        }

        private bool CheckIfChaosAppearsOnCursor()
        {
            if (!ChaosonCursor.CheckIfImageAppear())
            {
                MouseActions.SetCursorPosProtected(700, 600);
                Thread.Sleep(100);
                return ChaosonCursor.CheckIfImageAppear();
            }
            return false;
        }

        public void CreateChaosStack(Point Location)
        {
            OrbVisual ChaosOrbStack = new OrbVisual("Chaos", $@"Orbs\{m_Configuration.Path}\ChaosOrb.jpg");
            ChaosOrbStack.LocationPoint = Location;
            ChaosOrbStack.GetAmount();
            OrbsInInventory.Add(ChaosOrbStack);
        }

        public bool GetAmountOfChaosStacksToInventory(int WantedAmount)
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            newOrbLocationList = new List<Point>();
            newOrbLocationList = Logistic.Handlers.Inventory.GetInventoryEmptyCell(Screen, 15);
            SmallChaosOrbStack.LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, SmallChaosOrbStack.ItemMatrix, 0.9, 200, 500, 400, 700);

            int usedCellsCount = 0;

            int neededStacks = WantedAmount / 10 - 1;
            if (neededStacks >= 0)
                for (int i = 0; i < newOrbLocationList.Count && i <= WantedAmount / 10 - 1; i++)
                {
                    GetItemToInventory(SmallChaosOrbStack, newOrbLocationList[i]);
                    CreateChaosStack(newOrbLocationList[i]);

                    usedCellsCount++;
                }


            int WantedAmountCount = WantedAmount / 10 - 1;
            int locationNeedToBeRemovedCount = WantedAmountCount > newOrbLocationList.Count ? WantedAmountCount : newOrbLocationList.Count;

            if (locationNeedToBeRemovedCount == 0)
            {
                return false;
            }

            int smallAmount = WantedAmount % 10;

            if (smallAmount > 0 && newOrbLocationList.Count > usedCellsCount + 1)
            {
                Thread.Sleep(100);
                SplitOrbFromPointToPoint(SmallChaosOrbStack, newOrbLocationList[usedCellsCount + 1], smallAmount);
                Thread.Sleep(100);
            }

            newOrbLocationList.RemoveRange(0, locationNeedToBeRemovedCount);

            return true;
        }

        public bool GetCardStacksToInventory(int WantedAmount)
        {
            Thread.Sleep(5000);
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            newOrbLocationList = new List<Point>();
            newOrbLocationList = Logistic.Handlers.Inventory.GetInventoryEmptyCell(Screen, 15);

            StackedDeck.LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, StackedDeck.ItemMatrix, 0.9, 530, 620, 430, 500);

            int usedCellsCount = 0;

            int neededStacks = WantedAmount / 10 - 1;
            if (neededStacks >= 0)
                for (int i = 0; i < newOrbLocationList.Count && i <= WantedAmount / 10 - 1; i++)
                {
                    GetItemToInventory(StackedDeck, newOrbLocationList[i]);
                    usedCellsCount++;
                }


            int WantedAmountCount = WantedAmount / 10 - 1;
            int locationNeedToBeRemovedCount = WantedAmountCount > newOrbLocationList.Count ? WantedAmountCount : newOrbLocationList.Count;

            if (locationNeedToBeRemovedCount == 0)
            {
                return false;
            }

            int smallAmount = WantedAmount % 10;

            if (smallAmount > 0 && newOrbLocationList.Count > usedCellsCount + 1)
            {
                Thread.Sleep(100);
                SplitOrbFromPointToPoint(SmallChaosOrbStack, newOrbLocationList[usedCellsCount + 1], smallAmount);
                Thread.Sleep(100);
            }

            newOrbLocationList.RemoveRange(0, locationNeedToBeRemovedCount);

            return true;
        }

        public bool OpenCardsInInventory()
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            newOrbLocationList = new List<Point>();
            newOrbLocationList = Logistic.Handlers.Inventory.GetInventoryEmptyCell(Screen, 50);

            for (int Col = 0; Col < 2; Col++)
            {
                for (int Row = 0; Row < 5; Row++)
                {
                    if (!((Col == 0 && Row == 0) || (Col == 0 && Row == 1)))
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            if (newOrbLocationList.Count > 0)
                            {
                                Inventory.MouseRightClickOnInventoryCell(Row, Col);
                                MouseActions.ClickOnPoint(newOrbLocationList[0]);
                                newOrbLocationList.RemoveAt(0);
                                Thread.Sleep(50);
                            }
                        }
                    }
                }
            }

            return true;
        }

        private bool GetItemToInventory(OrbVisual item, Point point)
        {
            if (!VerifyNoItemOnCursor(point))
                return false;
            if (!GetItemStackToCursor(item, point))
                return false;
            if (!PutItemFromCursorToInventory(point))
                return false;

            return true;
        }

        private static bool PutItemFromCursorToInventory(Point point)
        {
            int countTries = 0;
            bool isItemPassedToInventory = false;

            while (!isItemPassedToInventory && countTries < 25)
            {
                if (countTries == 0 || countTries == 5 || countTries == 10 || countTries == 20)
                    MouseActions.ClickOnPoint(point);

                MouseActions.SetCursorPosProtected(847, 478);
                Thread.Sleep(50);
                isItemPassedToInventory = CheckIfCellOcuipied(point);
                if (!isItemPassedToInventory)
                    Thread.Sleep(100);

                countTries++;
            }
            return isItemPassedToInventory;
        }

        private bool GetItemStackToCursor(OrbVisual item, Point point)
        {
            int countTries = 0;
            bool isItemOnCursur = false;
            while (!isItemOnCursur && countTries < 25)
            {
                if (countTries == 0 || countTries == 5 || countTries == 10 || countTries == 20)
                    MouseActions.ClickOnPoint(item.LocationPoint);

                MouseActions.SetCursorPosProtected(point);
                isItemOnCursur = CheckIfCellOcuipied(point);
                if (!isItemOnCursur)
                    Thread.Sleep(100);
                countTries++;
            }
            return isItemOnCursur;
        }

        private bool VerifyNoItemOnCursor(Point point)
        {
            MouseActions.SetCursorPosProtected(point);
            bool isCellOcuipied = CheckIfCellOcuipied(point);
            int countTries = 0;

            while (isCellOcuipied && countTries < 100)
            {
                isCellOcuipied = CheckIfCellOcuipied(point);
                countTries++;
            }
            bool NoItemOnCursor = !isCellOcuipied;
            return NoItemOnCursor;
        }
        public int GetAmountOfChaosIHaveInStash()
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            SmallChaosOrbStack.LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, SmallChaosOrbStack.ItemMatrix, 0.9, 200, 500, 400, 700);

            if (SmallChaosOrbStack.LocationPoint.X == -1 || SmallChaosOrbStack.LocationPoint.Y == -1)
            {
                return 0;
            }

            MouseActions.SetCursorPosProtected(SmallChaosOrbStack.LocationPoint.Y, SmallChaosOrbStack.LocationPoint.X);
            StashHandler stashHander = new StashHandler();
            var item = stashHander.CopyItem();
            return item.StackSize;
        }
        public void ReturnCurrencyBackToStash()
        {
            MouseAndKeyBoardActions.KeysPressing.PressCtrlDown();
            foreach (var Orb in OrbsInInventory)
            {
                MouseAndKeyBoardActions.MouseActions.ClickOnPoint(Orb.LocationPoint);
                Thread.Sleep(150);
                //MouseAndKeyBoardActions.MouseActions.ClickOnPoint(SmallChaosOrbStack.LocationPoint);
                //Thread.Sleep(150);
            }
            MouseAndKeyBoardActions.KeysPressing.ReleaseCtrlUp();
        }

        public void GetChaosStacksToTrade(int Cost)
        {
            int NumberStacks = newOrbLocationList.Count < (Cost / 10) ? newOrbLocationList.Count : (Cost / 10);
            m_Logger.Info($"NumberStacks = {NumberStacks} newOrbLocationList.Count = {newOrbLocationList.Count} OrbsInInventory.Count = {OrbsInInventory.Count}");

            for (int i = 0; i < NumberStacks; i++)
            {
                OrbVisual ChaosOrbStack = new OrbVisual("Chaos", $@"Orbs\{m_Configuration.Path}\ChaosOrb.jpg");
                ChaosOrbStack.LocationPoint = OrbsInInventory[i].LocationPoint;
                ChaosOrbStack.Amount = 10;
                OrbsForTrade.Add(ChaosOrbStack);
            }

            if (NumberStacks > 0)
                newOrbLocationList.RemoveRange(0, NumberStacks);

            int smallAmount = Cost % 10;
            if (smallAmount > 0)
            {
                Thread.Sleep(100);

                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                newOrbLocationList = Logistic.Handlers.Inventory.GetInventoryEmptyCell(Screen, 8);

                m_Logger.Info($"GetInventoryEmptyCell returned {newOrbLocationList.Count}");

                SplitOrbFromPointToPoint(OrbsInInventory[NumberStacks], newOrbLocationList[1], smallAmount);
                Thread.Sleep(100);

                OrbsForTrade.Add(OrbsInInventory[OrbsInInventory.Count - 1]);
            }
        }

        public void PutAmountOnTrade()
        {
            foreach (var Orb in OrbsForTrade)
            {
                Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(Orb.LocationPoint);
                Thread.Sleep(100);
            }
            Thread.Sleep(1000);
        }

        public void ClearChaosList()
        {
            OrbsInInventory.Clear();
        }

        public void updateemptycells()
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            newOrbLocationList = new List<Point>();
            newOrbLocationList = Logistic.Handlers.Inventory.GetInventoryEmptyCell(Screen, 8);
        }
    }
}
