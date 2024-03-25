using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation
{
    public class MakeActions
    {
        public void DoStartActions(BuildNum build)
        {
            switch (build)
            {
                case BuildNum.RF:
                    StartRF();
                    break;
                case BuildNum.Summoner:
                    StartSummoner();
                    break;
                default:
                    break;
            }
        }

        private void StartSummoner()
        {
            ThrowCorpse();
            RaiseZombie();
            RaiseZombie();
            DrinkManaFlask();
            Thread.Sleep(300);
            RaiseZombie();
            Thread.Sleep(500);
            RaiseZombie();
            Thread.Sleep(500);
            RaiseZombie();
            Thread.Sleep(500);
            RaiseZombie();
        }

        private void DrinkManaFlask()
        {
            System.Windows.Forms.SendKeys.SendWait("a");
        }

        private void RaiseZombie()
        {
            System.Windows.Forms.SendKeys.SendWait("d");
        }

        private void ThrowCorpse()
        {
            System.Windows.Forms.SendKeys.SendWait("q");
            Thread.Sleep(650);
            System.Windows.Forms.SendKeys.SendWait("q");
            Thread.Sleep(650);
        }

        private void StartRF()
        {
            System.Windows.Forms.SendKeys.SendWait("w");
        }
    }
}
