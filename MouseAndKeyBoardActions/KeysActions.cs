using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MouseAndKeyBoardActions
{
    public class KeysActions : KeysPressingBase
    {
        protected delegate void keepAliveProc();
        protected static IntPtr _hookID = IntPtr.Zero;
        protected static IntPtr _mouseHookID = IntPtr.Zero;
        public static Object thisLock = new Object();

        public static int tempCounter = 0;
        public static List<IntPtr> tempIntPtr = new List<IntPtr>();

        public static void PressWindowUpKeys()
        {
            KeyDown(Keys.LWin);
            KeyDown(Keys.Up);
            KeyUp(Keys.LWin);
            KeyUp(Keys.Up); 
            keybd_event(KeyBoardCodes.VK_LCONTROL, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
            keybd_event(KeyBoardCodes.VK_LCONTROL, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }

        public static void KeyDown(Keys vKey)
        {
            keybd_event((byte)vKey, 0, KeyBoardCodes.KEYEVENTF_EXTENDEDKEY, 0);
        }

        public static void KeyUp(Keys vKey)
        {
            keybd_event((byte)vKey, 0, KeyBoardCodes.KEYEVENTF_EXTENDEDKEY | KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }


        public static void PressRightMouseBtnDown()
        {
            keybd_event(KeyBoardCodes.VK_RMouseBtn, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
        }

        public static void ReleaseRightMouseBtnUp()
        {
            keybd_event(KeyBoardCodes.VK_RMouseBtn, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }

        public static void PressLeftMouseBtnDown()
        {
            keybd_event(KeyBoardCodes.VK_LMouseBtn, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
        }
        public static void ReleaseLeftMouseBtnUp()
        {
            keybd_event(KeyBoardCodes.VK_LMouseBtn, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }
        public static void PressAltDown()
        {
            keybd_event(KeyBoardCodes.VK_LAlt, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
        }
        public static void ReleaseAltUp()
        {
            keybd_event(KeyBoardCodes.VK_LAlt, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }

        public static void PressCtrlDown()
        {
            keybd_event(KeyBoardCodes.VK_LCONTROL, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
        }

        public static void ReleaseCtrlUp()
        {
            keybd_event(KeyBoardCodes.VK_LCONTROL, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }

        public static void PressShiftDown()
        {
            keybd_event(KeyBoardCodes.VK_SHIFT, 0, KeyBoardCodes.KEYEVENTF_KEYDOWN, 0);
        }

        public static void ReleaseShifUp()
        {
            keybd_event(KeyBoardCodes.VK_SHIFT, 0, KeyBoardCodes.KEYEVENTF_KEYUP, 0);
        }

        public static void ReleaseCapsLock()
        {
            keybd_event(0x14, 0x45, KeyBoardCodes.KEYEVENTF_EXTENDEDKEY, (UIntPtr)0);
            keybd_event(0x14, 0x45, KeyBoardCodes.KEYEVENTF_EXTENDEDKEY | KeyBoardCodes.KEYEVENTF_KEYUP, (UIntPtr)0);
        }

        public static void PressReleaseKeys()
        {
            ReleaseCtrlUp();
        }

        public static void SendKeys(string KeyString)
        {
            int counter = 0;
            bool isPressed = false;

            while (!isPressed && counter < 3)
            {
                try
                {
                    System.Windows.Forms.SendKeys.SendWait(KeyString);
                    isPressed = true;
                }
                catch (Exception)
                {
                    Thread.Sleep(300);
                    counter++;
                }
            }
        }

        public static void SendMessageUsingClipBoard(string message)
        {
            Clipboard.SetDataObject(message, true, 10, 100);
            //Clipboard.Clear();  // Always clear the clipboard first
            //Clipboard.SetText(message);

            SendCopyPastProtected();
        }

        private static void SendCopyPastProtected()
        {
            int counter = 0;
            bool isPressed = false;
            while (!isPressed && counter <= 5)
            {
                try
                {
                    System.Windows.Forms.SendKeys.SendWait("^v"); // Paste
                    isPressed = true;
                }
                catch (Exception)
                {
                    Thread.Sleep(300);
                    counter++;
                }
            }
        }
    }
}
