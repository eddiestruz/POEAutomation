using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MouseAndKeyBoardActions
{
    public class KeysPressing : KeysActions
    {
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        const int VK_LBUTTON = 0x01; // Left mouse button virtual key code
        const int VK_RBUTTON = 0x02; // Right mouse button virtual key code

        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;

        [STAThread]
        public void StartKeysListening()
        {
            _keyboardProc = HookCallback;
            _mouseProc = HookCallback;
            keepAliveProc1 = _keyboardProc;

            new Thread(() =>
                {
                    Thread.CurrentThread.IsBackground = true;
                    StartPressKey();
                }).Start();
        }

        [STAThread]
        private void StartPressKey()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            _hookID = SetHook(_keyboardProc);
            _mouseHookID = SetHook(_mouseProc);
            Application.Run();
            UnhookWindowsHookEx(_hookID);
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            var NextHook = CallNextHookEx(_hookID, nCode, wParam, lParam);
            Keys key = (Keys)Marshal.ReadInt32(lParam);

            if (IsAKeyPressedCode(wParam))
                NotifyOnKeyPress(key, lParam, wParam);

            else if (IsAKeyReleasedCode(wParam))
                NotifyOnKeyRelease(key, lParam, wParam);

            if ((GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0)
            {
                if (wParam == (IntPtr)WM_LBUTTONDOWN)
                    NotifyOnKeyPress(Keys.LButton, lParam, wParam);
                if (wParam == (IntPtr)WM_LBUTTONUP)
                    NotifyOnKeyRelease(Keys.LButton, lParam, wParam);
            }

            if ((GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0)
            {
                //if (wParam == (IntPtr)WM_RBUTTONDOWN)
                //    NotifyOnKeyPress(Keys.RButton, lParam, wParam);
                if (wParam == (IntPtr)WM_RBUTTONUP)
                {
                    NotifyOnKeyPress(Keys.RButton, lParam, wParam);

                    new Thread(() =>
                    {
                        Thread.Sleep(100);
                        Thread.CurrentThread.IsBackground = true;
                        NotifyOnKeyRelease(Keys.RButton, lParam, wParam);
                    }).Start();
                }
            }

            return NextHook;
        }

        public bool IsAKeyPressedCode(IntPtr wParam)
        {
            return (long)wParam == 256;
        }

        public bool IsAKeyReleasedCode(IntPtr wParam)
        {
            return (long)wParam == 257;
        }

        public static bool IsAKeyReleasedCodeStatic(IntPtr wParam)
        {
            return (long)wParam == 257;
        }
    }
}
