using POEMods.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POEMods
{
    public class ItemsConfig
    {
        public static string FilePath = System.IO.Directory.GetCurrentDirectory() + @"\Data\Config\ItemPrices.xml";
        public static XDocument doc;
        public static void LoadValues()
        {
            doc = XDocument.Load(FilePath);
        }
        public static int GetElementPrice(string ItemName)
        {
            return GetElementPrice(ItemName, "Option1");
        }
        public static int GetElementPrice(string ItemName, string optionNum)
        {
            ItemName = ItemName.Replace("'", "").Replace(" ", "_");
            int Price = 1000;
            bool isok = int.TryParse(doc.Root.Element(ItemName).Element(optionNum).Element("MaxPrice").Value, out Price);
            return Price;
        }
        public static int GetElementMinValue(string ItemName)
        {
            return GetElementPrice(ItemName, "Option1");
        }
        public static int GetElementMinValue(string ItemName, string optionNum)
        {
            ItemName = ItemName.Replace("'", "").Replace(" ", "_");
            int MinValue = 1000;
            bool isok = int.TryParse(doc.Root.Element(ItemName).Element(optionNum).Element("MinValue").Value, out MinValue);
            return MinValue;
        }
        public static void OpenXMLFile()
        {
            Process.Start(FilePath);
        }
    }

    public class ItemsConfigCategorized : abstractItemsConfig
    {

    }
}
