using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MouseAndKeyBoardActions
{
    public static class KeyBoardCodes
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;

        public const int KEYEVENTF_EXTENDEDKEY = 0x0001;

        public const int KEYEVENTF_KEYDOWN = 0x0000;
        public const int KEYEVENTF_KEYUP = 0x02;

        public const int VK_CONTROL = 0x11;
        public const int VK_SHIFT = 0x10;
        public const int VK_LCONTROL = 0xA2; //Left Control key code

        public const int VK_LAlt = 0xA4;

        public const int VK_LMouseBtn = 0x01;
        public const int VK_RMouseBtn = 0x02;
    }
}
