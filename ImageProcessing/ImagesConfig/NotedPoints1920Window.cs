using System.Drawing;

namespace ImageProcessing.ImagesConfig
{
    public class NotedPoints1920Window : NotedPoints
    {
        public override Point StashTopScrollBar => new Point(150, 854);
        public override Point StashButtomScrollBar => new Point(754, 854);
        public override Point FirstStashOnSideBar => new Point(112, 715);

        public override int TradeOnSideBarHeight => 207;
        public override int TradeOnSideBarW => 315;

        public override int StashOnSideBarHeight => 23;
        public override int StashOnSideBarW => 735;

        public override int InventoryRowStart => 578; //v
        public override int InventoryColStart => 1310; //v
        public override int CellSize => 50; //v

        private int m_MidCell = 0;
        public override int MidCell
        {
            get
            {
                if (m_MidCell == 0)
                    m_MidCell = (CellSize - 2) / 2;
                return m_MidCell;
            }
        }

        public override int StashRowStart => 17;//v
        public override int StashColStart => 144;//v

        public override Point OnWorldMapAct9 => new Point(164, 370);

        public override Point OnWorldMapPart2 => new Point(135, 342);
    }
}