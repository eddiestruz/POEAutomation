using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace POEAutomation
{
 
    //class KeysPressing
    //{
    //    private const int WH_KEYBOARD_LL = 13;
    //    private const int WM_KEYDOWN = 0x0100;
    //    private static LowLevelKeyboardProc _proc = HookCallback;
    //    private static IntPtr _hookID = IntPtr.Zero;



    //    public const uint KEYEVENTF_KEYUP = 0x02;
    //    public const uint VK_CONTROL = 0x11;


    //    public static bool IsJustPressed = false;
    //    public static Object thisLock = new Object();
    //    [DllImport("user32.dll", SetLastError = true)]
    //    static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
    //    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    //    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

    //    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    //    [return: MarshalAs(UnmanagedType.Bool)]
    //    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    //    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    //    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    //    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    //    private static extern IntPtr GetModuleHandle(string lpModuleName);

    //    [DllImport("user32.dll")]
    //    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    //    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
    //    public static void PressCtrlDown()
    //    {
    //        keybd_event(0x11, 0, 0, 0);
    //    }
    //    public static void ReleaseCtrlUp()

    //    {
    //        keybd_event(0x11, 0, 0x02, 0);
    //    }
           
    //    [STAThread]
    //    public static void StartPressKeyInNewThread()
    //    {
    //        new Thread(() =>
    //        {
    //            Thread.CurrentThread.IsBackground = true;
    //            KeysPressing.StartPressKey();
    //        }).Start();
    //    }
    //    [STAThread]
    //    public static void StartPressKey()
    //    {

    //        Application.EnableVisualStyles();
    //        Application.SetCompatibleTextRenderingDefault(false);

    //        _hookID = SetHook(_proc);
    //        Application.Run();

    //        UnhookWindowsHookEx(_hookID);
    //    }

    //    private static IntPtr SetHook(LowLevelKeyboardProc proc)
    //    {
    //        using (Process curProcess = Process.GetCurrentProcess())
    //        using (ProcessModule curModule = curProcess.MainModule)
    //        {
    //            return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
    //        }
    //    }

    //    private static void ToggleCapsLock()
    //    {
    //        const int KEYEVENTF_EXTENDEDKEY = 0x1;
    //        const int KEYEVENTF_KEYUP = 0x2;

    //        UnhookWindowsHookEx(_hookID);
    //        keybd_event(0x14, 0x45, KEYEVENTF_EXTENDEDKEY, (UIntPtr)0);
    //        keybd_event(0x14, 0x45, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, (UIntPtr)0);
    //        _hookID = SetHook(_proc);
    //    }

    //    private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    //    {

    //        Combos.DoCombo(lParam);
    //        return CallNextHookEx(_hookID, nCode, wParam, lParam);
    //    }
    //}
    //public class KeyCombo
    //{
    //    public Char Key;
    //    public string Combo = "";
    //}
    //public class Combos
    //{
    //    static bool ZugOPered = true;
    //    static bool IsActivated = true;

    //    public static void DoCombo(IntPtr lParam)
    //    {
    //        if (CheckIfActiveOrPaused(Marshal.ReadInt32(lParam)))
    //            FlaskComboCheckAndExecute(lParam);
    //        //HaxballCombo(key);

    //    }
    //    public static void FlaskComboCheckAndExecute(IntPtr lParam)
    //    {

    //        Keys key = (Keys)Marshal.ReadInt32(lParam);
    //        if (key == Keys.P)
    //        {
    //            if (ZugOPered == true)
    //            {
    //                ZugOPered = false;
    //                lock (KeysPressing.thisLock)
    //                {
    //                    Program.IsProgWorking = !Program.IsProgWorking;
    //                    Thread.Sleep(100);
    //                }
    //            }
    //            else
    //                ZugOPered = true;
    //        }
    //    }
    //    public static bool CheckIfActiveOrPaused(int KeyVal)
    //    {
    //        if (KeyVal == 164)
    //            IsActivated = false;
    //        if (KeyVal == 162)
    //            IsActivated = true;
    //        return IsActivated;
    //    }

    //    public static void HaxComboDragBallUp()
    //    {

    //    }
    //}

}
