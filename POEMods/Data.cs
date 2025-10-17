using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using SeleniumProj;
using OpenQA.Selenium;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using System.Globalization;

namespace POEMods
{
    public class Data
    {
        public static ModsList theModsList = GetAllWeaponModsToModList();

        public static ModsList GetAllWeaponModsToModList()
        {
            string MyJsonFromFile = Data.GetAllWeaponModsFromFile();
            ModsList OneHandedWeaponMods = new ModsList();
            foreach (var item in Newtonsoft.Json.Linq.JObject.Parse(MyJsonFromFile)["PrefixList"])
                OneHandedWeaponMods.PrefixList.Add(new Mod(item["FullMod"].ToString()));
            foreach (var item in Newtonsoft.Json.Linq.JObject.Parse(MyJsonFromFile)["SuffixList"])
                OneHandedWeaponMods.SuffixList.Add(new Mod(item["FullMod"].ToString()));

            return OneHandedWeaponMods;
        }

        public static void GetAllWeaponModsToFile()
        {
            ModsList FullModsList = new ModsList("http://poeaffix.net/1h-wand.html#/");

            List<string> ItemsList = GetItemsList();
            // FullModsList.AddIfNotInList("http://poeaffix.net/1h-claw.html"); 

            foreach (var item in ItemsList)
            {
                FullModsList.AddIfNotInList("http://poeaffix.net/" + item);
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string MyJson = serializer.Serialize(FullModsList);
            string startupPath = System.IO.Directory.GetCurrentDirectory();
            System.IO.File.WriteAllText(startupPath + @"\Data\AllWeaponMods.txt", MyJson);
        }
        public static string GetAllWeaponModsFromFile()
        {
            string MyJsonFromFile = "";
            try
            {
                string startupPath = System.IO.Directory.GetCurrentDirectory();
                using (StreamReader r = new StreamReader(startupPath + @"\Data\AllWeaponMods.txt"))
                {
                    MyJsonFromFile = r.ReadToEnd();
                }
            }
            catch (Exception)
            {
            }

            return MyJsonFromFile;
        }

        public static void MakeaCopy()
        {
            SendKeys.SendWait("^(c)");
            Thread.Sleep(100);
        }

        public static string GetTextFromClipBoard()
        {
            return Clipboard.GetText();
        }
        public static ItemMods GetDataOfCopiedItem(string ClipBoardTxt)
        {
            ItemMods TheItem = ItemMods.GetItemModsValuesAndTiersFromCopyPast(ClipBoardTxt);
            return TheItem;
        }
        public static List<string> GetItemsList()
        {
            List<string> ItemsName = new List<string>  {
            "1h-axe.html",
            "1h-claw.html",
            "1h-dagger.html",
            "1h-mace.html" ,
            "1h-sceptre.html",
            "1h-sword.html",
            "1h-wand.html",

            "2h-axe.html",
            "2h-bow.html",
            "2h-mace.html",
            "2h-staff.html",
            "2h-sword.html",
            "2h-fish.html",

            "ch-ar.html",
            "ch-ev.html",
            "ch-es.html",
            "ch-ares.html",
            "ch-arev.html",
            "ch-eves.html",
            "ch-garb.html",

            "hm-ar.html",
            "hm-ev.html",
            "hm-es.html",
            "hm-ares.html",
            "hm-arev.html",
            "hm-eves.html",
            "hm-enchant.html",
            "gl-ar.html",
            "gl-ev.html",
            "gl-es.html" ,
            "gl-ares.html",

            "gl-arev.html",
            "gl-eves.html",
            "gl-enchant.html",
            "bt-ar.html",

            "bt-ev.html",
            "bt-es.html",
            "bt-ares.html",
            "bt-arev.html",
            "gl-enchant.html",

            "sh-ar.html",
            "sh-ev.html",
            "sh-es.html",

            "sh-ares.html",
            "sh-arev.html",
            "sh-eves.html",

            "ac-amulet.html",
            "ac-belt.html",
            "ac-ring.html",
            "ac-quiver.html",
            "ac-flask.html",

             "../jw-cobalt.html",
             "../jw-crimson.html",
             "../jw-viridian.html",
             "jw-murderous.html",
             "jw-searching.html",
             "jw-hypnotic.html",
             "jw-ghastly.html",
             "../jw-all.html"

            // maps = "ot-map.html"
            // strongbox "ot-box.html"
              };

            return ItemsName;
        }
    }
    public class ModsList
    {
        public List<Mod> PrefixList = new List<Mod>();
        public List<Mod> SuffixList = new List<Mod>();
        public static string ChromDrivePath = System.IO.Directory.GetCurrentDirectory() + @"\Data";
        public ModsList(string URL)
        {
            //"returtext":"returattribute":

            Web3Functions.OpenBrowser(URL, "");

            string Prefixes = (string)Web3Functions.ActivateObject(MainTest.Params.driver, "", "id", "left", "returtext", "", "");
            string[] PrefixesArr = Prefixes.Replace("\n", "").Replace("#", "").Split('\r');

            foreach (var item in PrefixesArr)
                if (item != "")
                    PrefixList.Add(new Mod(item));

            string Suffixes = (string)Web3Functions.ActivateObject(MainTest.Params.driver, "", "id", "right", "returtext", "", "");
            string[] SuffixesArr = Suffixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in SuffixesArr)
                if (item != "")
                    SuffixList.Add(new Mod(item));
            Web3Functions.CloseBrowser("0");
        }
        public ModsList(string Prefixes, string Suffixes)
        {
            //"returtext":"returattribute":
            string[] PrefixesArr = Prefixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in PrefixesArr)
                if (item != "")
                    PrefixList.Add(new Mod(item));
            string[] SuffixesArr = Suffixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in SuffixesArr)
                if (item != "")
                    SuffixList.Add(new Mod(item));
        }
        public ModsList()
        {
        }
        public void AddIfNotInList(string Prefixes, string Suffixes)
        {
            string[] PrefixesArr = Prefixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in PrefixesArr)
                if (item != "" && IsModInList(item, PrefixList) == false)
                    PrefixList.Add(new Mod(item));
            string[] SuffixesArr = Suffixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in SuffixesArr)
                if (item != "" && IsModInList(item, SuffixList) == false)
                    SuffixList.Add(new Mod(item));
        }
        public bool AddModToItemSummaryifPref(int i, string Mod, ref ItemMods TheItem)
        {
            if (Mod.Contains(" during effect"))
                Mod = Mod.Replace(" during effect", "");
            if (Mod.Contains("as Extra Chaos Damage "))
                Mod = Mod.Replace("as Extra Chaos Damage ", "as Extra Chaos Damage");

            foreach (var item in PrefixList)
            {
                //  if (item.FullMod.IndexOf(Mod) > -1 && item.FullMod.IndexOf("/") == -1)
                if (item.FullMod == Mod && item.FullMod.IndexOf("/") == -1)
                //if (item.FullMod.Contains(Mod))
                {
                    TheItem = ModsConfig.ConfigureMode(i, Mod, ref TheItem);
                    return true;
                }
            }
            return false;
        }
        public bool IsModInList(string item, List<Mod> PrefixList)
        {
            foreach (var itemInList in PrefixList)
                if (item == itemInList.FullMod)
                    return true;
            return false;
        }
        public bool AddModToItemSummaryifSuffix(int i, string Mod, ref ItemMods TheItem)
        {
            foreach (var item in SuffixList)
            {
                if (item.FullMod.IndexOf(Mod) > -1 && item.FullMod.IndexOf("/") == -1)
                //if (item.FullMod.Contains(Mod) && item.FullMod.IndexOf("/") == -1)
                {
                    TheItem = ModsConfig.ConfigureMode(i, Mod, ref TheItem);
                    return true;

                }
            }
            return false;
        }
        public string AddModToItemSummary(int i, string StaticMod, ref ItemMods TheItem)
        {
            bool isFound;

            isFound = AddModToItemSummaryifPref(i, StaticMod, ref TheItem);
            if (isFound == true)
                return "Prefix";
            isFound = AddModToItemSummaryifSuffix(i, StaticMod, ref TheItem);
            if (isFound == true)
                return "Suffix";
            return "None";
        }
        public static string RemoveNumbersFromString(string MyString)
        {
            MyString = MyString.Replace("crafted", "");
            string result = "";
            for (int i = 0; i < MyString.Length; i++)
                if (Char.IsDigit(MyString[i]) == false)
                    result += MyString[i];
            return result.Replace(".", "");
        }

        public void AddIfNotInList(string URL)
        {
            Web3Functions.OpenBrowser(URL, "");

            GetAfixes("prefixes", PrefixList);
            GetAfixes("suffixes", SuffixList);

            Web3Functions.CloseBrowser("0");
        }

        private void GetAfixes(string PrefixOrSuffix, List<Mod> afixList)
        {
            string Side = PrefixOrSuffix.ToLower() == "prefix" ? "left" : "right";
            string afixes = (string)Web3Functions.ActivateObject(MainTest.Params.driver, "", "id", Side, "returtext", "", "");
            string[] afixesArr = afixes.Replace("\n", "").Replace("#", "").Split('\r');
            foreach (var item in afixesArr)
                if (item != "" && IsModInList(item, afixList) == false)
                    afixList.Add(new Mod(item));
        }
    }

    public class ItemMods
    {
        public string SellerName = "";
        public string ItemName = "";
        public string PriceName = "";
        public string orbName = "";
        public decimal ChaosPrice = -1;
        public decimal ExaltedPrice = -1;
        public ItemDetails Details = new ItemDetails();
        public ItemSummary Summary = new ItemSummary();
        public int Tier1Count = 0;
        public int GGModsCount = 0;
        public int TotalMods = 0;
        public int TotalPref = 0;
        public int TotalSuf = 0;
        public int Unknown = 0;
        public List<Mod> Mods = new List<Mod>();
        public List<string> ImplisitMods = new List<string>();
        public bool IsDataOk = true;
        ///private object messagebox;

        public int Links = 0;
        public int Sockets = 0;

        public ItemMods(string[] mods)
        {
            foreach (var mod in mods)
                if (mod.Length > 4)
                    this.Mods.Add(new Mod(mod));
        }
        public ItemMods()
        {

        }
        public static POEMods.ItemMods GetItemModsValuesAndTiersPOETRADE(IWebElement FullItemElement, IWebElement ItemElement, string ItemType, string CssSelector)
        {

            string Quality = "POETRADE";
            string ESAddon = "0";

            try
            {
                ESAddon = FullItemElement.FindElement(By.CssSelector("td[data-name='quality_shield']")).Text;
                if (ESAddon == " " || ESAddon == "")
                    ESAddon = "0";
            }
            catch (Exception)
            {

            }

            var BodyMods = ItemElement.FindElements(By.CssSelector(CssSelector));
            if (BodyMods.Count > 0)
            {
                var CurrentItemMods = BodyMods[0].FindElements(By.CssSelector("li[class*='sortable']"));
                List<string> modstostring = new List<string>();
                foreach (var item in CurrentItemMods)
                {
                    string CleanMod = "";
                    int RemoveFromChar = item.Text.IndexOf("\r");
                    if (RemoveFromChar != -1)
                        CleanMod = item.Text.Substring(0, RemoveFromChar);
                    else
                        CleanMod = item.Text;

                    int Removalneed = CleanMod.IndexOf("crafted");
                    if (Removalneed == 0)
                        CleanMod = CleanMod.Substring(7);

                    modstostring.Add(CleanMod);
                }
                POEMods.ItemMods CurrentItem = new POEMods.ItemMods(modstostring.ToArray());
                CurrentItem.GetItemType(ItemType);
                CurrentItem = ItemMods.UpdatePrefixAndSufixes(ref CurrentItem, POEMods.ItemsSearch.ModsList);

                CurrentItem.AddUseIfCraftedMods(ItemElement);

                CurrentItem = GetTrueESValueWithQuality(CurrentItem, ESAddon, Quality);

                GetImplisit(ItemElement, CurrentItem);
                return CurrentItem;

            }
            return new POEMods.ItemMods();
        }

        public void GetImplisit(string[] collection)
        {
            this.Details.IsImlisitLGOH = false;
            foreach (var item in collection)
            {
                if (item.IndexOf("for each Enemy hit by Attacks") != -1)
                    this.Details.IsImlisitLGOH = true;
                this.ImplisitMods.Add(item);
            }
        }
        private static void GetImplisit(IWebElement ItemElement, ItemMods CurrentItem)
        {
            try
            {
                //class="mods withline"
                IWebElement ImplicitMod = ItemElement.FindElement(By.CssSelector("li[data-name*='#(implicit)']"));
                CurrentItem.ImplisitMods.Add(ImplicitMod.Text);
                CurrentItem.GetImplisit(CurrentItem.ImplisitMods.ToArray());
            }
            catch (Exception)
            {
                //no Implisit
            }
        }
        public static ItemMods GetItemModsValuesAndTiersFromCopyPast(string FullItemText)
        {
            FullItemText = FullItemText.Replace("\r", "");
            string[] ItemDividers = FullItemText.Split(new string[] { "--------" }, StringSplitOptions.None);

            int ModsLocationIndex = ItemDividers.Length - 2;

            if (ItemDividers[ItemDividers.Length - 1].Contains("Note:") || ItemDividers[ItemDividers.Length - 1].Contains("Place into"))
                ModsLocationIndex = ItemDividers.Length - 2;

            List<string> ModsArr = (ItemDividers[ModsLocationIndex].Split('\n')).ToList();
            if (ModsLocationIndex > 1)
                ModsArr.AddRange((ItemDividers[ModsLocationIndex - 1].Split('\n')).ToList());

            List<string> CurrentItemMods = ModsArr.ToList();
            CurrentItemMods.RemoveAt(CurrentItemMods.Count - 1);
            if (CurrentItemMods.Count >= 1)
                CurrentItemMods.RemoveAt(0);
            List<string> ImplisitList = new List<string>();
            if (CurrentItemMods.Count >= 2)
                if (ItemDividers[ModsLocationIndex - 2].Contains("Item Level:")) //have implisit
                {
                    string[] ImplisitArr = ItemDividers[ModsLocationIndex - 1].Split('\n');
                    ImplisitList = ImplisitArr.ToList();
                    ImplisitList.RemoveAt(ImplisitList.Count - 1);
                    ImplisitList.RemoveAt(0);
                }

            string Quality = "0";
            string ESAddon = "0";
            string APS = "0";

            if (ItemDividers.Count() >= 2)
            {
                string[] PrimerStats = ItemDividers[1].Split('\n');

                foreach (var State in PrimerStats)
                {
                    if (State.Contains("Attacks per Second:"))
                        APS = State.Replace("Attacks per Second: ", "").Replace(" (augmented)", "");
                    if (State.Contains("Quality:"))
                        Quality = State.Replace("Quality: +", "").Replace("% (augmented)", "");
                    if (State.Contains("Energy Shield:"))
                        ESAddon = State.Replace("Energy Shield:", "").Replace("(augmented)", "");
                }
            }
            string[] ItemNameAndType = ItemDividers[0].Split('\n');

            List<string> modstostring = CurrentItemMods;
            ItemMods CurrentItem = new ItemMods(modstostring.ToArray());

            if (ItemDividers.Count() >= 1)
                CurrentItem.GetItemType(ItemNameAndType[0]);
            if (ItemDividers.Count() >= 3)
                CurrentItem.ItemName = ItemNameAndType[2];

            CurrentItem = ItemMods.UpdatePrefixAndSufixes(ref CurrentItem, Data.theModsList);

            CurrentItem = GetTrueESValueWithQuality(CurrentItem, ESAddon, Quality);
            AddImplisitToItem(ImplisitList, CurrentItem);
            CurrentItem.Getaps(APS);
            CurrentItem.Getedps();
            return CurrentItem;
        }

        private static void AddImplisitToItem(List<string> ImplisitList, ItemMods CurrentItem)
        {
            try
            {
                CurrentItem.GetImplisit(ImplisitList.ToArray());
            }
            catch (Exception)
            {
                //no Implisit
            }
        }

        public static ItemMods UpdatePrefixAndSufixes(ref ItemMods Item, ModsList Mods)
        {
            for (int i = 0; i < Item.Mods.Count; i++)
            {
                string StaticMod = ModsList.RemoveNumbersFromString(Item.Mods[i].FullMod);
                StaticMod = FixTyposFromWebBugs(StaticMod);
                StaticMod = Regex.Replace(StaticMod, @"\s$", "");

                string PreforSuf = Mods.AddModToItemSummary(i, StaticMod, ref Item);
                if (PreforSuf == "Prefix")
                {
                    Item.Mods[i].PrefixOrSuffix = "Prefix";
                    Item.TotalPref++;
                }
                else if (PreforSuf == "Suffix")
                {
                    Item.Mods[i].PrefixOrSuffix = "Suffix";
                    Item.TotalSuf++;
                }
                else
                {
                    if (StaticMod == "% increased Light Radius")
                    {
                        //"% increased Light Radius / + or % to Accuracy Rating
                        Item.Mods[i].PrefixOrSuffix = "Suffix";
                        Item.TotalSuf++;
                    }
                    else
                    {
                        Item.Mods[i].PrefixOrSuffix = "NoFound";
                        Item.Unknown++;
                    }
                }
            }
            return Item;
        }

        public void AddUseIfCraftedMods(IWebElement ItemElement)
        {
            try
            {
                var CraftedMods = ItemElement.FindElements(By.CssSelector("div[class*='craftedMod']"));

                //List<string> modstostring = new List<string>();
                foreach (var CraftedMod in CraftedMods)
                {
                    if (CraftedMod.Text.IndexOf("% increased") != -1 && CraftedMod.Text.IndexOf("Energy Shield") != -1)
                    {
                        try
                        {
                            string modCheck = "";
                            int ESPercent = 0;
                            bool isfound = false;

                            modCheck = "% increased Armour, Evasion, and Energy Shield";
                            if (CraftedMod.Text.IndexOf(modCheck) != -1 && isfound == false)
                            {
                                ESPercent = int.Parse(CraftedMod.Text.Replace(modCheck, ""));
                                isfound = true;
                            }
                            modCheck = "% increased Evasion Rating and Energy Shield";
                            if (CraftedMod.Text.IndexOf(modCheck) != -1 && isfound == false)
                            {
                                ESPercent = int.Parse(CraftedMod.Text.Replace(modCheck, ""));
                                isfound = true;
                            }
                            modCheck = "% increased Evasion and Energy Shield";
                            if (CraftedMod.Text.IndexOf(modCheck) != -1 && isfound == false)
                            {
                                ESPercent = int.Parse(CraftedMod.Text.Replace(modCheck, ""));
                                isfound = true;
                            }
                            modCheck = "% increased Armour and Energy Shield";
                            if (CraftedMod.Text.IndexOf(modCheck) != -1 && isfound == false)
                            {
                                ESPercent = int.Parse(CraftedMod.Text.Replace(modCheck, ""));
                                isfound = true;
                            }
                            modCheck = "% increased Energy Shield";
                            if (CraftedMod.Text.IndexOf(modCheck) != -1 && isfound == false)
                            {
                                ESPercent = int.Parse(CraftedMod.Text.Replace(modCheck, ""));
                                isfound = true;
                            }
                            this.Summary.PrimerDefences1.EnergyShieldPercentCrafted += ESPercent;
                        }
                        catch (Exception)
                        {
                            //no such mod 
                            throw;
                        }

                    }
                    else if (CraftedMod.Text.IndexOf("+to maximum Energy Shield") != -1)
                    {
                        try
                        {
                            int ESPercent = int.Parse(CraftedMod.Text.Replace("+to maximum Energy Shield", ""));
                            this.Summary.PrimerDefences1.EnergyShieldFlatCrafted += ESPercent;
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            //no such mod 
                            throw;
                        }

                    }
                }
            }
            catch (Exception)
            {
                //no crafted mods
            }

        }
        private static string FixTyposFromWebBugs(string StaticMod)
        {
            if (StaticMod.Contains("% to Critical Strike Multiplier with Elemental Skills"))
                StaticMod = StaticMod.Replace("with", "for").Replace("% to", " increased");
            return StaticMod;
        }

        public static ItemMods GetTrueESValueWithQuality(ItemMods CurrentItem, string ESAddon, string Quality)
        {
            if (Quality != "POETRADE")
                CurrentItem.Summary.Quality = int.Parse(Quality);
            else
                CurrentItem.Summary.Quality = 20;

            if (ESAddon != "0" && Quality != "POETRADE")
            {
                int TotalESPercent = CurrentItem.Summary.PrimerDefences1.EnergyShieldPercent + CurrentItem.Summary.PrimerDefences1.EnergyShieldPercentCrafted;
                double TrueESAddon = double.Parse(ESAddon);
                if (TotalESPercent > 0)
                    TrueESAddon = TrueESAddon * (1.2 + (float)TotalESPercent / 100) / (1 + (float)TotalESPercent / 100 + (float)CurrentItem.Summary.Quality / 100);
                else
                    TrueESAddon = TrueESAddon * 1.2;
                CurrentItem.Summary.PrimerDefences1.EnergyShieldTotal = (int)TrueESAddon;
            }
            else if (Quality == "POETRADE")
            {
                //decimal ESConverted = decimal.Parse(ESAddon);
                decimal ESConverted = decimal.Parse(ESAddon);
                CurrentItem.Summary.PrimerDefences1.EnergyShieldTotal = (int)ESConverted;
            }
            return CurrentItem;
        }
        public void GetItemType(string ItemType)
        {
            if (ItemType.IndexOf("Boots") != -1 || ItemType.IndexOf("Slippers") != -1 || ItemType.IndexOf("Greaves") != -1 || ItemType.IndexOf("Shoes") != -1)
            {
                this.Details.BaseType = "Boots";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Gauntlets") != -1 || ItemType.IndexOf("Gloves") != -1 || ItemType.IndexOf("Mitts") != -1)
            {
                this.Details.BaseType = "Gloves";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Hat") != -1 || ItemType.IndexOf("Helmet") != -1 || ItemType.IndexOf("Burgonet") != -1 || ItemType.IndexOf("Cap") != -1 || ItemType.IndexOf("Tricorne") != -1 || ItemType.IndexOf("Hood") != -1 || ItemType.IndexOf("Pelt") != -1 || ItemType.IndexOf("Circlet") != -1 || ItemType.IndexOf("Cage") != -1 || ItemType.IndexOf("Helm") != -1 || ItemType.IndexOf("Cage") != -1 || ItemType.IndexOf("Helm") != -1 || ItemType.IndexOf("Sallet") != -1 || ItemType.IndexOf("Bascinet") != -1 || ItemType.IndexOf("Coif") != -1 || ItemType.IndexOf("Crown") != -1 || ItemType.IndexOf("Mask") != -1)
            {
                this.Details.BaseType = "Helmet";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Vest") != -1 || ItemType.IndexOf("Chestplate") != -1 || ItemType.IndexOf("Plate") != -1 || ItemType.IndexOf("Jerkin") != -1 || ItemType.IndexOf("Leather") != -1 || ItemType.IndexOf("Tunic") != -1 || ItemType.IndexOf("Garb") != -1 || ItemType.IndexOf("Robe") != -1 || ItemType.IndexOf("Vestment") != -1 || ItemType.IndexOf("Regalia") != -1 || ItemType.IndexOf("Wrap") != -1 || ItemType.IndexOf("Silks") != -1 || ItemType.IndexOf("Vest") != -1 || ItemType.IndexOf("Brigandine") != -1 || ItemType.IndexOf("Doublet") != -1 || ItemType.IndexOf("Lamellar") != -1 || ItemType.IndexOf("Wyrmscale") != -1 || ItemType.IndexOf("Lamellar") != -1 || ItemType.IndexOf("Dragonscale") != -1 || ItemType.IndexOf("Coat") != -1 || ItemType.IndexOf("Ringmail") != -1 || ItemType.IndexOf("Chainmail") != -1 || ItemType.IndexOf("Hauberk") != -1 || ItemType.IndexOf("Jacket") != -1 || ItemType.IndexOf("Raiment") != -1)
            {
                this.Details.BaseType = "Body Armour";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Shield") != -1 || ItemType.IndexOf("Buckler") != -1 || ItemType.IndexOf("Bundle") != -1)
            {
                this.Details.BaseType = "Shield";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Hatchet") != -1 || ItemType.IndexOf("Axe") != -1 || ItemType.IndexOf("Cleaver") != -1 || ItemType.IndexOf("Tomahawk") != -1 || ItemType.IndexOf("Chopper") != -1 || ItemType.IndexOf("Splitter") != -1 || ItemType.IndexOf("Woodsplitter") != -1 || ItemType.IndexOf("Poleaxe") != -1 || ItemType.IndexOf("Labrys") != -1 || ItemType.IndexOf("Fleshripper") != -1)
            {
                this.Details.BaseType = "Axe";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf(" Bow") != -1)
            {
                this.Details.BaseType = "Bow";
                this.Details.Type = "Two Handed Weapon";
            }
            else if (ItemType.IndexOf("Fist") != -1 || ItemType.IndexOf("Claw") != -1 || ItemType.IndexOf("Claw") != -1 || ItemType.IndexOf("Blinder") != -1 || ItemType.IndexOf("Awl") != -1 || ItemType.IndexOf("Paw") != -1 || ItemType.IndexOf("Gouger") != -1 || ItemType.IndexOf("Gut Ripper") != -1 || ItemType.IndexOf("Stabber") != -1)
            {
                this.Details.BaseType = "Claw";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Dagger") != -1 || ItemType.IndexOf("Shank") != -1 || ItemType.IndexOf("Knife") != -1 || ItemType.IndexOf("Kris") != -1 || ItemType.IndexOf("Stiletto") != -1 || ItemType.IndexOf("Skean") != -1 || ItemType.IndexOf("Poignard") != -1 || ItemType.IndexOf("Boot Blade") != -1 || ItemType.IndexOf("Trisula") != -1 || ItemType.IndexOf("Ambusher") != -1 || ItemType.IndexOf("Sai") != -1)
            {
                this.Details.BaseType = "Dagger";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Club") != -1 || ItemType.IndexOf("Hammer") != -1 || ItemType.IndexOf("Mace") != -1 || ItemType.IndexOf("Breaker") != -1 || ItemType.IndexOf("Tenderizer") != -1 || ItemType.IndexOf("Gavel") != -1 || ItemType.IndexOf("Pernarch") != -1 || ItemType.IndexOf("Maul") != -1 || ItemType.IndexOf("Mallet") != -1 || ItemType.IndexOf("Sledgehammer") != -1 || ItemType.IndexOf("Star") != -1 || ItemType.IndexOf("Steelhead") != -1 || ItemType.IndexOf("Piledriver") != -1 || ItemType.IndexOf("Meatgrinder") != -1)
            {
                this.Details.BaseType = "Mace";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Sceptre") != -1 || ItemType.IndexOf("Fetish") != -1 || ItemType.IndexOf("Sekhem") != -1)
            {
                this.Details.BaseType = "Sceptre";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Staff") != -1 || ItemType.IndexOf("Branch") != -1 || ItemType.IndexOf("Quarterstaff") != -1 || ItemType.IndexOf("Lathi") != -1)
            {
                this.Details.BaseType = "Staff";
                this.Details.Type = "Two Handed Weapon";
            }
            else if (ItemType.IndexOf("Sword") != -1 || ItemType.IndexOf("Sabre") != -1 || ItemType.IndexOf("Blade") != -1 || ItemType.IndexOf("Cutlass") != -1 || ItemType.IndexOf("Baselard") != -1 || ItemType.IndexOf("Grappler") != -1 || ItemType.IndexOf("Gladius") != -1 || ItemType.IndexOf("Hook") != -1 || ItemType.IndexOf("Spike") != -1 || ItemType.IndexOf("Rapier") != -1 || ItemType.IndexOf("Foil") != -1 || ItemType.IndexOf("Smallsword") != -1 || ItemType.IndexOf("Estoc") != -1 || ItemType.IndexOf("Pecoraro") != -1 || ItemType.IndexOf("Longsword") != -1 || ItemType.IndexOf("Greatsword") != -1)
            {
                this.Details.BaseType = "Sword";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Wand") != -1 || ItemType.IndexOf("Horn") != -1)
            {
                this.Details.BaseType = "Wand";
                this.Details.Type = "One Handed Weapon";
            }
            else if (ItemType.IndexOf("Ring") != -1)
            {
                this.Details.BaseType = "Ring";
                this.Details.Type = "Accessory";
            }
            else if (ItemType.IndexOf("Amulet") != -1 || ItemType.IndexOf("Talisman") != -1)
            {
                this.Details.BaseType = "Amulet";
                this.Details.Type = "Accessory";
            }
            else if (ItemType.IndexOf("Sash") != -1 || ItemType.IndexOf("Belt") != -1 || ItemType.IndexOf("Vise") != -1)
            {
                this.Details.BaseType = "Belt";
                this.Details.Type = "Accessory";
            }
            else if (ItemType.IndexOf("Quiver") != -1)
            {
                this.Details.BaseType = "Quiver";
                this.Details.Type = "Armour";
            }
            else if (ItemType.IndexOf("Jewel") != -1)
            {
                this.Details.BaseType = "Jewel";
                this.Details.Type = "Accessory";
            }
            else
            {
                this.Details.BaseType = "Unkown";
                this.Details.Type = "Unkown";
            }

        }
        public decimal Getaps(string APS)
        {
            this.Summary.aps = decimal.Parse(APS);
            return this.Summary.aps;
        }
        public decimal Getedps()
        {

            decimal ColdAv = (decimal)(this.Summary.Attack.ColdFlat.MaxValue + this.Summary.Attack.ColdFlat.MinValue) / 2;
            decimal FireAv = (decimal)(this.Summary.Attack.FireFlat.MaxValue + this.Summary.Attack.FireFlat.MinValue) / 2;
            decimal LightningAV = (decimal)(this.Summary.Attack.LightningFlat.MaxValue + this.Summary.Attack.LightningFlat.MinValue) / 2;
            this.Summary.edps = (ColdAv + FireAv + LightningAV) * this.Summary.aps;
            return this.Summary.edps;
        }
        public bool IsHaveLife()
        {
            if (IsHaveIncreasedLife())
                return true;
            if (IsHaveAddLife())
                return true;
            return false;
        }
        public bool IsHaveIncreasedLife()
        {
            if (this.Summary.PrimerDefences1.IncreasedLifeTotal > 0)
                return true;
            return false;
        }
        public bool IsHaveAddLife()
        {
            if (this.Summary.PrimerDefences1.LifeTotal > 27)
                return true;
            return false;
        }
        public bool IsHaveGoodMinionDamageIncrease()
        {
            if (this.Summary.OtherStats.minionStats.IncreasedMinionDamage > 0)
                return true;
            return false;
        }
        public bool IsHaveGoodMinionDamageAdd()
        {
            if (this.Summary.OtherStats.minionStats.addsMinionPhysicalDamageAVG >= 9)
                return true;
            if (this.Summary.OtherStats.minionStats.addsMinionFireDamageAVG > 14)
                return true;
            if (this.Summary.OtherStats.minionStats.addsMinionColdDamageAVG > 16)
                return true;
            if (this.Summary.OtherStats.minionStats.addsMinionChaosDamageAVG > 10)
                return true;

            return false;
        }
        public bool IsHaveEnergyShield()
        {
            if (this.Summary.PrimerDefences1.EnergyShieldPercent > 0)
                return true;
            if (this.Summary.PrimerDefences1.EnergyShieldTotal > 30)
                return true;
            return false;
        }
        public bool IsHaveEnergyAreaDamageMode()
        {
            foreach (var mode in this.Mods)
                if (mode.FullMod.ToLower().Contains("increased Area Damage"))
                    return true;
            return false;
        }
        public bool IsHaveSpellCritMultiplier(int minCritMulToMatch)
        {
            if (this.Summary.CriticalStrike.CritMulSpell > minCritMulToMatch)
                return true;
            return false;
        }
        public bool IsHaveCritMultiplier(int minCritMulToMatch)
        {
            if (this.Summary.CriticalStrike.CritMul > minCritMulToMatch)
                return true;
            return false;
        }
        public int CountSpellMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
            {
                string modName = mod.FullMod.ToLower();
                if (modName.Contains("spell")
                    && !modName.Contains("critical strike chance for spells")
                     && !modName.Contains("block spell")
                    )
                    counter++;
            }


            return counter;
        }
        public bool IsHaveMoreThanOneSpellMod(int GGModsWanted)
        {
            if (CountSpellMods() >= GGModsWanted)
                return true;
            return false;
        }

        public int CountAttackSpeedMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
                if (mod.FullMod.ToLower().Contains("attack speed") || mod.FullMod.ToLower().Contains("attack and cast speed"))
                    counter++;
            return counter;
        }

        public bool IsHaveMoreThanOneAttackSpeedMod(int GGModsWanted)
        {
            if (CountAttackSpeedMods() >= GGModsWanted)
                return true;
            return false;
        }

        public int CountIncreasedPhysicalDamageMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
                if (mod.FullMod.ToLower().Contains("increased physical damage")
                    && !mod.FullMod.ToLower().Contains("accuracy"))
                {
                    int percentIndex = mod.FullMod.IndexOf('%');
                    string numberString = mod.FullMod.Substring(0, percentIndex).Trim();
                    Summary.Attack.PhysPerc = int.Parse(numberString, CultureInfo.InvariantCulture);
                    counter++;
                }

            return counter;
        }

        public int CountIncreasedPhysicalAndAccuracyMods()
        {
            int counter = 0;
            for (int i = 1; i < this.Mods.Count; i++)
            {
                if (this.Mods[i-1].FullMod.ToLower().Contains("increased physical damage")
                    && this.Mods[i].FullMod.ToLower().Contains("accuracy"))
                {
                    int percentIndex = this.Mods[i-1].FullMod.IndexOf('%');
                    string numberString = this.Mods[i-1].FullMod.Substring(0, percentIndex).Trim();
                    Summary.Attack.PhysPerc = int.Parse(numberString, CultureInfo.InvariantCulture);
                    counter++;
                }
            }

            return counter;
        }

        public bool IsHaveIncreasedPhysicalDamage(int GGModsWanted)
        {
            if (CountIncreasedPhysicalDamageMods() >= GGModsWanted)
            {
                if (this.Summary.Attack.PhysPerc > 100)
                    return true;
            }
            return false;
        }

        public bool IsHaveAddPhysicalDamage(int GGModsWanted)
        {
            if (CountAddPhysicalDamageMods() >= GGModsWanted)
            {
                if (this.Summary.Attack.PhysFlat.MinValue > 20)
                    return true;
            }
            return false;
        }

        public bool IsHaveIncreasedPhysicalAndAccuracy(int GGModsWanted)
        {
            if (CountIncreasedPhysicalAndAccuracyMods() >= GGModsWanted)
            {
                if (this.Summary.Attack.PhysPerc > 25)
                    return true;
            }

            return false;
        }

        private int CountAddPhysicalDamageMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
                if (mod.FullMod.ToLower().Contains("physical damage") && !mod.FullMod.ToLower().Contains("%"))
                {
                    var dmgs = ExtractNumbers(mod.FullMod);
                    this.Summary.Attack.PhysFlat.MinValue = dmgs[0];
                    this.Summary.Attack.PhysFlat.MaxValue = dmgs[1];
                    counter++;
                }
            return counter;
        }

        static int[] ExtractNumbers(string input)
        {
            //var regex = new Regex(@"\d+");
            //var matches = regex.Matches(input);
            //return matches.Select(match => int.Parse(match.Value)).ToArray();

            var numbers = new List<int>();
            var currentNumber = string.Empty;

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    currentNumber += c;
                }
                else
                {
                    if (!string.IsNullOrEmpty(currentNumber))
                    {
                        numbers.Add(int.Parse(currentNumber, CultureInfo.InvariantCulture));
                        currentNumber = string.Empty;
                    }
                }
            }

            if (!string.IsNullOrEmpty(currentNumber))
            {
                numbers.Add(int.Parse(currentNumber, CultureInfo.InvariantCulture));
            }

            return numbers.ToArray();
        }

        public int CountCastSpeedMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
                if (mod.FullMod.ToLower().Contains("cast speed"))
                    counter++;
            return counter;
        }
        public bool IsHaveMoreThanOneCastSpeedMod(int GGModsWanted)
        {
            if (CountCastSpeedMods() >= GGModsWanted)
                return true;
            return false;
        }
        public int CountElementalDamageMods()
        {
            int counter = 0;
            foreach (var mod in this.Mods)
                if (mod.FullMod.ToLower().Contains("minion") == false && (mod.FullMod.ToLower().Contains("lightning damage") || mod.FullMod.ToLower().Contains("fire damage") || mod.FullMod.ToLower().Contains("cold damage")))
                    counter++;
            return counter;
        }
        public bool IsHaveMoreThanOneElementalAndSpelDamageMod(int GGModsWanted)
        {
            if (GGModsWanted >= 2)
                if (CountElementalDamageMods() >= 1 && CountSpellMods() >= 1)
                    return true;
            if (GGModsWanted == 1)
                if (CountElementalDamageMods() >= 1 || CountSpellMods() >= 1)
                    return true;
            return false;
        }
        public bool IsHaveMoreThanOneCritMulAndSpellDamageMod(int GGModsWanted)
        {
            if (IsHaveCritMultiplier(5 * GGModsWanted) && CountSpellMods() >= 1)
                return true;
            return false;
        }
        public bool IsHaveMoreThanOneCritMulAndElementalDamageMod(int GGModsWanted)
        {
            if (IsHaveCritMultiplier(5 * GGModsWanted) && CountElementalDamageMods() >= 1)
                return true;
            return false;
        }
        public static POEMods.ItemMods GetItemModsValuesAndTiers(IWebElement ItemElement, string ItemType, string CssSelector)
        {
            //"div[class*='explicitMod']"
            string Quality = "0";
            string ESAddon = "0";

            GetPropertiesFromWeb(ItemElement, ref Quality, ref ESAddon);

            var CurrentItemMods = ItemElement.FindElements(By.CssSelector(CssSelector));
            List<string> modstostring = new List<string>();
            List<string> modsaffixTypes = new List<string>();
            List<string> affixTypes = new List<string>();

            GetItemsModsAndAfixTypes(CurrentItemMods, modstostring, modsaffixTypes, affixTypes);

            POEMods.ItemMods CurrentItem = new POEMods.ItemMods(modstostring.ToArray());

            CurrentItem.GetItemType(ItemType);

            CurrentItem = AddModsAndAfixesToItem(modsaffixTypes, affixTypes, CurrentItem);

            CurrentItem.AddUseIfCraftedMods(ItemElement);

            CurrentItem = GetTrueESValueWithQuality(CurrentItem, ESAddon, Quality);

            GetItemsImplisit(ItemElement, CurrentItem);

            GetItemsLinksAndSockets(ItemElement, CurrentItem);

            return CurrentItem;
        }

        private static ItemMods AddModsAndAfixesToItem(List<string> modsaffixTypes, List<string> affixTypes, ItemMods CurrentItem)
        {
            if (modsaffixTypes.Count > 0)
                CurrentItem = UpdatePrefixAndSufixesFromOfficialPOEWeb(modsaffixTypes, CurrentItem);
            else
                CurrentItem = ItemMods.UpdatePrefixAndSufixes(ref CurrentItem, ItemsSearch.ModsList);
            return CurrentItem;
        }

        private static void GetItemsModsAndAfixTypes(ReadOnlyCollection<IWebElement> CurrentItemMods, List<string> modstostring, List<string> modsaffixTypes, List<string> affixTypes)
        {
            foreach (var item in CurrentItemMods)
            {
                string modText;
                if (item.Text.Contains("\r\n"))
                {
                    modText = AddAfixToList(modsaffixTypes, affixTypes, item);
                }
                else
                {
                    modText = item.Text;
                }
                modstostring.Add(modText);
            }
        }

        private static void GetItemsLinksAndSockets(IWebElement ItemElement, ItemMods CurrentItem)
        {
            try
            {
                IWebElement linksAndSockets = ItemElement.FindElement(By.CssSelector("div[class*=sockets]"));
                CurrentItem.Links = linksAndSockets.FindElements(By.CssSelector("div[class*=socketLink ")).Count + 1;
                var sockets = ItemElement.FindElement(By.CssSelector("div[class*=numSockets")).GetAttribute("class");
                CurrentItem.Sockets = int.Parse(sockets.Replace("sockets numSockets", ""));
            }
            catch (Exception)
            {
                //no sockets? no links?
            }
        }

        private static void GetItemsImplisit(IWebElement ItemElement, ItemMods CurrentItem)
        {
            try
            {
                IWebElement ImplicitMod = ItemElement.FindElement(By.CssSelector("div[class*='implicitMod']"));
                CurrentItem.ImplisitMods.Add(ImplicitMod.Text);
                CurrentItem.GetImplisit(CurrentItem.ImplisitMods.ToArray());
            }
            catch (Exception)
            {
                //no Implisit
            }
        }

        private static void GetPropertiesFromWeb(IWebElement ItemElement, ref string Quality, ref string ESAddon)
        {
            try
            {
                var displayProperties = ItemElement.FindElements(By.CssSelector("div[class*='displayProperty']"));
                foreach (var Property in displayProperties)
                {
                    if (Property.Text.IndexOf("Quality") != -1)
                        Quality = Property.FindElement(By.CssSelector("span[class='colourAugmented']")).Text.Replace("+", "").Replace("%", "");
                    else if (Property.Text.IndexOf("Energy Shield") != -1)
                        ESAddon = Property.FindElement(By.CssSelector("span[class='colourAugmented']")).Text;
                }
            }
            catch (Exception)
            {
                //No displayProperties
            }
        }

        private static ItemMods UpdatePrefixAndSufixesFromOfficialPOEWeb(List<string> modsaffixTypes, ItemMods CurrentItem)
        {
            for (int i = 0; i < CurrentItem.Mods.Count; i++)
            {
                CurrentItem.Mods[i].PrefixOrSuffix = modsaffixTypes[i];
                if (modsaffixTypes[i].Contains("P"))
                    CurrentItem.TotalPref++;
                else
                    CurrentItem.TotalSuf++;
            }
            return CurrentItem;
        }

        private static string AddAfixToList(List<string> modsaffixTypes, List<string> affixTypes, IWebElement item)
        {
            int index = item.Text.IndexOf("\r\n");
            string modText = item.Text.Substring(index + 2);

            var afixType = item.Text.Substring(0, index);

            if (afixType.Contains("+"))
            {
                index = item.Text.IndexOf("+");

                var firstAfixType = item.Text.Substring(0, index);
                var secondAfixType = item.Text.Substring(index + 1);

                affixTypes.Add(firstAfixType);
                affixTypes.Add(secondAfixType);
                modsaffixTypes.Add("Prefix and Suffix");
            }
            else
            {
                affixTypes.Add(afixType);
                modsaffixTypes.Add(afixType.Contains("P") ? "Prefix" : "Suffix");
            }

            return modText;
        }
    }
    public class ItemDetails
    {
        public string Type;
        public string BaseType;
        public bool IsImlisitLGOH;
        public string Rarity = "unkown";
    }

    public class ItemSummary
    {
        public Resistance Resistances = new Resistance();
        public PrimerStats PrimerAttr = new PrimerStats();
        public decimal edps = -1;
        public decimal aps = -1;

        public PrimerDefences PrimerDefences1 = new PrimerDefences();
        public AttackDest Attack = new AttackDest();
        public Crit CriticalStrike = new Crit();
        public int Quality = 0;
        public MoreStats OtherStats = new MoreStats();
        public class Resistance
        {
            public int ToAllResistance = 0; //this not added to rest! i.e ToAllResistance =10 FireRes = 5 will remain 5 Not 15
            public int FireRes = 0;
            public int ColdRes = 0;
            public int LightningRes = 0;
        }

        public class PrimerStats
        {
            public int Intelegence = 0;
            public int Dextirity = 0;
            public int Strengh = 0;
        }
        public class PrimerDefences
        {
            public int LifeTotal = 0;
            public int IncreasedLifeTotal = 0;
            public int ManaTotal = 0;
            public int MovementSpeedTotal = 0;

            public int EnergyShieldTotal = 0;

            public int EnergyShieldFlat = 0;
            public int EnergyShieldPercent = 0;
            public int EnergyShieldFlatCrafted = 0;
            public int EnergyShieldPercentCrafted = 0;

            public int EvasionFlat = 0;
            public int EvasionPercent = 0;

            public int ArmourFlat = 0;
            public int ArmourPercent = 0;
        }
        public class AttackDest
        {
            public int AttackSpeedBoost = 0;

            public MinAndMax PhysFlat = new MinAndMax(0, 0, 9);
            public int PhysPerc = 0;

            public MinAndMax FireFlat = new MinAndMax(0, 0, 9);
            public int FirePerc = 0;

            public MinAndMax ColdFlat = new MinAndMax(0, 0, 9);
            public int ColdPerc = 0;

            public MinAndMax LightningFlat = new MinAndMax(0, 0, 9);
            public int LightningPerc = 0;

            public MinAndMax ChaosFlat = new MinAndMax(0, 0, 9);
            public int ChaosPerc = 0;

            public int ColdExtraPerc = 0;
            public int FireExtraPerc = 0;
            public int LightningExtraPerc = 0;
            public int ChaosExtraPerc = 0;
            public int ElementalAsChaosExtraPerc = 0;

            public int IncreasedSpell = 0;
        }
        public class MoreStats
        {
            public MinionStats minionStats = new MinionStats();
            public int increasedQuantityofItemsfound = 0;
            public class MinionStats
            {
                //Minions deal 16% increased Damage
                //18% increased Minion Damage if you've used a Minion Skill Recently
                public int IncreasedMinionDamage = 0;

                public double addsMinionPhysicalDamageAVG = 0;
                public double addsMinionColdDamageAVG = 0;
                public double addsMinionFireDamageAVG = 0;
                public double addsMinionLightningDamageAVG = 0;
                public double addsMinionChaosDamageAVG = 0;
            }
        }
        public class MinAndMax
        {
            public decimal MaxValue = 0;
            public decimal MinValue = 0;
            public int Tier = 9;
            public MinAndMax(decimal _MaxValue, decimal _MinValue, int _Tier)
            {
                MaxValue = _MaxValue;
                MinValue = _MinValue;
                if (_Tier == 0)
                {
                    throw new Exception("Tier cant be 0");
                }
                Tier = _Tier;
            }
        }
        public class Crit
        {
            public int CritChanceLocal = 0;
            public int CritChance = 0;
            public int CritMul = 0;
            public int CritChanceSpell = 0;
            public int CritMulSpell = 0;
        }
    }
    public class Mod
    {
        public string BaseType;
        public string Type;
        public int Tier;
        public string FullMod;
        public string PrefixOrSuffix;

        public decimal MinValue;
        public decimal MaxValue;

        public Mod(string mod)
        {
            FullMod = mod;
        }

        //public Mod(string mod, string prefixOrsuffix, string _BaseType, string _Type)
        //{
        //    FullMod = mod;
        //    PrefixOrSuffix = prefixOrsuffix;
        //    BaseType = _BaseType;
        //    Type = _Type;
        //}

    }

}
