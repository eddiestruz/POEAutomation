namespace Logistic
{
    public partial class Handlers
    {
        class ChaosSet
        {
            public bool IsBoots = false;
            public bool IsGloves = false;
            public bool IsHemlet = false;
            public bool IsBody = false;
            public bool IsTwoHandedWeapon = false;
            public bool IsBelt = false;
            public bool IsAmulet = false;
            public int NumberRings = 0;

            public bool CheckIfHaveAll()
            {
                if (IsBoots == true && IsGloves == true && IsHemlet == true && IsBody == true && IsTwoHandedWeapon == true && IsBelt == true && IsAmulet == true && NumberRings >= 2)
                    return true;
                return false;
            }
            public bool CheckIfHaveAllJewleries()
            {
                if (IsBelt == true && IsAmulet == true && NumberRings >= 2)
                    return true;
                return false;
            }
            public bool CheckIfTypeIsNeeded(string ItemType)
            {
                switch (ItemType)
                {
                    case "Helmet":
                        if (IsHemlet == false)
                        {
                            IsHemlet = true;
                            return true;
                        }
                        break;
                    case "Gloves":
                        if (IsGloves == false)
                        {
                            IsGloves = true;
                            return true;
                        }
                        break;
                    case "Boots":
                        if (IsBoots == false)
                        {
                            IsBoots = true;
                            return true;
                        }
                        break;
                    case "Body":
                        if (IsBody == false)
                        {
                            IsBody = true;
                            return true;
                        }
                        break;
                    case "Belt":
                        if (IsBelt == false)
                        {
                            IsBelt = true;
                            return true;
                        }
                        break;
                    case "Two Handed Weapon":
                        if (IsTwoHandedWeapon == false)
                        {
                            IsTwoHandedWeapon = true;
                            return true;
                        }
                        break;
                    case "Ring":
                        if (NumberRings < 2)
                        {
                            NumberRings++;
                            return true;
                        }
                        break;
                    case "Amulet":
                        if (IsAmulet == false)
                        {
                            IsAmulet = true;
                            return true;
                        }
                        break;
                    default:
                        break;
                }
                return false;
            }
        }
    }
}
