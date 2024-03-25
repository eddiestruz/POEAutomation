using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrowserOpener
{
    public class Security
    {
        static string pass = null;
        static public string Pass
        {
            get
            {
                if (pass == null)
                    pass = Console.ReadLine();
                return pass;
            }
        }

        public static bool SecurityPass()
        {
            var name = encrtyptName(Pass);

            if (name.Equals("ib{bjlb"))
                return true;
            return false;
        }

        public static string decryptName(string text)
        {
            var name = text.ToCharArray();

            for (int i = 0; i < name.Length; i++)
            {
                name[i] = (char)(name[i] - 1);
            }

            return new string(name);
        }

        public static string encrtyptName(string text)
        {
            var name = text.ToCharArray();

            for (int i = 0; i < name.Length; i++)
            {
                name[i] = (char)(name[i] + 1);
            }

            return new string(name);
        }
    }
}
