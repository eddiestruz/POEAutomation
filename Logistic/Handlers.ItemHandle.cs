using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using MouseAndKeyBoardActions;

namespace Logistic
{
    public partial class Handlers
    {
        public class ItemHandle
        {
            private static readonly Object locker = new Object();

            public static void GetItemusingCtrlKey(Point ItemLocaiton)
            {
                lock (locker)
                {
                    KeysPressing.PressCtrlDown();
                    MouseActions.ClickOnPoint(ItemLocaiton);
                    Thread.Sleep(100);
                    KeysPressing.ReleaseCtrlUp();
                    Thread.Sleep(150);
                }
            }
            public static void SplitItemusingShiftKey(Point ItemLocaiton, Point WhereToSplit, int SplitAmount)
            {
                lock (locker)
                {
                    KeysPressing.PressShiftDown();
                    Thread.Sleep(100);
                    MouseActions.ClickOnPoint(ItemLocaiton);
                    Thread.Sleep(100);
                    KeysPressing.ReleaseShifUp();
                    Thread.Sleep(300);
                    SendKeys.SendWait(SplitAmount.ToString());
                    Thread.Sleep(150);
                    SendKeys.SendWait("{ENTER}");
                    Thread.Sleep(300);
                    MouseActions.ClickOnPoint(WhereToSplit);
                    Thread.Sleep(200);
                }

            }
        }
    }
}
