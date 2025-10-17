using ORBS;

namespace AutoCrafting
{
    public class CraftingItems
    {
        
        private CraftingItem _ghastlyEyeJewel = new CraftingItem("GhastlyEyeJewel", @"CraftingItems\GhastlyEyeJewel.jpg", "1920Window");
        private CraftingItem _cobaltJewel = new CraftingItem("GhastlyEyeJewel", @"CraftingItems\CobaltJewel.jpg", "1920Window");
        public CraftingItem GhastlyEyeJewel { get { return _ghastlyEyeJewel; } set { _ghastlyEyeJewel = value; } }
        public CraftingItem CobaltJewel { get { return _cobaltJewel; } set { _cobaltJewel = value; } }
    }
}
