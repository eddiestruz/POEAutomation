using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.Config
{
    public static class iActivateObject
    {
        public static string OrgSelectorType;
        public static string OrgSelectorValue;
        public static string[] Type;
        public static string[] Value;

        public static void GetIdentifiers(string SelectorType, string SelectorValue)
        {
            OrgSelectorType = SelectorType;
            OrgSelectorValue = SelectorValue;
            Type = SelectorType.Split('/');
            Value = SelectorValue.Split('/');
        }
    }
}
