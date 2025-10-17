using MouseAndKeyBoardActions;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ManaFistBooster
{
    public class MouseListener
    {
        Thread _listenerThread;
        // Import necessary Win32 API for mouse input
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        const int VK_LBUTTON = 0x01; // Left mouse button virtual key code
        const int VK_RBUTTON = 0x02; // Right mouse button virtual key code
        const int VK_ESC = 0x1B;     // ESC key virtual key code

        public void CreateNewThread()
        {
            var _listenerThread = new Thread(StartListener);
            _listenerThread.Start();
        }

        public void StartListener()
        {
            while (true)
            {
                //if ((GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0)
                //{
                //    KeysPressing.MakeNotification(wParam,lParam,System.Windows.Forms.Keys.Left);
                //}

                //if ((GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0)
                //{
                //    KeysPressing.MakeNotification(wParam, lParam, System.Windows.Forms.Keys.Right);

                //}

                Thread.Sleep(10);
            }
        }
    }
}
