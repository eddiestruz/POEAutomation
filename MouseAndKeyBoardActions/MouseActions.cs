using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MouseAndKeyBoardActions
{
    public class MouseActions
    {
        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);
        //Mouse actions
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;
        private const int MOUSEEVENTF_RIGHTDOWN = 0x08;
        private const int MOUSEEVENTF_RIGHTUP = 0x10;

        //public static void InitializeFactor()
        //{
        //    var config = ConfigurationResolutionFactory.GetInstance();

        //    switch (config.Path)
        //    {
        //        case "1680":
        //            m_ResolutionFactorH = 1;
        //            m_ResolutionFactorW = 1;
        //            break;
        //        case "1920":
        //            m_ResolutionFactorH = 1.14;
        //            m_ResolutionFactorW = 1.023;
        //            break;
        //        case "4k":
        //            m_ResolutionFactorH = 1;    //2.28;
        //            m_ResolutionFactorW = 1;  //2.056;
        //            break;
        //        default:
        //            m_ResolutionFactorH = 2.28;
        //            m_ResolutionFactorW = 2.056;
        //            break;
        //    }
        //}

        public static void DoubleClickOnPoint(Point Location, int YAddon, int XAddon)
        {
            ClickOnPoint(Location.Y + YAddon, Location.X + XAddon);
            Thread.Sleep(50);
            ClickOnPoint(Location.Y + YAddon, Location.X + XAddon);
        }

        public static void DoubleClickOnPoint(Point Location, int Addon)
        {
            ClickOnPoint(Location.Y + Addon, Location.X + Addon);
            Thread.Sleep(50);
            ClickOnPoint(Location.Y + Addon, Location.X + Addon);
        }

        public static void DoubleClickOnPoint(Point Location)
        {
            ClickOnPoint(Location.Y, Location.X);
            Thread.Sleep(50);
            ClickOnPoint(Location.Y, Location.X);
        }

        public static void DoubleClickOnPoint(int X, int Y)
        {
            ClickOnPoint(X, Y);
            Thread.Sleep(50);
            ClickOnPoint(X, Y);
        }

        public static void ClickOnPoint(Point Location, int YAddon, int XAddon)
        {
            ClickOnPoint(Location.Y + YAddon, Location.X + XAddon);
        }

        public static void ClickOnPoint(Point Location, int Addon)
        {
            ClickOnPoint(Location.Y + Addon, Location.X + Addon);
        }

        public static void ClickOnPoint(Point Location)
        {
            ClickOnPoint(Location.Y, Location.X);
        }

        public static void ClickOnPoint(int X, int Y)
        {
            if (Y != -1 && X != -1)
            {
                SetCursorPosProtected(X, Y);
                Thread.Sleep(30);
                DoClickMouse((uint)X, (uint)Y);
            }
        }

        public static void ScrollDown(int ScrollTimes)
        {
            for (int i = 0; i < ScrollTimes; i++)
            {
                KeysPressing.SendKeys("{PGDN}");
                Thread.Sleep(50);
            }
        }

        public static void ScrollUp(int ScrollTimes)
        {
            for (int i = 0; i < ScrollTimes; i++)
            {
                KeysPressing.SendKeys("{PGUP}");
                Thread.Sleep(10);
            }
        }

        public static void SetCursorPosProtected(Point Location)
        {
            SetCursorPosProtected(Location.Y, Location.X);
        }

        public static void SetCursorPosProtected(int X, int Y)
        {
            if (Y != -1 && X != -1)
                SetCursorPos((int)(X ), (int)(Y ));
        }

        public static void RightClickOnPoint(Point Location)
        {
            RightClickOnPoint(Location.Y, Location.X);
        }

        public static void RightClickOnPoint(int X, int Y)
        {
            if (Y != -1 && X != -1)
            {
                SetCursorPosProtected(X, Y);
                Thread.Sleep(30);
                DoRightClickMouse((uint)X, (uint)Y);
            }
        }

        static void DoClickMouse(uint X, uint Y)
        {
            uint Xconverted = (uint)(X );
            uint Yconverted = (uint)(Y );

            mouse_event(MOUSEEVENTF_LEFTDOWN, Xconverted, Yconverted, 0, 0);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_LEFTUP, Xconverted, Yconverted, 0, 0);

        }

        static void DoRightClickMouse(uint X, uint Y)
        {
            uint Xconverted = (uint)(X);
            uint Yconverted = (uint)(Y);

            mouse_event(MOUSEEVENTF_RIGHTDOWN, Xconverted, Yconverted, 0, 0);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_RIGHTUP, Xconverted, Yconverted, 0, 0);
        }
    }
}

