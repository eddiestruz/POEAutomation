using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POEAutomation
{
    class MouseActions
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
            ClickOnPoint(Location.Y+ Addon, Location.X+ Addon);
        }
        public static void ClickOnPoint(Point Location)
        {
            ClickOnPoint(Location.Y, Location.X);
        }
        public static void ClickOnPoint(int W, int H)
        {
            if (Program.IsProgWorking && H != -1 && W != -1)
            {
                SetCursorPosProtected(W, H);
                Thread.Sleep(30);
                DoClickMouse((uint)W, (uint)H);
            }
        }
        public static void ScrollDown(int ScrollTimes)
        {
            if (Program.IsProgWorking)
            {
                for (int i = 0; i < ScrollTimes; i++)
                {
                    SendKeys.SendWait("{PGDN}");
                    Thread.Sleep(50);
                }
            }
        }
        public static void ScrollUp(int ScrollTimes)
        {
            if (Program.IsProgWorking)
            {
                for (int i = 0; i < ScrollTimes; i++)
                {
                    SendKeys.SendWait("{PGUP}");
                    Thread.Sleep(10);
                }
            }
        }
        public static void SetCursorPosProtected(int X, int Y)
        {
            if (Program.IsProgWorking && Y != -1 && X != -1)
                SetCursorPos(X, Y);
        }
        public static void RightClickOnPoint(Point Location)
        {
            RightClickOnPoint(Location.Y, Location.X);
        }
        public static void RightClickOnPoint(int X, int Y)
        {
            if (Program.IsProgWorking && Y != -1 && X != -1)
            {
                SetCursorPosProtected(X, Y);
                Thread.Sleep(30);
                DoRightClickMouse((uint)X, (uint)Y);
            }
        }

        static void DoClickMouse(uint X, uint Y)
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, X, Y, 0, 0);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_LEFTUP, X, Y, 0, 0);

        }
        static void DoRightClickMouse(uint X, uint Y)
        {
            mouse_event(MOUSEEVENTF_RIGHTDOWN, X, Y, 0, 0);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_RIGHTUP, X, Y, 0, 0);

        }

    }
}
