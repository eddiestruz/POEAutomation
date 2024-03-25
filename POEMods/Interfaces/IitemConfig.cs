using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POEMods.Interfaces
{
    public interface IitemConfig
    {
        string FilePath { get; set; }
        void OpenXMLFile();
        void LoadValues();

        int GetElementPrice(string ItemName);
        int GetElementPrice(string ItemName, string optionNum);
        int GetElementPrice(string ItemCategory, string ItemName, string optionNum);

        int GetElementMinValue(string ItemName);
        int GetElementMinValue(string ItemName, string optionNum);
        int GetElementMinValue(string ItemCategory, string ItemName, string optionNum);

    }

    public class abstractItemsConfig : IitemConfig
    {
        public string FilePath { get; set; }
        private XDocument doc;

        public abstractItemsConfig(string FilePath)
        {
            FilePath = System.IO.Directory.GetCurrentDirectory() + @"\Data\Config\ItemPrices.xml";
            doc = XDocument.Load(FilePath);
        }
        public abstractItemsConfig()
        {
            FilePath = System.IO.Directory.GetCurrentDirectory() + @"\Data\Config\ItemPrices.xml";
            doc = XDocument.Load(System.IO.Directory.GetCurrentDirectory() + @"\Data\Config\ItemPrices.xml");
        }

        public void OpenXMLFile()
        {
            Process.Start(FilePath);
        }
        public void LoadValues()
        {
            doc = XDocument.Load(FilePath);
        }

        public int GetElementPrice(string ItemName)
        {
            return GetElementPrice(ItemName, "Option1");
        }
        public int GetElementPrice(string ItemName, string optionNum)
        {
            return GetElementPrice(null, ItemName, optionNum);
        }
        public int GetElementPrice(string ItemCategory, string ItemName, string optionNum)
        {
            ItemName = ItemName.Replace("'", "").Replace(" ", "_").Replace(",", "");
            int Price = 1000;
            if (ItemCategory != null)
                int.TryParse(doc.Root.Element(ItemCategory).Element(ItemName).Element(optionNum).Element("MaxPrice").Value, out Price);
            else
                int.TryParse(doc.Root.Element(ItemName).Element(optionNum).Element("MaxPrice").Value, out Price);

            return Price;
        }

        public int GetElementMinValue(string ItemName)
        {
            return GetElementMinValue(ItemName, "Option1");
        }
        public int GetElementMinValue(string ItemName, string optionNum)
        {
            return GetElementMinValue(null, ItemName, optionNum);
        }

        public int GetElementMinValue(string ItemCategory, string ItemName, string optionNum)
        {
            ItemName = ItemName.Replace("'", "").Replace(" ", "_");
            int MinValue = 1000;
            if (ItemCategory != null)
                int.TryParse(doc.Root.Element(ItemCategory).Element(ItemName).Element(optionNum).Element("MinValue").Value, out MinValue);
            else
                int.TryParse(doc.Root.Element(ItemName).Element(optionNum).Element("MinValue").Value, out MinValue);

            return MinValue;
        }
    }
}
