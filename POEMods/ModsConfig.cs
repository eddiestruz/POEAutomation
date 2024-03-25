
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POEMods
{
    public class ModsConfig
    {
        static double AvgDmg;
        public static ItemMods ConfigureMode(int modindex, string Mod, ref ItemMods ItemToUpdate)
        {
            //int ESPercent = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Energy Shield", ""));

            string ModText = ItemToUpdate.Mods[modindex].FullMod;

            switch (Mod)
            {
                //Prefixes------------------------------------------------------------------------------------
                case "Adds  to  Fire Damage":
                    GetAttackMod(modindex, ref ItemToUpdate, "Fire Damage");
                    break;
                case "Adds  to  Cold Damage":
                    GetAttackMod(modindex, ref ItemToUpdate, "Cold Damage");
                    break;
                case "Adds  to  Lightning Damage":
                    GetAttackMod(modindex, ref ItemToUpdate, "Lightning Damage");
                    break;
                case "% increased Energy Shield":
                    IncreasedEnergyShieldPercentMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ to maximum Energy Shield":
                    MaximumEnergyShieldFlatMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased maximum Energy Shield":
                    IncreasedMaximumEnergyShieldPercentMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ to maximum Life":
                    MaximumLifeFlatMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ to maximum Mana":
                    MaximumManaFlatMod(modindex, ref ItemToUpdate);
                    break;
                case "% increased Movement Speed":
                    MovementSpeedMod(modindex, ref ItemToUpdate);
                    break;
                case "Gain % of Physical Damage as Extra Cold Damage":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Cold");
                    break;
                case "Gain % of Physical Damage as Extra Fire Damage":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Fire");
                    break;
                case "Gain % of Physical Damage as Extra Lightning Damage":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Lightning");
                    break;
                case "Gain % of Elemental Damage as Extra Chaos Damage during effect":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Chaos");
                    break;
                case "Gain % of Physical Damage as Extra Chaos Damage during effect":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Chaos");
                    break;
                case "Gain % of Elemental Damage as Extra Chaos Damage":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Chaos");
                    break;
                case "Gain % of Physical Damage as Extra Chaos Damage":
                    ElementAsExtraElement(modindex, ref ItemToUpdate, "Chaos");
                    break;
                //Sufixes------------------------------------------------------------------------------------
                case "+ to Intelligence":
                    AddAttributeMod(modindex, ref ItemToUpdate, "Intelligence");
                    break;
                case "+ to Strength":
                    AddAttributeMod(modindex, ref ItemToUpdate, "Strength");
                    break;
                case "+ to Dextirity":
                    AddAttributeMod(modindex, ref ItemToUpdate, "Dextirity");
                    break;
                case "+% to Fire Resistance":
                    ResistanceMod(modindex, ref ItemToUpdate, "Fire");
                    break;
                case "+% to Cold Resistance":
                    ResistanceMod(modindex, ref ItemToUpdate, "Cold");
                    break;
                case "+% to Lightning Resistance":
                    ResistanceMod(modindex, ref ItemToUpdate, "Lightning");
                    break;
                case "+% to all Elemental Resistances":
                    AllResistanceMod(modindex, ref ItemToUpdate);
                    break;
                case "% increased Attack Speed":
                    IncreasedAttackSpeedMod(modindex, ref ItemToUpdate);
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack Speed with Swords":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack Speed with Daggers":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack Speed with One Handed Melee Weapons":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack Speed while Dual Wielding":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack Speed while holding a Shield":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Attack and Cast Speed":
                    IncreasedAttackSpeedModForJewel(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Global Critical Strike Multiplier":
                    IncreasedCritMultiplierMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Critical Strike Multiplier for Spells":
                    IncreasedCritMultiplierModSpell(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Critical Strike Multiplier with Cold Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Critical Strike Multiplier with Fire Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Critical Strike Multiplier with Lightning Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+% to Critical Strike Multiplier with Elemental Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Critical Strike Multiplier for Elemental Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Global Critical Strike Multiplier":
                    IncreasedCritMultiplierMod(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Critical Strike Multiplier for Spells":
                    IncreasedCritMultiplierModSpell(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Critical Strike Multiplier for Cold Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Critical Strike Multiplier for Fire Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "+ increased Critical Strike Multiplier for Lightning Skills":
                    IncreasedCritMultiplierModElemental(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased maximum Life":
                    IncreaseMaxLife(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Cold Damage":
                    IncreaseSpellForJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Damage":
                    IncreaseSpellForJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Area Damage":
                    IncreaseSpellForJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Spell Damage while holding a Shield":
                    IncreaseSpellForJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Spell Damage while Dual Wielding":
                    IncreaseSpellForJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Chaos Damage":
                    increaseChaosSpell(modindex, ref ItemToUpdate);
                    break;
                case "% increased Quantity of Items found":
                    increasedQuantity(modindex, ref ItemToUpdate);
                    break;
                //----------------- More ----------------------------------
                case "Minions deal % increased Damage":
                    IncreasMinionDamageJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "% increased Minion Damage if you've used a Minion Skill Recently":
                    IncreasMinionDamageJewels(modindex, ref ItemToUpdate);
                    ItemToUpdate.GGModsCount += 1;
                    break;
                case "Minions deal  to  additional Physical Damage":
                    AvgDmg = AddMinionDamageJewels(modindex, ref ItemToUpdate, "Physical");
                    if (AvgDmg > 8)
                        ItemToUpdate.GGModsCount += 1;
                    break;
                case "Minions deal  to  additional Cold Damage":
                    AvgDmg = AddMinionDamageJewels(modindex, ref ItemToUpdate, "Cold");
                    if (AvgDmg > 14)
                        ItemToUpdate.GGModsCount += 1;
                    break;
                case "Minions deal  to  additional Fire Damage":
                    AvgDmg = AddMinionDamageJewels(modindex, ref ItemToUpdate, "Fire");
                    if (AvgDmg > 12)
                        ItemToUpdate.GGModsCount += 1;
                    break;
                case "Minions deal  to  additional Chaos Damage":
                    AvgDmg = AddMinionDamageJewels(modindex, ref ItemToUpdate, "Chaos");
                    if (AvgDmg > 10)
                        ItemToUpdate.GGModsCount += 1;
                    break;
                case "Minions deal  to  additional Lightning Damage":
                    AvgDmg = AddMinionDamageJewels(modindex, ref ItemToUpdate, "Lightning");
                    if (AvgDmg > 40)
                        ItemToUpdate.GGModsCount += 1;
                    break;
                default:
                    break;
            }
            return ItemToUpdate;
        }

        private static void increasedQuantity(int modindex, ref ItemMods itemToUpdate)
        {
            string Quantity = itemToUpdate.Mods[modindex].FullMod.Replace("% increased Quantity of Items found", "");
            itemToUpdate.Summary.OtherStats.increasedQuantityofItemsfound += int.Parse(Quantity);
        }

        private static void increaseChaosSpell(int modindex, ref ItemMods itemToUpdate)
        {
            string Dmg = itemToUpdate.Mods[modindex].FullMod.Replace("% increased Chaos Damage", "");
            itemToUpdate.Summary.Attack.ChaosPerc += int.Parse(Dmg);
        }

        private static double AddMinionDamageJewels(int modindex, ref ItemMods itemToUpdate, string dmgTypeStr)
        {
            //Minions deal 13 to 17 additional Physical Damage
            string MinionDmg = itemToUpdate.Mods[modindex].FullMod.Replace("Minions deal ", "").Replace(" additional " + dmgTypeStr + " Damage", "").Replace(" to ", "~");
            string[] TheType = MinionDmg.Split('~');
            double MinionAVGDmgNum = (double)(int.Parse(TheType[0]) + int.Parse(TheType[1])) / 2;

            switch (dmgTypeStr)
            {
                case "Physical":
                    itemToUpdate.Summary.OtherStats.minionStats.addsMinionPhysicalDamageAVG += MinionAVGDmgNum;
                    break;
                case "Cold":
                    itemToUpdate.Summary.OtherStats.minionStats.addsMinionColdDamageAVG += MinionAVGDmgNum;
                    break;
                case "Fire":
                    itemToUpdate.Summary.OtherStats.minionStats.addsMinionFireDamageAVG += MinionAVGDmgNum;
                    break;
                case "Lightning":
                    itemToUpdate.Summary.OtherStats.minionStats.addsMinionLightningDamageAVG += MinionAVGDmgNum;
                    break;
                case "Chaos":
                    itemToUpdate.Summary.OtherStats.minionStats.addsMinionChaosDamageAVG += MinionAVGDmgNum;
                    break;
                default:
                    throw new Exception("dmgTypeStr " + dmgTypeStr + " is not exist");
            }
            return MinionAVGDmgNum;
        }
        private static void IncreasMinionDamageJewels(int modindex, ref ItemMods ItemToUpdate)
        {
            string MinionDmg = ItemToUpdate.Mods[modindex].FullMod.Replace("Minions deal ", "").Replace("% increased Damage", "").Replace("% increased Minion Damage if you've used a Minion Skill Recently", "");
            int MinionDmgNum = int.Parse(MinionDmg);
            ItemToUpdate.Summary.OtherStats.minionStats.IncreasedMinionDamage += MinionDmgNum;
        }
        private static void IncreaseSpellForJewels(int modindex, ref ItemMods ItemToUpdate)
        {
            string SpellSTR = ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Spell Damage", "")
                .Replace("% increased Cold Damage", "")
                .Replace("% increased Damage", "")
                .Replace("% increased Area Damage", "")
                .Replace("while holding a Shield", "")
                .Replace("while Dual Wielding", "");
            int SpellNum = int.Parse(SpellSTR);
            ItemToUpdate.Summary.Attack.IncreasedSpell += SpellNum;
        }
        private static void IncreaseMaxLife(int modindex, ref ItemMods ItemToUpdate)
        {
            //"% increased maximum Life"
            string IncreaseMaxLifeStr = ItemToUpdate.Mods[modindex].FullMod.Replace("% increased maximum Life", "");
            int IncreaseMaxLife = int.Parse(IncreaseMaxLifeStr);
            ItemToUpdate.Summary.PrimerDefences1.IncreasedLifeTotal += IncreaseMaxLife;
        }
        private static void IncreasedCritMultiplierModSpell(int modindex, ref ItemMods ItemToUpdate)
        {
            //+14 % to Critical Strike Multiplier for Spells
            string CritMulNum = ItemToUpdate.Mods[modindex].FullMod.Replace("% to Critical Strike Multiplier for Spells", "");
            int CrintChance = int.Parse(CritMulNum);
            ItemToUpdate.Summary.CriticalStrike.CritMulSpell += CrintChance;
        }
        private static void IncreasedCritMultiplierModElemental(int modindex, ref ItemMods ItemToUpdate)
        {
            //49% increased Critical Strike Chance
            string CritMulNum = ItemToUpdate.Mods[modindex].FullMod.Replace("% to Critical Strike Multiplier ", "")
                .Replace("with Cold Skills", "")
                .Replace("with Fire Skills", "")
                .Replace("with Lightning Skills", "")
                .Replace("with Elemental Skills", "");
            int CrintChance = int.Parse(CritMulNum);

            ItemToUpdate.Summary.CriticalStrike.CritMul += CrintChance;
            ItemToUpdate.Summary.CriticalStrike.CritMulSpell += CrintChance;
        }

        private static void IncreaseCritChanceMod(int modindex, ref ItemMods ItemToUpdate)
        {
            //49% increased Critical Strike Chance

            int CrintChance = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Critical Strike Chance", ""));
            ItemToUpdate.Summary.CriticalStrike.CritChanceLocal += CrintChance;
            if (CrintChance >= 35)
            {
                ItemToUpdate.Mods[modindex].Tier = 1;
            }
            else if (CrintChance <= 34 && CrintChance >= 30)
            {
                ItemToUpdate.Mods[modindex].Tier = 2;
            }
            else if (CrintChance <= 29 && CrintChance >= 25)
            {
                ItemToUpdate.Mods[modindex].Tier = 3;
            }
            else if (CrintChance <= 24 && CrintChance >= 20)
            {
                ItemToUpdate.Mods[modindex].Tier = 4;
            }
            else if (CrintChance <= 19 && CrintChance >= 15)
            {
                ItemToUpdate.Mods[modindex].Tier = 5;
            }
            else if (CrintChance <= 14)
            {
                ItemToUpdate.Mods[modindex].Tier = 6;
            }
        }
        private static void IncreasedAttackSpeedMod(int modindex, ref ItemMods ItemToUpdate)
        {
            //20% increased Attack Speed S3
            int IncreasedAttackSpeed;
            bool isok = int.TryParse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Attack Speed", ""), out IncreasedAttackSpeed);
            if (isok == true)
            {
                ItemToUpdate.Summary.Attack.AttackSpeedBoost += IncreasedAttackSpeed;

                if (ItemToUpdate.Details.BaseType == "Bow")
                {
                    if (IncreasedAttackSpeed >= 14)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (IncreasedAttackSpeed <= 13 && IncreasedAttackSpeed >= 11)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (IncreasedAttackSpeed <= 12 && IncreasedAttackSpeed >= 7)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (IncreasedAttackSpeed <= 10 && IncreasedAttackSpeed >= 8)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    }
                    else if (IncreasedAttackSpeed <= 7 && IncreasedAttackSpeed >= 5)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    }
                }
                if (ItemToUpdate.Details.BaseType == "Quiver")
                {
                    if (IncreasedAttackSpeed >= 7)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (IncreasedAttackSpeed <= 10 && IncreasedAttackSpeed >= 5)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (IncreasedAttackSpeed <= 9 && IncreasedAttackSpeed >= 6)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                }


                else if (ItemToUpdate.Details.Type.IndexOf("Weapon") != -1)
                {
                    if (IncreasedAttackSpeed >= 26)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (IncreasedAttackSpeed <= 25 && IncreasedAttackSpeed >= 23)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (IncreasedAttackSpeed <= 22 && IncreasedAttackSpeed >= 20)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (IncreasedAttackSpeed <= 19 && IncreasedAttackSpeed >= 17)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    }
                    else if (IncreasedAttackSpeed <= 16 && IncreasedAttackSpeed >= 14)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    }
                    else if (IncreasedAttackSpeed <= 15 && IncreasedAttackSpeed >= 12)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    }
                    else if (IncreasedAttackSpeed <= 13 && IncreasedAttackSpeed >= 11)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    }
                    else if (IncreasedAttackSpeed <= 10 && IncreasedAttackSpeed >= 8)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 8;
                    }
                    else if (IncreasedAttackSpeed <= 7 && IncreasedAttackSpeed >= 5)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 9;
                    }
                }
                else if (ItemToUpdate.Details.Type.IndexOf("Armour") != -1)
                {
                    if (IncreasedAttackSpeed <= 14 && IncreasedAttackSpeed >= 13)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (IncreasedAttackSpeed <= 12 && IncreasedAttackSpeed >= 10)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (IncreasedAttackSpeed <= 9 && IncreasedAttackSpeed >= 7)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else
                        ItemToUpdate.Mods[modindex].Tier = 4;
                }
                else if (ItemToUpdate.Details.Type.IndexOf("Accessory") != -1)
                {
                    ItemToUpdate.Mods[modindex].Tier = 1;
                }
                else
                {
                    ItemToUpdate.Summary.Attack.AttackSpeedBoost = 0;
                    ItemToUpdate.Mods[modindex].Tier = 7;
                }
            }
        }
        private static void IncreasedAttackSpeedModForJewel(int modindex, ref ItemMods ItemToUpdate)
        {
            //20% increased Attack Speed S3
            string AttackSpeedStr = ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Attack Speed with Swords", "")
                .Replace("% increased Attack Speed with Daggers", "")
                .Replace("% increased Attack Speed with One Handed Melee Weapons", "")
                .Replace("% increased Attack Speed while Dual Wielding", "")
                .Replace("% increased Attack Speed while holding a Shield", "")
                .Replace("% increased Attack and Cast Speed", "");
            int IncreasedAttackSpeed;
            bool isok = int.TryParse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Attack Speed", ""), out IncreasedAttackSpeed);
            if (isok == true)
                ItemToUpdate.Summary.Attack.AttackSpeedBoost += IncreasedAttackSpeed;
        }
        private static void IncreasedEnergyShieldPercentMod(int modindex, ref ItemMods ItemToUpdate)
        {
            //39% increased Energy Shield
            int ESPercent = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Energy Shield", ""));
            ItemToUpdate.Summary.PrimerDefences1.EnergyShieldPercent += ESPercent;
            switch (ItemToUpdate.Details.BaseType)
            {

                case "Body Armour":

                    if (ESPercent >= 101)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 100 && ESPercent >= 92)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 79)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Helmet":

                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Boots":

                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Gloves":
                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                default:
                    break;
            }

        }
        private static void IncreasedMaximumEnergyShieldPercentMod(int modindex, ref ItemMods ItemToUpdate)
        {
            //7% increased maximum Energy Shield
            int ESPercent = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased maximum Energy Shield", ""));
            ItemToUpdate.Summary.PrimerDefences1.EnergyShieldPercent += ESPercent;
            switch (ItemToUpdate.Details.BaseType)
            {

                case "Body Armour":

                    if (ESPercent >= 101)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 100 && ESPercent >= 92)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 79)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Helmet":

                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Boots":

                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                case "Gloves":
                    if (ESPercent >= 92)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 91 && ESPercent >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESPercent <= 79 && ESPercent >= 68)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESPercent <= 67)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;
                case "Jewel":
                    if (ESPercent >= 7)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESPercent <= 6)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    break;

                default:
                    break;
            }

        }
        private static void MaximumEnergyShieldFlatMod(int modindex, ref ItemMods ItemToUpdate)
        {
            int ESNum = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace(" to maximum Energy Shield", "").Replace("+", ""));
            ItemToUpdate.Summary.PrimerDefences1.EnergyShieldFlat += ESNum;

            switch (ItemToUpdate.Details.BaseType)
            {
                case "Body Armour":

                    if (ESNum >= 91)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESNum <= 90 && ESNum >= 77)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESNum <= 76 && ESNum >= 62)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESNum <= 61)
                        ItemToUpdate.Mods[modindex].Tier = 4;

                    break;
                case "Helmet":
                    if (ESNum >= 50)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESNum <= 49 && ESNum >= 39)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESNum <= 38 && ESNum >= 31)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESNum <= 30)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;
                case "Boots":

                    if (ESNum >= 39)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESNum <= 38 && ESNum >= 31)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESNum <= 30 && ESNum >= 24)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESNum <= 23)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;
                case "Gloves":

                    if (ESNum >= 39)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ESNum <= 38 && ESNum >= 31)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ESNum <= 30 && ESNum >= 24)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ESNum <= 23)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    break;

                default:
                    break;
            }
        }
        private static void MaximumLifeFlatMod(int modindex, ref ItemMods ItemToUpdate)
        {
            int LifeNum = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace(" to maximum Life", "").Replace("+", ""));
            ItemToUpdate.Summary.PrimerDefences1.LifeTotal += LifeNum;

            switch (ItemToUpdate.Details.BaseType)
            {

                case "Body Armour":

                    if (LifeNum >= 100)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (LifeNum <= 99 && LifeNum >= 90)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (LifeNum <= 89 && LifeNum >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (LifeNum <= 79 && LifeNum >= 70)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (LifeNum <= 69 && LifeNum >= 60)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (LifeNum <= 59 && LifeNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (LifeNum <= 49 && LifeNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    else if (LifeNum <= 39)
                        ItemToUpdate.Mods[modindex].Tier = 8;
                    break;

                case "Helmet":
                    if (LifeNum >= 90)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (LifeNum <= 89 && LifeNum >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (LifeNum <= 79 && LifeNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (LifeNum <= 69 && LifeNum >= 60)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (LifeNum <= 59 && LifeNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (LifeNum <= 49 && LifeNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (LifeNum <= 39)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;

                case "Boots":

                    if (LifeNum >= 80)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (LifeNum <= 79 && LifeNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (LifeNum <= 69 && LifeNum >= 60)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (LifeNum <= 59 && LifeNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (LifeNum <= 49 && LifeNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (LifeNum <= 39 && LifeNum >= 30)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (LifeNum <= 29)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;

                case "Gloves":

                    if (LifeNum >= 80)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (LifeNum <= 79 && LifeNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (LifeNum <= 69 && LifeNum >= 60)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (LifeNum <= 59 && LifeNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (LifeNum <= 49 && LifeNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (LifeNum <= 39 && LifeNum >= 30)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (LifeNum <= 29)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;
                default:
                    break;
            }
        }
        private static void MaximumManaFlatMod(int modindex, ref ItemMods ItemToUpdate)
        {
            int ManaNum = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace(" to maximum Mana", "").Replace("+", ""));
            ItemToUpdate.Summary.PrimerDefences1.ManaTotal += ManaNum;

            switch (ItemToUpdate.Details.BaseType)
            {

                case "Body Armour":

                    if (ManaNum >= 100)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ManaNum <= 99 && ManaNum >= 90)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ManaNum <= 89 && ManaNum >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ManaNum <= 79 && ManaNum >= 70)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (ManaNum <= 69 && ManaNum >= 60)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (ManaNum <= 59 && ManaNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (ManaNum <= 49 && ManaNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    else if (ManaNum <= 39)
                        ItemToUpdate.Mods[modindex].Tier = 8;
                    break;

                case "Helmet":
                    if (ManaNum >= 90)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ManaNum <= 89 && ManaNum >= 80)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ManaNum <= 79 && ManaNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ManaNum <= 69 && ManaNum >= 60)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (ManaNum <= 59 && ManaNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (ManaNum <= 49 && ManaNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (ManaNum <= 39)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;

                case "Boots":

                    if (ManaNum >= 80)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ManaNum <= 79 && ManaNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ManaNum <= 69 && ManaNum >= 60)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ManaNum <= 59 && ManaNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (ManaNum <= 49 && ManaNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (ManaNum <= 39 && ManaNum >= 30)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (ManaNum <= 29)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;

                case "Gloves":

                    if (ManaNum >= 80)
                    {
                        ItemToUpdate.Tier1Count++;
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (ManaNum <= 79 && ManaNum >= 70)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (ManaNum <= 69 && ManaNum >= 60)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (ManaNum <= 59 && ManaNum >= 50)
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    else if (ManaNum <= 49 && ManaNum >= 40)
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    else if (ManaNum <= 39 && ManaNum >= 30)
                        ItemToUpdate.Mods[modindex].Tier = 6;
                    else if (ManaNum <= 29)
                        ItemToUpdate.Mods[modindex].Tier = 7;
                    break;
                default:
                    break;
            }
        }
        private static void MovementSpeedMod(int modindex, ref ItemMods ItemToUpdate)
        {
            int SpeedNum = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% increased Movement Speed", "").Replace("+", ""));
            ItemToUpdate.Summary.PrimerDefences1.MovementSpeedTotal += SpeedNum;


            if (SpeedNum >= 30)
            {
                ItemToUpdate.Tier1Count++;
                ItemToUpdate.Mods[modindex].Tier = 1;
            }
            else if (SpeedNum < 30 && SpeedNum >= 25)
            {
                ItemToUpdate.Mods[modindex].Tier = 2;
            }
            else if (SpeedNum < 25 && SpeedNum >= 20)
            {
                ItemToUpdate.Mods[modindex].Tier = 3;
            }
            else if (SpeedNum < 20 && SpeedNum >= 15)
                ItemToUpdate.Mods[modindex].Tier = 4;

            else if (SpeedNum < 15)
                ItemToUpdate.Mods[modindex].Tier = 8;


        }
        private static void AllResistanceMod(int modindex, ref ItemMods ItemToUpdate)
        {
            int value = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% to all Elemental Resistances", "").Replace("+", ""));
            ItemToUpdate.Summary.Resistances.FireRes += value;
            ItemToUpdate.Summary.Resistances.ColdRes += value;
            ItemToUpdate.Summary.Resistances.LightningRes += value;

            ItemToUpdate.Summary.Resistances.ToAllResistance = value;

            ItemToUpdate.Mods[modindex].Tier = 6;
        }
        private static void ResistanceMod(int modindex, ref ItemMods ItemToUpdate, string FireColdLightning)
        {
            int Fire = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% to " + FireColdLightning + " Resistance", "").Replace("+", ""));
            switch (FireColdLightning)
            {
                case "Fire":
                    ItemToUpdate.Summary.Resistances.FireRes += Fire;
                    break;
                case "Cold":
                    ItemToUpdate.Summary.Resistances.ColdRes += Fire;
                    break;
                case "Lightning":
                    ItemToUpdate.Summary.Resistances.LightningRes += Fire;
                    break;
                default:
                    break;
            }

            if (Fire >= 42)
            {
                ItemToUpdate.Tier1Count++;
                ItemToUpdate.Mods[modindex].Tier = 1;
            }
            else if (Fire <= 41 && Fire >= 36)
            {
                ItemToUpdate.Mods[modindex].Tier = 2;
            }
            else if (Fire <= 35 && Fire >= 30)
            {
                ItemToUpdate.Mods[modindex].Tier = 3;
            }
            else if (Fire <= 29 && Fire >= 24)
            {
                ItemToUpdate.Mods[modindex].Tier = 4;
            }
            else if (Fire <= 23 && Fire >= 18)
            {
                ItemToUpdate.Mods[modindex].Tier = 5;
            }
            else
            {
                ItemToUpdate.Mods[modindex].Tier = 6;
            }

        }
        private static void AddAttributeMod(int modindex, ref ItemMods ItemToUpdate, string Attribute)
        {
            int Intel = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace(" to " + Attribute + "", "").Replace("+", ""));
            switch (Attribute)
            {
                case "Intelligence":
                    ItemToUpdate.Summary.PrimerAttr.Intelegence += Intel;
                    break;
                case "Strength":
                    ItemToUpdate.Summary.PrimerAttr.Strengh += Intel;
                    break;
                case "Dextirity":
                    ItemToUpdate.Summary.PrimerAttr.Dextirity += Intel;
                    break;
                default:
                    break;
            }

            if (Intel >= 43)
            {
                ItemToUpdate.Tier1Count++;
                ItemToUpdate.Mods[modindex].Tier = 1;
            }
            else if (Intel <= 42 && Intel >= 38)
            {

                ItemToUpdate.Mods[modindex].Tier = 2;
            }
            else if (Intel <= 37 && Intel >= 33)
            {
                ItemToUpdate.Mods[modindex].Tier = 3;
            }
            else if (Intel <= 32 && Intel >= 28)
            {
                ItemToUpdate.Mods[modindex].Tier = 4;
            }
            else if (Intel <= 27 && Intel >= 23)
            {
                ItemToUpdate.Mods[modindex].Tier = 5;
            }
            else if (Intel <= 22 && Intel >= 18)
            {
                ItemToUpdate.Mods[modindex].Tier = 6;
            }
            else if (Intel <= 17)
            {
                ItemToUpdate.Mods[modindex].Tier = 7;
            }
        }

        private static void GetAttackMod(int modindex, ref ItemMods ItemToUpdate, string Attribute)
        {
            //Adds 55 to 102 Fire Damage
            //string NumStr = ItemToUpdate.Mods[modindex].FullMod.Replace("Adds", "").Replace("Fire Damage", "");
            string NumStr = ItemToUpdate.Mods[modindex].FullMod.Replace("Adds", "").Replace(Attribute, "");
            string[] Values = NumStr.Split(new[] { " to " }, StringSplitOptions.None);

            decimal MinValue;
            decimal MaxValue;

            bool isParsed = decimal.TryParse(Values[0], out MinValue);
            if (isParsed == false)
                MinValue = -1;
            if (Values.Length > 1)
            {
                isParsed = decimal.TryParse(Values[1], out MaxValue);
                if (isParsed == false)
                    MaxValue = -1;
            }
            else
                MaxValue = -1;
            int[] TierValarrMax = new int[6];
            int[] TierValarrMin = new int[6];

            switch (Attribute)
            {
                case "Fire Damage":
                    ItemToUpdate.Summary.Attack.FireFlat.MaxValue = MaxValue;
                    ItemToUpdate.Summary.Attack.FireFlat.MinValue = MinValue;

                    int[] FireTierValarrMax = { 91, 77, 63, 53, 42, 29 };
                    TierValarrMax = FireTierValarrMax;
                    int[] FireTierValarrMin = { 45, 38, 32, 26, 21, 15 };
                    TierValarrMin = FireTierValarrMin;
                    break;
                case "Cold Damage":
                    ItemToUpdate.Summary.Attack.ColdFlat.MaxValue = MaxValue;
                    ItemToUpdate.Summary.Attack.ColdFlat.MinValue = MinValue;
                    int[] ColdTierValarrMax = { 74, 63, 52, 43, 23, 23 };
                    TierValarrMax = ColdTierValarrMax;
                    int[] ColdTierValarrMin = { 37, 31, 26, 22, 17, 12 };
                    TierValarrMin = ColdTierValarrMin;
                    break;
                case "Lightning Damage":
                    ItemToUpdate.Summary.Attack.LightningFlat.MaxValue = MaxValue;
                    ItemToUpdate.Summary.Attack.LightningFlat.MinValue = MinValue;
                    int[] LightningTierValarrMax = { 158, 133, 110, 91, 72, 61 };
                    TierValarrMax = LightningTierValarrMax;
                    int[] LightningTierValarrMin = { 4, 4, 3, 2, 2, 2 };
                    TierValarrMin = LightningTierValarrMin;
                    break;
                default:
                    break;
            }
            if (MinValue >= TierValarrMin[0] && MaxValue >= TierValarrMax[0])
                ItemToUpdate.Mods[modindex].Tier = 1;
            else if (MinValue >= TierValarrMin[1] && MaxValue >= TierValarrMax[1])
                ItemToUpdate.Mods[modindex].Tier = 2;
            else if (MinValue >= TierValarrMin[2] && MaxValue >= TierValarrMax[2])
                ItemToUpdate.Mods[modindex].Tier = 3;
            else if (MinValue >= TierValarrMin[3] && MaxValue >= TierValarrMax[3])
                ItemToUpdate.Mods[modindex].Tier = 4;
            else if (MinValue >= TierValarrMin[4] && MaxValue >= TierValarrMax[4])
                ItemToUpdate.Mods[modindex].Tier = 5;
            else if (MinValue >= TierValarrMin[5] && MaxValue >= TierValarrMax[5])
                ItemToUpdate.Mods[modindex].Tier = 6;
            else
                ItemToUpdate.Mods[modindex].Tier = 7;

            switch (Attribute)
            {
                case "Fire Damage":
                    ItemToUpdate.Summary.Attack.FireFlat.Tier = ItemToUpdate.Mods[modindex].Tier;
                    break;
                case "Cold Damage":
                    ItemToUpdate.Summary.Attack.ColdFlat.Tier = ItemToUpdate.Mods[modindex].Tier;
                    break;
                case "Lightning Damage":
                    ItemToUpdate.Summary.Attack.LightningFlat.Tier = ItemToUpdate.Mods[modindex].Tier;
                    break;
                default:
                    break;
            }
        }
        private static void IncreasedCritMultiplierMod(int modindex, ref ItemMods ItemToUpdate)
        {
            //+% to Global Critical Strike Multiplier"
            int CritMulNum;
            bool isok = int.TryParse(ItemToUpdate.Mods[modindex].FullMod.Replace("% to Global Critical Strike Multiplier", "").Replace("+", ""), out CritMulNum);
            if (isok == true)
            {
                ItemToUpdate.Summary.CriticalStrike.CritMul += CritMulNum;
                if (ItemToUpdate.Details.Type.Contains("Accessory") == false)
                {
                    if (CritMulNum >= 35)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 1;
                    }
                    else if (CritMulNum <= 34 && CritMulNum >= 30)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 2;
                    }
                    else if (CritMulNum <= 29 && CritMulNum >= 25)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 3;
                    }
                    else if (CritMulNum <= 24 && CritMulNum >= 20)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 4;
                    }
                    else if (CritMulNum <= 19)
                    {
                        ItemToUpdate.Mods[modindex].Tier = 5;
                    }
                }
                else //if "Accessory"
                {
                    ItemToUpdate.Mods[modindex].Tier = 2;
                    ItemToUpdate.Summary.CriticalStrike.CritMul = CritMulNum;

                }
            }

        }
        private static void ElementAsExtraElement(int modindex, ref ItemMods ItemToUpdate, string ElementName)
        {
            int ExtraDamageNum = int.Parse(ItemToUpdate.Mods[modindex].FullMod.Replace("% of Physical Damage as Extra " + ElementName + " Damage", "")
                .Replace("% of Elemental Damage as Extra " + ElementName + " Damage", "").Replace("Gain ", "").Replace(" + ", "").Replace(" during effect", ""));
            switch (ElementName)
            {
                case "Cold":
                    ItemToUpdate.Summary.Attack.ColdExtraPerc = ExtraDamageNum;
                    break;
                case "Fire":
                    ItemToUpdate.Summary.Attack.FireExtraPerc = ExtraDamageNum;
                    break;
                case "Lightning":
                    ItemToUpdate.Summary.Attack.LightningExtraPerc = ExtraDamageNum;
                    break;
                case "Chaos":
                    if (ItemToUpdate.Mods[modindex].FullMod.Contains("Physical"))
                        ItemToUpdate.Summary.Attack.ChaosExtraPerc = ExtraDamageNum;
                    else if(ItemToUpdate.Mods[modindex].FullMod.Contains("Elemental"))
                        ItemToUpdate.Summary.Attack.ElementalAsChaosExtraPerc = ExtraDamageNum;
                    break;
                default:
                    break;
            }
            if (ExtraDamageNum >= 36)
            {
                ItemToUpdate.Tier1Count++;
                ItemToUpdate.Mods[modindex].Tier = 1;
            }
            else if (ExtraDamageNum < 36 && ExtraDamageNum >= 26)
            {
                ItemToUpdate.Mods[modindex].Tier = 2;
            }
            else if (ExtraDamageNum < 26 && ExtraDamageNum >= 15)
            {
                ItemToUpdate.Mods[modindex].Tier = 3;
            }
            else if (ExtraDamageNum < 15)
                ItemToUpdate.Mods[modindex].Tier = 4;
        }
    }
}
