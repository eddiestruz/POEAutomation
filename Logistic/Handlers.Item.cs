using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using POEMods;

namespace Logistic
{
    public partial class Handlers
    {
        public class Item
        {
            public POEMods.ItemMods itemData;
            public string Rarity = "";
            public string ItemType = "";
            public bool IsTwoHanded = false;
            public bool IsOneHanded = false;
            public bool IsItemHaveSellsForMuchMoreToVendors = false;
            public int ItemLEvel = 0;
            public bool IsIdentified = true;
            public bool IsCellContainAnItem = false;
            public string Location = "Inventory";
            public int CellRow = -1;
            public int CellCol = -1;

            public int StackSize = 0;
            public int Links = 0;
            public int Sockets = 0;
            public bool isCorrupted = false;

            public string ItemFullName = "";

            public Item()
            {
            }

            public Item(string ItemText)
            {
                try
                {
                    ItemText = ItemText.Replace("\r", " ");
                    string[] ItemInfo = Regex.Split(ItemText, "--------");

                    if (ItemInfo[ItemInfo.Length - 1].Contains("Corrupted"))
                    {
                        ItemInfo = ItemInfo.Take(ItemInfo.Count() - 1).ToArray();
                        isCorrupted = true;
                    }

                    string[] mods = GetItemsMods(ItemInfo);
                    this.itemData = new POEMods.ItemMods(mods);
                    this.itemData = UpdateItemData(this.itemData, true);

                    string[] RarityAndName = Regex.Split(ItemInfo[0], "\n");
                    this.itemData.ItemName = RarityAndName[2].Substring(0, RarityAndName[2].Length - 1);

                    ItemText = ItemText.Replace("\n", " ");
                    this.IsItemHaveSellsForMuchMoreToVendors = ItemText.Contains("Item sells for much more to vendors");
                    this.ItemFullName = ItemInfo[0];
                    this.GetRarity(ItemInfo[0]);
                    this.GetType(ItemInfo[0]);
                    this.GetItemLevel(ItemInfo);
                    this.CheckIfIdentified(ItemInfo[ItemInfo.Length - 1]);
                    this.CheckIfTwoHandedWeapon(ItemInfo[1]);
                    this.CheckIfOneHandedWeapon(ItemInfo[1]);
                    StackSize = this.GetStackSize(ItemInfo);

                    int SocketsAndLinksIndex = GetSocketsIndex(ItemInfo);
                    if (SocketsAndLinksIndex >= 0)
                        Links = this.GetLinks(ItemInfo[SocketsAndLinksIndex]);

                    if (ItemInfo[0].Contains("Divination Card"))
                        ItemType = "Currency";

                }
                catch (Exception e)
                {
                    Console.WriteLine("error on taking item data: " + e.Message);
                }

            }

            public ItemMods UpdateItemData(ItemMods itemData, bool isUpdateName)
            {
                ItemMods CurrentItem = itemData;
                CurrentItem.GetItemType(ItemType);

                if (ItemsSearch.ModsList.PrefixList.Count == 0 || ItemsSearch.ModsList.SuffixList.Count == 0)
                    ItemsSearch.ModsList = Data.GetAllWeaponModsToModList();

                CurrentItem = ItemMods.UpdatePrefixAndSufixes(ref CurrentItem, ItemsSearch.ModsList);
                if (isUpdateName)
                {
                    CurrentItem.ItemName = this.ItemFullName;

                }
                return CurrentItem;
            }

            private string[] GetItemsMods(string[] itemInfo)
            {
                List<string> Mods = new List<string>();
                int ModsIndex = -1;
                for (int i = 0; i < itemInfo.Length; i++)
                    if (itemInfo[i].Contains("Item Level:"))
                        ModsIndex = i + 1;
                if (ModsIndex >= 0)
                {
                    for (int i = ModsIndex; i < itemInfo.Length; i++)
                    {
                        string[] submods = Regex.Split(itemInfo[i], "\n");
                        for (int j = 0; j < submods.Length; j++)
                            Mods.Add(submods[j]);
                    }
                }
                return Mods.ToArray();
            }

            private int GetStackSize(string[] ItemInfo)
            {
                try
                {
                    int Index = GetStackSizeIndex(ItemInfo);
                    if (Index < 0)
                        return -1;
                    //Stack Size: 2,531/10
                    string mystr = ItemInfo[Index];
                    string amountStr = mystr.Replace("Stack Size: ", "").Replace("/10", "").Replace(",", "");
                    return int.Parse(amountStr);
                }
                catch (Exception)
                {
                    return -1;
                }
            }

            public int GetSocketsIndex(string[] ItemInfo)
            {
                for (int i = 0; i < ItemInfo.Length; i++)
                    if (ItemInfo[i].Contains("Sockets:"))
                        return i;
                return -1;
            }
            public int GetStackSizeIndex(string[] ItemInfo)
            {
                for (int i = 0; i < ItemInfo.Length; i++)
                    if (ItemInfo[i].Contains("Stack Size"))
                        return i;
                return -1;
            }
            public Item(int Row, int Col)
            {
                this.SetLocation("unkown", Row, Col);
            }
            public Item(string ItemText, string Location, int Row, int Col)
            {
                //string ItemText = Clipboard.GetText();
                try
                {
                    ItemText = ItemText.Replace("\r\n", " ");
                    string[] ItemInfo = Regex.Split(ItemText, "--------");

                    this.GetType(ItemInfo[0]);
                    this.GetRarity(ItemInfo[0]);
                    this.GetItemLevel(ItemInfo);
                    this.CheckIfIdentified(ItemInfo[ItemInfo.Length - 1]);
                    this.CheckIfTwoHandedWeapon(ItemInfo[1]);
                    this.CheckIfOneHandedWeapon(ItemInfo[1]);
                    this.SetLocation(Location, Row, Col);

                    if (ItemInfo[0].Contains("Divination Card"))
                        ItemType = "Currency";
                }
                catch (Exception)
                {
                    Console.WriteLine("error on taking item data");
                }

            }
            public void GetRarity(string TextRow)
            {
                string[] RowInfo = Regex.Split(TextRow, " ");
                if (RowInfo[3].Equals("Currency"))
                    ItemType = "Currency";

                Rarity = RowInfo[4];
            }

            public void GetType(string TextRow)
            {
                string[] RowInfo = Regex.Split(TextRow, " ");
                ItemType = RowInfo[RowInfo.Length - 2];

                if (ItemType == "hat" || ItemType == "helmet" || ItemType == "Burgonet" || ItemType == "Tricorne" || ItemType == "Cap" || ItemType == "Hood" || ItemType == "Pelt" || ItemType == "Circlet" || ItemType == "Cage" || ItemType == "Helm" || ItemType == "Sallet" || ItemType == "Bascinet" || ItemType == "Coif" || ItemType == "Crown" || ItemType == "Mask")
                    ItemType = "Helmet";
                else if (ItemType == "Gauntlets" || ItemType == "Gloves" || ItemType == "Mitts")
                    ItemType = "Gloves";
                else if (ItemType == "Greaves" || ItemType == "Boots" || ItemType == "Shoes" || ItemType == "Slippers")
                    ItemType = "Boots";
                else if (ItemType == "Vest" || ItemType == "Chestplate" || ItemType == "Plate" || ItemType == "Jerkin" || ItemType == "Leather" || ItemType == "Tunic" || ItemType == "Garb" || ItemType == "Robe" || ItemType == "Vestment" || ItemType == "Regalia" || ItemType == "Wrap" || ItemType == "Silks" || ItemType == "Brigandine" || ItemType == "Doublet" || ItemType == "Armour" || ItemType == "Lamellar" || ItemType == "Wyrmscale" || ItemType == "Dragonscale" || ItemType == "Coat" || ItemType == "Ringmail" || ItemType == "Chainmail" || ItemType == "Hauberk" || ItemType == "Jacket" || ItemType == "Raiment")
                    ItemType = "Body";
                else if (ItemType == "Belt" || ItemType == "Sash" || ItemType == "Vise")
                    ItemType = "Belt";
                else if (ItemType == "Orb")
                    ItemType = "Currency";

            }
            public void GetItemLevel(string[] Text)
            {
                foreach (var TextRow in Text)
                {
                    if (TextRow.Contains("Item Level:"))
                    {
                        string[] RowInfo = Regex.Split(TextRow, " ");
                        string ILevelStr = RowInfo[RowInfo.Length - 2];
                        ItemLEvel = int.Parse(ILevelStr.Replace(" ", ""));
                        break;
                    }
                }
            }
            public void CheckIfIdentified(string TextRow)
            {
                string RowInfo = TextRow.Replace(" ", "");
                if (RowInfo.Contains("Unidentified"))
                    IsIdentified = false;
                else
                    IsIdentified = true;
            }
            public int GetLinks(string ItemsSockets)
            {
                //Sockets: R-B-R-R-B-B W
                int count = 0;
                if (ItemsSockets.Contains("Sockets"))
                {
                    count++; // 6 link have 5 links only :), just count the links of a 6l
                    foreach (char c in ItemsSockets)
                        if (c == '-') count++;
                }
                return count;
            }
            public int GetSockets(string ItemsSockets)
            {
                //Sockets: R B R-R-B G
                int count = 0;
                if (ItemsSockets.Contains("Sockets"))
                    foreach (char c in ItemsSockets)
                    {
                        if (c == 'R') count++;
                        else if (c == 'G') count++;
                        else if (c == 'B') count++;
                        else if (c == 'W') count++;
                    }
                return count;
            }
            public void CheckIfTwoHandedWeapon(string TextRow)
            {
                if (TextRow.Contains("Two Handed") || TextRow.Contains("Bow"))
                {
                    ItemType = "Two Handed Weapon";
                    IsTwoHanded = true;
                }
                else
                    IsTwoHanded = false;
            }
            public void CheckIfOneHandedWeapon(string TextRow)
            {
                //Eddie: care-throwing Gavels, therfore added ignore ("One Handed Mace")
                if ((TextRow.Contains("One Handed") || TextRow.Contains("Dagger")) && TextRow.Contains("One Handed Mace") == false)
                {
                    ItemType = "One Handed Weapon";
                    IsOneHanded = true;
                }
                else
                    IsOneHanded = false;
            }
            public void SetLocation(string _Location, int _Row, int _Col)
            {
                Location = _Location;
                CellRow = _Row;
                CellCol = _Col;
            }
            public static List<Item> MinimizeITemsList(List<Item> OrgItemsList)
            {
                List<Item> ItemsList = new List<Item>();
                bool[,] Skip = new bool[5, 12];
                for (int i = 0; i < Skip.GetLength(0); i++)
                    for (int j = 0; j < Skip.GetLength(1); j++)
                        Skip[i, j] = false;

                for (int i = 0; i < OrgItemsList.Count; i++)
                {
                    if (OrgItemsList[i].CellRow != -1 && OrgItemsList[i].CellCol != -1)
                        if (Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] != true)
                        {
                            try
                            {

                                if (OrgItemsList[i].ItemType.Contains("Ring") || OrgItemsList[i].ItemType.Contains("Amulet"))
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                }
                                else if (OrgItemsList[i].ItemType.Contains("Belt"))
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
                                }
                                else if (OrgItemsList[i].ItemType.Contains("Helmet") || OrgItemsList[i].ItemType.Contains("Boots") || OrgItemsList[i].ItemType.Contains("Gloves") || OrgItemsList[i].ItemType.Contains("Shield") || OrgItemsList[i].ItemType.Contains("Claw"))
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
                                }
                                else if (OrgItemsList[i].ItemType.Contains("Body"))
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol + 1] = true;
                                }
                                else if (OrgItemsList[i].IsTwoHanded == true)
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol + 1] = true;
                                    Skip[OrgItemsList[i].CellRow + 3, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 3, OrgItemsList[i].CellCol + 1] = true;
                                }
                                else if (OrgItemsList[i].IsOneHanded == true)
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 2, OrgItemsList[i].CellCol] = true;
                                }
                                else if (OrgItemsList[i].Rarity.Contains("Divination"))
                                {
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    ItemsList.Add(OrgItemsList[i]);
                                }
                                else if (OrgItemsList[i].ItemType.Contains("Flask"))
                                {
                                    ItemsList.Add(OrgItemsList[i]);
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    Skip[OrgItemsList[i].CellRow + 1, OrgItemsList[i].CellCol] = true;
                                }
                                else
                                {
                                    Skip[OrgItemsList[i].CellRow, OrgItemsList[i].CellCol] = true;
                                    ItemsList.Add(OrgItemsList[i]);
                                }
                            }
                            catch (Exception)
                            {
                                //Index might be higher than the stash if exist from stash
                                //didnt check into deeply though
                            }
                        }
                }
                return ItemsList;
            }
        }
    }
}
