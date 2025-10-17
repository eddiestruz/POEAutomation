//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Runtime.InteropServices;
//using System.Threading;
//using System.Windows.Forms;

//namespace MouseAndKeyBoardActions
//{
//    public class KeysPressing : EventsHandler.Observer
//    {
//        private static LowLevelKeyboardProc _proc;
//        private LowLevelKeyboardProc keepAliveProc1;

//        private delegate void keepAliveProc();

//        private static IntPtr _hookID = IntPtr.Zero;

//        private const int WH_KEYBOARD_LL = 13;
//        private const int WM_KEYDOWN = 0x0100;

//        public const int KEYEVENTF_EXTENDEDKEY = 0x0001;

//        public const int KEYEVENTF_KEYDOWN = 0x0000;
//        public const int KEYEVENTF_KEYUP = 0x02;

//        public const int VK_CONTROL = 0x11;
//        public const int VK_SHIFT = 0x10;
//        public const int VK_LCONTROL = 0xA2; //Left Control key code

//        public const int VK_LAlt = 0xA4;

//        public const int VK_LMouseBtn = 0x01; // Left mouse button virtual key code
//        public const int VK_RMouseBtn  = 0x02;  // Right mouse button virtual key code

//        public static bool IsJustPressed = false;
//        public static Object thisLock = new Object();
//        [DllImport("user32.dll", SetLastError = true)]
//        static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
//        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
//        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

//        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
//        [return: MarshalAs(UnmanagedType.Bool)]
//        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

//        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
//        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

//        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
//        private static extern IntPtr GetModuleHandle(string lpModuleName);

//        [DllImport("user32.dll")]
//        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

//        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

//        static extern short GetAsyncKeyState(int vKey);

//        public static int tempCounter = 0;
//        public static List<IntPtr> tempIntPtr = new List<IntPtr>();

//        [STAThread]
//        public void StartKeysListening()
//        {
//            _proc = HookCallback;
//            keepAliveProc1 = _proc;

//            new Thread(() =>
//                {
//                    Thread.CurrentThread.IsBackground = true;
//                    StartPressKey();
//                }).Start();
//        }
//        [STAThread]
//        private void StartPressKey()
//        {
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);
//            _hookID = SetHook(_proc);

//            Application.Run();
//            UnhookWindowsHookEx(_hookID);
//        }

//        public static void PressWindowUpKeys()
//        {
//            KeyDown(Keys.LWin);
//            KeyDown(Keys.Up);
//            KeyUp(Keys.LWin);
//            KeyUp(Keys.Up); 
//            keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYDOWN, 0);
//            keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYUP, 0);
//        }

//        public static void KeyDown(Keys vKey)
//        {
//            keybd_event((byte)vKey, 0, KEYEVENTF_EXTENDEDKEY, 0);
//        }

//        public static void KeyUp(Keys vKey)
//        {
//            keybd_event((byte)vKey, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, 0);
//        }


//        public static void PressRightMouseBtnDown()
//        {
//            keybd_event(VK_RMouseBtn, 0, KEYEVENTF_KEYDOWN, 0);
//        }

//        public static void ReleaseRightMouseBtnUp()
//        {
//            keybd_event(VK_RMouseBtn, 0, KEYEVENTF_KEYUP, 0);
//        }

//        public static void PressLeftMouseBtnDown()
//        {
//            keybd_event(VK_LMouseBtn, 0, KEYEVENTF_KEYDOWN, 0);
//        }
//        public static void ReleaseLeftMouseBtnUp()
//        {
//            keybd_event(VK_LMouseBtn, 0, KEYEVENTF_KEYUP, 0);
//        }
//        public static void PressAltDown()
//        {
//            keybd_event(VK_LAlt, 0, KEYEVENTF_KEYDOWN, 0);
//        }
//        public static void ReleaseAltUp()
//        {
//            keybd_event(VK_LAlt, 0, KEYEVENTF_KEYUP, 0);
//        }

//        public static void PressCtrlDown()
//        {
//            keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYDOWN, 0);
//        }

//        public static void ReleaseCtrlUp()
//        {
//            keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYUP, 0);
//        }

//        public static void PressShiftDown()
//        {
//            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYDOWN, 0);
//        }
//        public static void ReleaseShifUp()
//        {
//            keybd_event(VK_SHIFT, 0, KEYEVENTF_KEYUP, 0);
//        }
//        public static void ReleaseCapsLock()
//        {
//            keybd_event(0x14, 0x45, KEYEVENTF_EXTENDEDKEY, (UIntPtr)0);
//            keybd_event(0x14, 0x45, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, (UIntPtr)0);
//        }
//        public static void PressReleaseKeys()
//        {
//            ReleaseCtrlUp();
//        }
//        private IntPtr SetHook(LowLevelKeyboardProc proc)
//        {
//            using (Process curProcess = Process.GetCurrentProcess())
//            using (ProcessModule curModule = curProcess.MainModule)
//            {
//                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
//            }
//        }


//        //KeyBord listener
//        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
//        {
//            var NextHook = CallNextHookEx(_hookID, nCode, wParam, lParam);
//            Keys key = (Keys)Marshal.ReadInt32(lParam);

//            if (IsAKeyPressedCode(wParam))
//                NotifyOnKeyPress(key, lParam, wParam);
//            else if (IsAKeyReleasedCode(wParam))
//                NotifyOnKeyRelease(key, lParam, wParam);

//            if ((GetAsyncKeyState(VK_LMouseBtn) & 0x8000) != 0)
//            {
//                Console.WriteLine("Left mouse button clicked.");
//            }

//            if ((GetAsyncKeyState(VK_RMouseBtn) & 0x8000) != 0)
//            {
//                Console.WriteLine("Right mouse button clicked.");
//            }

//            return NextHook;
//        }

//        public static void SendKeys(string KeyString)
//        {
//            int counter = 0;
//            bool isPressed = false;

//            while (!isPressed && counter < 3)
//            {
//                try
//                {
//                    System.Windows.Forms.SendKeys.SendWait(KeyString);
//                    isPressed = true;
//                }
//                catch (Exception)
//                {
//                    Thread.Sleep(300);
//                    counter++;
//                }
//            }
//        }

//        public static void SendMessageUsingClipBoard(string message)
//        {
//            Clipboard.SetDataObject(message, true, 10, 100);
//            //Clipboard.Clear();  // Always clear the clipboard first
//            //Clipboard.SetText(message);

//            SendCopyPastProtected();
//        }

//        private static void SendCopyPastProtected()
//        {
//            int counter = 0;
//            bool isPressed = false;
//            while (!isPressed && counter <= 5)
//            {
//                try
//                {
//                    System.Windows.Forms.SendKeys.SendWait("^v");  // Paste
//                    isPressed = true;
//                }
//                catch (Exception)
//                {
//                    Thread.Sleep(300);
//                    counter++;
//                }
//            }
//        }

//        public bool IsAKeyPressedCode(IntPtr wParam)
//        {
//            return (long)wParam == 256;
//        }

//        public bool IsAKeyReleasedCode(IntPtr wParam)
//        {
//            return (long)wParam == 257;
//        }

//        public static bool IsAKeyReleasedCodeStatic(IntPtr wParam)
//        {
//            return (long)wParam == 257;
//        }


//    }
//}
