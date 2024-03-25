using ImageProcessing;
using ImageProcessing.ImagesConfig.Abstactrion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.ImagesConfig
{
    public class Configuration1920Window : Configuration1920
    {
        public override string Path => "1920Window";

        //public override ImageFinder IsStashOpenVerification => new ImageFinder($@"{Path}\IsStashOpenVerification.jpg", 190, 490, 40, 90);//V
        public override ImageFinder StashesDropDownArrow => new ImageFinder(StashDropDownImage, 620, 710, 80, 140); //V
        public override ImageFinder StashTabLoading => new ImageFinder(StashTabLoadingImage, 50, 300, 150, 550);//V
        public override ImageFinder ChatWindowOpen => new ImageFinder(ChatOpenImg, 0, 800, 400, 460);//V

        public override NotedPoints Points
        {
            get
            {
                if (m_Points == null)
                    m_Points = new NotedPoints1920Window();
                return m_Points;
            }
        }

        public override NotedImageBorders ImageBorders
        {
            get
            {
                if (m_ImageBorders == null)
                    m_ImageBorders = new NotedImageBorders1920Window();
                return m_ImageBorders;
            }
        }

    }
}
