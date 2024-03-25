using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class ItemStatisticData
    {
        public decimal FinalAvPRice10 = 0;
        public decimal FinalAvPRice20 = 0;
        public decimal FinalAvPRice50 = 0;
        public decimal AvTimeInMinutes10 = 0;
        public decimal AvTimeInMinutes20 = 0;
        public decimal AvTimeInMinutes50 = 0;

        public override string ToString()
        {
            return "| FinalAvPRice10 =" + FinalAvPRice10 +
                   "| FinalAvPRice20 =" + FinalAvPRice20 +
                   "| FinalAvPRice50 =" + FinalAvPRice50 +
                   "| AvTimeInMinutes10 =" + this.AvTimeInMinutes10 +
                   "| AvTimeInMinutes20 =" + this.AvTimeInMinutes20 +
                   "| AvTimeInMinutes50 =" + this.AvTimeInMinutes50;
        }
    }
}
