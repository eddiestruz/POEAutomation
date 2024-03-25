using ImageProcessing;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistic
{
    public class TradeWindow
    {
        private const int lowerPixelColorTreshold = 11;

        public bool[,] TradeWindowSellerMap;

        public bool IsAllEmpty { get; set; }

        IImageConfigurationResolution m_Config;

        int ColStart;
        int RowStart;

        public TradeWindow(string resolutionName)
        {
            m_Config = ConfigurationResolutionFactory.GetInstance(resolutionName);

            RowStart = m_Config.Points.TradeOnSideBarHeight;
            ColStart = m_Config.Points.TradeOnSideBarW; 
        }

        public void UpdateTradeWindowSellerBoolMap(Color[,] Screen)
        {
            TradeWindowSellerMap = new bool[5, 12];
            IsAllEmpty = true;
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 12; j++)
                {
                    TradeWindowSellerMap[i, j] = CheckIfCellContainItemTradeWindow(Screen, i, j);
                    IsAllEmpty = false;
                }
        }

        public Point getPointLocation(int Row, int Col)
        {
            return new Point(ColStart + Col * m_Config.Points.CellSize + m_Config.Points.MidCell, RowStart + Row * m_Config.Points.CellSize + m_Config.Points.MidCell);
        }

        public List<Point> GetAllNoneEmptyCellLocation()
        {
            List<Point> noneEmptyPointsLocation = new List<Point>();
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 12; j++)
                    if (TradeWindowSellerMap[i, j])
                        noneEmptyPointsLocation.Add(getPointLocation(i, j));
            return noneEmptyPointsLocation;
        }

        public Point GetNoneEmptyCellLocation()
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 12; j++)
                    if (TradeWindowSellerMap[i, j])
                        return getPointLocation(i, j);
            return new Point(-1, -1);
        }

        private bool CheckIfCellContainItemTradeWindow(Color[,] InventoryScreen, int Row, int Col)
        {
            Color CenterCellPixel = InventoryScreen[RowStart + Row * m_Config.Points.CellSize + m_Config.Points.MidCell, ColStart + Col * m_Config.Points.CellSize + m_Config.Points.MidCell];
            Color UperCellPixel = InventoryScreen[RowStart + Row * m_Config.Points.CellSize + 12, ColStart + Col * m_Config.Points.CellSize + m_Config.Points.MidCell];
            Color DownCellPixel = InventoryScreen[RowStart + Row * m_Config.Points.CellSize + 29, ColStart + Col * m_Config.Points.CellSize + m_Config.Points.MidCell];
            Color LeftCellPixel = InventoryScreen[RowStart + Row * m_Config.Points.CellSize + m_Config.Points.MidCell, ColStart + Col * m_Config.Points.CellSize + 12];
            Color RightCellPixel = InventoryScreen[RowStart + Row * m_Config.Points.CellSize + m_Config.Points.MidCell, ColStart + Col * m_Config.Points.CellSize + 28];

            if (CheckIfPixelBelowTreshold(CenterCellPixel) &&
                  CheckIfPixelBelowTreshold(UperCellPixel) &&
                  CheckIfPixelBelowTreshold(DownCellPixel) &&
                  CheckIfPixelBelowTreshold(LeftCellPixel) &&
                  CheckIfPixelBelowTreshold(RightCellPixel))
            {
                return false;
            }

            return true;
        }

        private static bool CheckIfPixelBelowTreshold(Color cellPixel)
        {
            return cellPixel.R <= lowerPixelColorTreshold && cellPixel.G <= lowerPixelColorTreshold && cellPixel.B <= lowerPixelColorTreshold;
        }
    }
}
