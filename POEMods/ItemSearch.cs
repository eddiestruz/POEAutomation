using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POEMods
{
    public class ItemsSearch
    {
        public static POEMods.ModsList ModsList = new POEMods.ModsList();
        public static List<string> PMessageList = new List<string>();
        public static string SoundPlayName = "";
        public static Object locker = new Object();
        public static void StartSearchingItemFull()
        {
            ItemsSearch.ModsList = Data.GetAllWeaponModsToModList();
        }
    }
}
