using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace POEMods
{
    public class SearchInvoker
    {
        const int m_PriceFor2GGMods = 5;
        const int m_PriceFor3GGMods = 10;
        const int m_MinLife = 80;

        public static ItemsConfigCategorized itemsConfigCategorized = new ItemsConfigCategorized();
        public static bool IsItemFitESHelmet(object ObjectedItem)
        {
            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;
            if (Item.Summary.PrimerDefences1.EnergyShieldTotal >= 150 && Item.TotalPref < 3 && (Item.Summary.PrimerDefences1.EnergyShieldFlat == 0 || Item.Summary.PrimerDefences1.EnergyShieldPercent == 0 && Item.Summary.PrimerDefences1.EnergyShieldPercentCrafted == 0))
            {
                int CountGoodMods = 0;
                if (Item.Summary.Resistances.FireRes >= 25)
                    CountGoodMods++;
                if (Item.Summary.Resistances.ColdRes >= 25)
                    CountGoodMods++;
                if (Item.Summary.Resistances.LightningRes >= 25)
                    CountGoodMods++;
                //if (Item.TotalSuf < 3)
                //    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Dextirity >= 25)
                    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Intelegence >= 25)
                    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Strengh >= 25)
                    CountGoodMods++;

                if (CountGoodMods >= 2)
                    return true;
            }
            if (Item.Summary.PrimerDefences1.EnergyShieldTotal >= 230)
            {
                int CountGoodMods = 0;
                if (Item.Summary.Resistances.FireRes >= 25)
                    CountGoodMods++;
                if (Item.Summary.Resistances.ColdRes >= 25)
                    CountGoodMods++;
                if (Item.Summary.Resistances.LightningRes >= 25)
                    CountGoodMods++;
                if (Item.TotalSuf < 3 && Item.Summary.PrimerDefences1.EnergyShieldPercentCrafted == 0 && Item.Summary.PrimerDefences1.EnergyShieldFlatCrafted == 0)
                    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Dextirity >= 25)
                    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Intelegence >= 25)
                    CountGoodMods++;
                if (Item.Summary.PrimerAttr.Strengh >= 25)
                    CountGoodMods++;
                if (CountGoodMods >= 3)
                    return true;
            }
            return false;
        }
        public static bool IsItemFitLifeOrESBoots(object ObjectedItem)
        {
            return IsItemFitESBoots(ObjectedItem) || IsItemFitLifeBoots(ObjectedItem);
        }

        public static bool IsItemFitESBoots(object ObjectedItem)
        {
            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;
            int PriceFor2GGMods = 2;
            int PriceFor3GGMods = 4;
            int CountGoodMods = 0;

            if (Item.Summary.PrimerDefences1.EnergyShieldTotal >= 90 && Item.TotalPref < 3 && (Item.Summary.PrimerDefences1.EnergyShieldFlat == 0 || Item.Summary.PrimerDefences1.EnergyShieldPercent == 0 && Item.Summary.PrimerDefences1.EnergyShieldPercentCrafted == 0))
            {
                CountGoodMods = GetNumberOfGoodMods(Item);
                if (CheckifItemWorthBuying(Item, CountGoodMods, PriceFor2GGMods, PriceFor3GGMods))
                    return true;
            }
            if (Item.Summary.PrimerDefences1.EnergyShieldTotal >= 150)
            {
                CountGoodMods = GetNumberOfGoodMods(Item);
                if (Item.TotalSuf < 3 && Item.Summary.PrimerDefences1.EnergyShieldPercentCrafted == 0 && Item.Summary.PrimerDefences1.EnergyShieldFlatCrafted == 0)
                    CountGoodMods++;
                if (CheckifItemWorthBuying(Item, CountGoodMods, PriceFor2GGMods, PriceFor3GGMods))
                    return true;
            }
            return false;
        }

        public static bool IsItemFitLifeBoots(object ObjectedItem)
        {
            int PriceFor2GGMods = m_PriceFor2GGMods;
            int PriceFor3GGMods = m_PriceFor3GGMods;

            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;
            int CountGoodMods = 0;

            if (Item.Summary.PrimerDefences1.LifeTotal >= m_MinLife && Item.Summary.PrimerDefences1.MovementSpeedTotal >= 30)
            {
                CountGoodMods = GetNumberOfGoodMods(Item);
                if (CheckifItemWorthBuying(Item, CountGoodMods, PriceFor2GGMods, PriceFor3GGMods))
                    return true;
            }

            if (Item.Summary.PrimerDefences1.LifeTotal >= m_MinLife && Item.Summary.PrimerDefences1.ManaTotal >= 50 && Item.Summary.PrimerDefences1.MovementSpeedTotal >= 25)
            {
                CountGoodMods = GetNumberOfGoodMods(Item);
                if (CheckifItemWorthBuying(Item, CountGoodMods, PriceFor2GGMods, PriceFor3GGMods))
                    return true;
            }

            if (Item.TotalPref <= 2 && Item.Summary.PrimerDefences1.MovementSpeedTotal >= 25)
            {
                CountGoodMods = GetNumberOfGoodMods(Item);
                if (Item.ChaosPrice <= PriceFor2GGMods && CountGoodMods >= 2)
                    return true;
            }

            return false;
        }

        public static bool IsItemFitConditionsEleClaw(object ObjectedItem)
        {
            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;

            bool IsItemFit = false;
            if (Item.ItemName.IndexOf("Gemini Claw") != -1 ||
                Item.ItemName.IndexOf("Gemini Claw") != -1 ||
                Item.ItemName.IndexOf("Imperial Claw") != -1 ||
                Item.ItemName.IndexOf("Eye Gouger") != -1 ||
                Item.ItemName.IndexOf("Throat Stabber") != -1 ||
                Item.ItemName.IndexOf("Twin Claw") != -1 ||
                Item.ItemName.IndexOf("Noble Claw") != -1
                )
            {

                if (Item.Summary.Attack.FireFlat.Tier <= 2 && Item.Summary.Attack.ColdFlat.Tier <= 2 && Item.Summary.Attack.LightningFlat.Tier <= 2)//preffix
                {
                    if ((Item.Summary.Attack.AttackSpeedBoost > 0 && Item.Summary.CriticalStrike.CritChanceLocal > 0) || (Item.Summary.Attack.AttackSpeedBoost > 0 && Item.TotalSuf < 3) || (Item.TotalSuf < 3 && Item.Summary.CriticalStrike.CritChanceLocal > 0))
                    {
                        IsItemFit = true;
                    }
                }
                else if ((Item.Summary.Attack.FireFlat.Tier <= 2 && Item.Summary.Attack.ColdFlat.Tier <= 2 && Item.TotalPref < 3) || (Item.Summary.Attack.FireFlat.Tier <= 2 && Item.TotalPref < 3 && Item.Summary.Attack.LightningFlat.Tier <= 2) || (Item.TotalPref < 3 && Item.Summary.Attack.ColdFlat.Tier <= 2 && Item.Summary.Attack.LightningFlat.Tier <= 2))  //preffix
                {
                    if ((Item.Summary.Attack.AttackSpeedBoost > 0 && Item.Summary.CriticalStrike.CritChanceLocal > 0))
                    {
                        IsItemFit = true;
                    }
                }
            }
            return IsItemFit;
        }
        public static bool IsItemFitConditionsExtraDmgWeapon(object ObjectedItem)
        {
            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;
            bool IsItemFit = false;
            {
                int MinValue = 20;
                if ((Item.Summary.Attack.ColdExtraPerc >= MinValue && Item.Summary.Attack.FireExtraPerc >= MinValue) || (Item.Summary.Attack.ColdExtraPerc >= MinValue && Item.Summary.Attack.LightningExtraPerc >= MinValue) || (Item.Summary.Attack.LightningExtraPerc >= MinValue && Item.Summary.Attack.FireExtraPerc >= MinValue))//preffix
                {
                    if (Item.Summary.CriticalStrike.CritMul >= 20 || Item.TotalPref < 3)//mul or attack or free mods
                    {
                        IsItemFit = true;
                    }
                }
            }
            return IsItemFit;
        }
        public static bool IsItemFitJewelCondition(object ObjectedItem)
        {
            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;

            if (Item.Summary.CriticalStrike.CritMulSpell >= 40)
                return true;
            if (Item.Summary.CriticalStrike.CritMulSpell >= 29 && Item.Summary.PrimerDefences1.IncreasedLifeTotal >= 5)
                return true;
            if (Item.Summary.CriticalStrike.CritMulSpell >= 31 && Item.Summary.Attack.AttackSpeedBoost >= 6)
                return true;
            if (Item.Summary.CriticalStrike.CritMulSpell >= 17 && Item.Summary.PrimerDefences1.IncreasedLifeTotal >= 5 && Item.Summary.Attack.AttackSpeedBoost >= 6)
                if (Item.ChaosPrice < 40)
                    return true;

            if (Item.Summary.CriticalStrike.CritMulSpell >= 30)
                if (Item.ChaosPrice < 20)
                    return true;
            if (Item.Summary.CriticalStrike.CritMulSpell >= 19 && Item.Summary.PrimerDefences1.IncreasedLifeTotal >= 5)
                if (Item.ChaosPrice < 20)
                    return true;

            //minions check : Minions deal 16% increased Damage
            if (Item.Summary.OtherStats.minionStats.IncreasedMinionDamage >= 14 && Item.Summary.PrimerDefences1.IncreasedLifeTotal >= 5)
                if (Item.ChaosPrice < 20)
                    return true;


            return false;
        }
        public static bool IsItemFitConditionsMultiple(object ObjectedItem)
        {

            POEMods.ItemMods Item = (POEMods.ItemMods)ObjectedItem;
            string ItemName = Item.ItemName.ToLower();
            lock (ItemsSearch.SoundPlayName)
            {
                 ItemsSearch.SoundPlayName = "";


                if (ItemName.Contains("blighted ") && ItemName.Contains(" map"))
                    return true;

                if (Item.Links == 6) //sixlink
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("sixlink"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Tabula.wav";
                        return true;
                    }

                if (ItemName.Contains("advancing fortress"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("advancing fortress"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("alpha's howl"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("alpha's howl"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("anatomical knowledge"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("anatomical knowledge"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }
                if (ItemName.Contains("andvarius"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("andvarius"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }
                if (ItemName.Contains("atziri's promise"))
                    if (DealConfig.AtziriPromiseGoodDeal("atziri's promise", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("atziri's step"))
                {
                    if (DealConfig.AtziriStepGoodDeal("atziri's step", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("aurseize"))
                {
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("aurseize"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("blood_of_the_karui"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("blood of the karui"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("bones of ullr"))
                {
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("bones of ullr"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("burning blood"))
                {
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("burning blood"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("clear mind"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("clear mind"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\ClearMind.wav";
                        return true;
                    }
                
                if (ItemName.Contains("cloak of defiance"))
                {
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("cloak_of_defiance"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("coralito's signature"))
                {
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("coralitos_signature"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                }

                if (ItemName.Contains("devoto's devotion"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("devoto's devotion"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Devotion.wav";
                        return true;
                    }
                if (ItemName.Contains("death's oath"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("death's oath"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("dying sun"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Dying_Sun"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                if (ItemName.Contains("efficient training"))
                    if (DealConfig.EfficientTrainingGoodDeal("efficient training", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }
                if (ItemName.Contains("fortress covenant"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("fortress covenant"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }
                if (ItemName.Contains("fragmented delirium orb"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("fragmented delirium orb"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }

                if (ItemName.Contains("singular delirium orb"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("singular_delirium_orb"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }

                if (ItemName.Contains("cartographer's delirium orb"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("cartographers_delirium_orb"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }

                if (ItemName.Contains("gift to the goddess"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("gift to the goddess"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EfficientTraining.wav";
                        return true;
                    }

                if (ItemName.Contains("le heup of all"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("le_heup_of_all"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("shrieking essence of fear"))
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("essences", "shrieking essence of fear", "Option1"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("shrieking essence of wrath"))
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("essences", "shrieking_essence_of_wrath", "Option1"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("deafening essence of wrath"))
                    if (Item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("essences", "deafening_essence_of_wrath", "Option1"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("goldrim"))
                    if (DealConfig.GoldrimGoodDeal("goldrim", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("healthy mind"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("healthy_mind"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                if (ItemName.Contains("inspired learning"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("inspired learning"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("karui ward"))
                    if (DealConfig.AtziriPromiseGoodDeal("karui_ward", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("lion's roar"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("lions_roar"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("perandus blazon"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("perandus blazon"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("rain of splinters"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("rain_of_splinters"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                if (ItemName.Contains("sadima's touch"))
                    if (DealConfig.SadimasGlovesGoodDeal("sadima's touch", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Sadima.wav";
                        return true;
                    }
                if (ItemName.Contains("soul strike spike"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("soul_Strike_spike"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }
                if (ItemName.Contains("sambodhi's vow"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("sambodhis vow"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("sundance clasped"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("sundance clasped"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("spreading rot"))
                    if (DealConfig.SpreadingRotGoodDeal("spreading_rot", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("tabula"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("tabula"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Tabula.wav";
                        return true;
                    }

                if (ItemName.Contains("the sorrow of the divine"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Sorrow_of_the_Divine"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("thread of hope"))
                    if (DealConfig.ThreadOfHopeGoodDeal("thread_of_hope", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\AtziriPromise.wav";
                        return true;
                    }

                if (ItemName.Contains("tremor rod"))
                    if (DealConfig.TremorRodGoodDeal("tremor_rod", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("transcendent flesh"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("transcendent flesh"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("vixens entrapment"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("vixens_Entrapment"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("obliteration"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("obliteration"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Queen.wav";
                        return true;
                    }

                if (ItemName.Contains("wise oak"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("wise oak"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\WiseOak.wav";
                        return true;
                    }

                if (ItemName.Contains("maligaro's virtuosity"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("maligaro's virtuosity"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\MemoryVault.wav";
                        return true;
                    }

                if (ItemName.Contains("memory vault"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("memory vault"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\MemoryVault.wav";
                        return true;
                    }
                if (ItemName.Contains("divination distillate"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("divination_distillate"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Distilate.wav";
                        return true;
                    }
                if (ItemName.Contains("witchfire brew"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("witchfire brew"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\WitchFire.wav";
                        return true;
                    }
                if (ItemName.Contains("doryani's catalyst"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("doryani's catalyst"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Doryanis.wav";
                        return true;
                    }

                if (ItemName.Contains("rumi's Concoction"))
                        if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("rumis_Concoction"))
                        {
                            ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\TasteOfHate.wav";
                            return true;
                        }

                if (ItemName.Contains("taste of hate"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("taste of hate"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\TasteOfHate.wav";
                        return true;
                    }
                if (ItemName.Contains("primordial harmony"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("primordial_harmony"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Primordial.wav";
                        return true;
                    }
                if (ItemName.Contains("primordial might"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("primordial_might"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Primordial.wav";
                        return true;
                    }

                if (ItemName.Contains("prism guardian"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("prism guardian"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Primordial.wav";
                        return true;
                    }

                if (ItemName.Contains("brute force solution"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("brute force solution"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\BruteFource.wav";
                        return true;
                    }
                if (ItemName.Contains("energy from within"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("energy from within"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\EnergyFromWithin.wav";
                        return true;
                    }

                if (ItemName.Contains("call of the brotherhood"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("call of the brotherhood"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\CombatFocus.wav";
                        return true;
                    }

                if (ItemName.Contains("combat focus"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("combat focus"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\CombatFocus.wav";
                        return true;
                    }
                
                if (ItemName.Contains("conqueror's efficiency"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("conqueror's efficiency"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\CombatFocus.wav";
                        return true;
                    }

                if (ItemName.Contains("tombfist"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Tombfist.wav";
                    return true;
                }
                if (ItemName.Contains("sin trek"))
                    if (DealConfig.SinTrekGoodDeal("sin trek", Item))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\SinTreck.wav";
                        return true;
                    }
                if (ItemName.Contains("goldwyrm"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldwyrm.wav";
                    return true;
                }
                if (ItemName.Contains("shimmeron"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldwyrm.wav";
                    return true;
                }
                if (IsDivinationCard(ItemName, Item))
                {
                    return true;
                }
                if (IsProphecy(ItemName, Item))
                {
                    return true;
                }
                if (IsFussil(ItemName, Item))
                {
                    return true;
                }
                if (ItemName.Contains("enlighten"))
                {
                    if (!ItemName.Contains("the"))
                        return true;
                }

                if (ItemName.Contains("morsu"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                    return true;
                }

                if (ItemName.Contains("ungils harmony"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("ungils harmony"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("unnatural instinct"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("unnatural instinct"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

                if (ItemName.Contains("unending hunger"))
                    if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("unending_hunger"))
                    {
                        ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Goldrim.wav";
                        return true;
                    }

            }
            return false;
        }

        private static bool IsProphecy(string itemName, ItemMods item)
        {
            if (itemName.Contains("the queen's sacrifice"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_queens_sacrifice", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("trash to treasure"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "trash_to_treasure", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("fated connections"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "fated_connections", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("a dishonourable death"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "a_dishonourable_death", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("darktongues shriek"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "darktongues_shriek", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("the bowstring's music"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_bowstrings_music", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("the king's path"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_kings_path", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("twice enchanted"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "twice_enchanted", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("a vision of ice and fire"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "a_vision_of_ice_and_fire", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("a master seeks help jun"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "a_master_seeks_help_jun", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("a master seeks help niko"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "a_master_seeks_help_niko", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("the mentor"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_mentor", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("the misunderstood queen"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_misunderstood_queen", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (itemName.Contains("the ambitious bandit iii"))
            {
                if (item.ChaosPrice <= itemsConfigCategorized.GetElementPrice("prophecies", "the_ambitious_bandit_iii", "Option1"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            return false;
        }
        public static bool IsDivinationCard(string ItemName, POEMods.ItemMods Item)
        {
            if (ItemName.Contains("the king's heart"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the king's heart"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Contains("abandoned wealth"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Abandoned_Wealth"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("beauty through death"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Beauty_Through_Death"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("bowyer's dream"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Bowyers_Dream"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("emperor of purity"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Emperor_of_Purity"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("house of mirrors"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("House_of_Mirrors"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("hunter's reward"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Hunters_Reward"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("immortal resolve"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Immortal_Resolve"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("last hope"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Last_Hope"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("seven years bad luck"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("seven_years_bad_luck"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("squandered prosperity"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("squandered_prosperity"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the bargain"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_bargain"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the betrayal"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_betrayal"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the celestial justicar"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Celestial_Justicar"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Contains("the damned"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_damned"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the doctor"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_doctor"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Contains("the nurse"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Nurse"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the enlightened"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_enlightened"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the escape"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_escape"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            
            else if (ItemName.Contains("the ethereal"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Ethereal"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the fiend"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Fiend"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the hoarder"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Hoarder"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the immortal"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Immortal"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the landing"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Landing"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Equals("the master"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Master"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Contains("the offering"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Offering"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            else if (ItemName.Contains("the professor"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Professor"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the primordial"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Primordial"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the queen") && !ItemName.Contains("the queen's vaults"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Queen"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("a dab of ink"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("A_Dab_of_Ink"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the soul"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Soul"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            else if (ItemName.Contains("the saint's treasure"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Saints_Treasure"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("the celestial stone"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("the_celestial_stone"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("the sephirot"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Sephirot"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the spark and the flame"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Spark_and_the_Flame"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the wind"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Wind"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("the wolven king's bite"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Wolven_Kings_Bite"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("wealth and power"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Wealth_and_Power"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("the samurai's eye"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Samurais_Eye"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("arrogance of the vaal"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Arrogance_of_the_Vaal"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the hunger") && !ItemName.Contains("the hungering swarm"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Hunger"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the last one standing"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Last_One_Standing"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the mayor"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Mayor"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("the soul"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("The_Soul"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            return false;
        }
        private static bool IsFussil(string ItemName, POEMods.ItemMods Item)
        {
            if (ItemName.Contains("bloodstained fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Bloodstained Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }
            if (ItemName.Contains("fractured fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Fractured Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("faceted fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Faceted Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("hollow fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Hollow Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("serrated fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Serrated Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("glyphic fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Glyphic Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("perfect fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Perfect Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("sangled fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Tangled Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("sanctified fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Sanctified Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }

            if (ItemName.Contains("silded fossil"))
            {
                if (Item.ChaosPrice <= ItemsConfig.GetElementPrice("Gilded Fossil"))
                {
                    ItemsSearch.SoundPlayName = System.IO.Directory.GetCurrentDirectory() + @"\Data\Sounds\Kings_Heart.wav";
                    return true;
                }
            }


            return false;
        }

        private static int GetNumberOfGoodMods(POEMods.ItemMods Item)
        {
            int CountGoodMods = 0;
            if (Item.Summary.Resistances.FireRes >= 30)
                CountGoodMods++;
            if (Item.Summary.Resistances.ColdRes >= 30)
                CountGoodMods++;
            if (Item.Summary.Resistances.LightningRes >= 30)
                CountGoodMods++;
            if (Item.Summary.PrimerAttr.Strengh >= 30)
                CountGoodMods++;
            //if (Item.Summary.PrimerAttr.Intelegence >= 30)
            //    CountGoodMods++;

            return CountGoodMods;
        }
        private static bool CheckifItemWorthBuying(POEMods.ItemMods Item, int CountGoodMods, int PriceFor2GGMods, int PriceFor3GGMods)
        {
            if (CountGoodMods >= 2 && Item.ChaosPrice <= PriceFor2GGMods)
                return true;
            if (CountGoodMods >= 3 && Item.ChaosPrice <= PriceFor3GGMods)
                return true;
            if (CountGoodMods == 1 && Item.TotalSuf == 2 && Item.ChaosPrice <= PriceFor2GGMods)
                return true;
            if (CountGoodMods == 2 && Item.TotalSuf == 2 && Item.ChaosPrice <= PriceFor3GGMods)
                return true;
            return false;
        }

    }
    internal class DealConfig
    {
        internal static bool GoldrimGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int ResValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());

                if (Item.ChaosPrice <= price && Item.Summary.Resistances.ToAllResistance >= ResValue)
                    return true;
            }
            return false;
        }
        internal static bool SinTrekGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int ResValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());

                if (Item.ChaosPrice <= price && Item.Summary.PrimerDefences1.EnergyShieldFlat >= ResValue)
                    return true;
            }
            return false;
        }
        internal static bool SpreadingRotGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int ResValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                if (Item.ChaosPrice <= price && Item.Summary.Attack.ChaosPerc >= ResValue)
                    return true;
            }
            return false;
        }
        internal static bool TremorRodGoodDeal(string name, POEMods.ItemMods Item)
        {
            if (Item.ChaosPrice <= ItemsConfig.GetElementPrice(name))
                for (int i = 1; i <= 1; i++)
                {
                    int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                    int Value = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                    if (Item.ChaosPrice <= price) //&& Item.Summary.Attack.IncreasedSpell >= Value)
                        return true;
                }
            return false;
        }

        internal static bool AtziriPromiseGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int BoostValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                if (Item.ChaosPrice <= price && Item.Summary.Attack.ElementalAsChaosExtraPerc >= BoostValue)
                    return true;
            }
            return false;
        }
        internal static bool AtziriStepGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 1; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int BoostValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                if (Item.ChaosPrice <= price)
                    return true;
            }
            return false;
        }
        internal static bool SadimasGlovesGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int BoostValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                if (Item.ChaosPrice <= price && Item.Summary.OtherStats.increasedQuantityofItemsfound >= BoostValue)
                    return true;
            }
            return false;
        }
        internal static bool EfficientTrainingGoodDeal(string name, POEMods.ItemMods Item)
        {
            for (int i = 1; i <= 2; i++)
            {
                int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                int BoostValue = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                if (Item.ChaosPrice <= price && Item.Summary.PrimerAttr.Strengh >= BoostValue)
                    return true;
            }
            return false;
        }

        internal static bool ThreadOfHopeGoodDeal(string name, ItemMods Item)
        {
            if (Item.ChaosPrice <= ItemsConfig.GetElementPrice(name))
                for (int i = 1; i <= 1; i++)
                {
                    int price = ItemsConfig.GetElementPrice(name, "Option" + i.ToString());
                    int Value = ItemsConfig.GetElementMinValue(name, "Option" + i.ToString());
                    if (Item.ChaosPrice <= price) //&& Item.Summary.Attack.IncreasedSpell >= Value)
                        return true;
                }
            return false;
        }
    }

    public class SearchConditions
    {
        public SearchInvoker FunctionInvoker = new SearchInvoker();
        string Condition = "";

        public SearchConditions(string _Condition)
        {
            Condition = _Condition;
        }

        public bool CheckCondition(POEMods.ItemMods Item)
        {
            object[] ObjectedItem = new object[] { Item };
            if (Condition == "")
                return true;

            var IsItemOk = typeof(SearchInvoker).GetMethod(Condition).Invoke(FunctionInvoker, ObjectedItem);
            return (bool)IsItemOk;
        }
    }
}

