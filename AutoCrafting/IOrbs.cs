using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MouseAndKeyBoardActions;

namespace ORBS
{
    public interface iItemVisual
    {
        string Name { get; set; }
        Color[,] ItemMatrix { get; set; }
        Point LocationPoint { get; set; }
        int Amount { get; set; }
    }
    public class OrbVisual : iItemVisual
    {
        public Color[,] ItemMatrix { get; set; }
        public string Name { get; set; }
        public Point LocationPoint { get; set; }
        public int Amount { get; set; }
        public OrbVisual()
        {
            Amount = 0;
        }
        public void MoveItemToInventoryOrStash()
        {
            Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(LocationPoint);
        }
        public void RefreshLocationPoint(Color[,] Screen, double Similarity)
        {
            LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix, Similarity);
        }
        public void RefreshLocationPoint(Color[,] Screen, double Similarity, int HStart, int HEnd, int WStart, int WEnd)
        {
            LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix, 0.9, HStart, HEnd, WStart, WEnd);
        }
        public void RefreshLocationPoint(Color[,] Screen)
        {
            LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix);
        }
        public void RefreshLocationPoint()
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            RefreshLocationPoint(Screen, 0.9);
        }
        public void RefreshLocationPoint(int HStart, int HEnd, int WStart, int WEnd)
        {
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            RefreshLocationPoint(Screen, 0.9, HStart, HEnd, WStart, WEnd);
        }

        public void GetAmount()
        {
            MouseActions.SetCursorPosProtected(LocationPoint);
            POEMods.Data.MakeaCopy();
            string context = POEMods.Data.GetTextFromClipBoard();
            int SLocation = context.IndexOf("Stack Size:");
            
            string amountInSTR;
             if (SLocation != -1)
            {
                int eLocation = context.IndexOf("/", SLocation);
                amountInSTR = context.Substring(SLocation + 12, eLocation- SLocation-12);
                Amount = int.Parse(amountInSTR.Replace(",",""));
            }

        }
        public OrbVisual(string name, string PathToImg)
        {
            Name = name;
            ItemMatrix = ImageAnalyzer.GetImage(PathToImg);
        }
    }
}
