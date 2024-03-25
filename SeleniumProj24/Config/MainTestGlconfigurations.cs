using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.Config
{
    public class MainTestGlconfigurations
    {
        public bool StopOnFailure = false;
        public int TestNumberRuns = 1;
        public int NumberPicks = 0;
        public bool SendEmail = false;
        public bool IsFirstFailureHappend = false;
        public bool IsSnapEveryError = false;
        public string RecipientList;
        public List<string> EmailBody = new List<string>();
        public List<string> EmailBodyResults = new List<string>();
        public List<string> ImageList = new List<string>();

        public MainTestGlconfigurations()
        {
        }
    }

    //public static class RemoteParamsInput
    //{
    //    public static void ReceiveParameters(string[] parameters) // can be added more parameters as IF blocks in Foreach
    //    {
    //        // If Test Run Locally Start UI
    //        if (parameters.Length == 0)
    //        {
    //            //Run TextBox
    //            //Application.Run(new UI());
    //        }
    //        // If Test Run From Jenkins (No UI is needed)

    //        else

    //        {

    //            // parameters must be passed in this way: key=value  (separated with '=')

    //            char separator = '=';

    //            foreach (var item in parameters)

    //            {

    //                string myParam = item.ToLower();

    //                if (myParam.Contains("browser"))

    //                {

    //                    // Will split "browser=chrome" to 2 parts and take 2rd

    //                    MainTest.Params.defaultdriver = myParam.Split(separator)[1];

    //                }

    //                if (myParam.Contains("testnumber"))

    //                {

    //                    // Will split "testnumber=15" to 2 parts and take 2rd

    //                    int num;

    //                    if (int.TryParse(myParam.Split(separator)[1], out num))

    //                    {

    //                        MainTest.Params.TestNum = num.ToString();

    //                    }

    //                }

    //                if (myParam.Contains("clientnumber")) // under construction

    //                {

    //                    // Will split "browser=chrome" to 3 parts and take 3rd

    //                    //MainTest.Params.ClientNumber = myParam.Split(separator)[2];

    //                }

    //            }

    //        }

    //    }
    //}
}
