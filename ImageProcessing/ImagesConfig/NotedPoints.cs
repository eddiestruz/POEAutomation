using System.Drawing;

namespace ImageProcessing.ImagesConfig
{
    public class NotedPoints
    {
        //new Point(H, W);
        public virtual Point StashTopScrollBar => new Point(150, 854);
        public virtual Point StashButtomScrollBar => new Point(771, 854);

        public virtual Point FirstStashOnSideBar => new Point(112, 715);

        public virtual Point OnWorldMapAct8 => new Point(164, 310);
        public virtual Point OnWorldMapAct9 => new Point(164, 375);

        public virtual Point WayPointAfterEnterArea => new Point(458, 943);

        public virtual Point OnWorldMapPart2 => new Point(135, 310);
        public virtual Point onWorldMapBloodEquadact => new Point(505,261);
        public virtual Point onWorldMapSarn => new Point(416, 323);
        
        public virtual int TradeOnSideBarHeight => 207;
        public virtual int TradeOnSideBarW => 315;

        public virtual int StashOnSideBarHeight => 23;
        public virtual int StashOnSideBarW => 735;

        public virtual int InventoryRowStart => 589;
        public virtual int InventoryColStart => 1273;
        public virtual int CellSize => 53;

        private int m_MidCell = 0;
        public virtual int MidCell
        {
            get
            {
                if (m_MidCell == 0)
                    m_MidCell = (CellSize - 2) / 2;
                return m_MidCell;
            }
        }

        public virtual int StashRowStart => 19;
        public virtual int StashColStart => 130;

        public virtual int aaaa => 20;
        



    }
}