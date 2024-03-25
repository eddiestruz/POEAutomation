using Logistic;
using System.Drawing;

namespace POEAutomation.Areas.Abstraction
{
    public interface IArea
    {
        bool GoGoGo(StashHandler stashHandler, Color[,] SkillIconInTown);
        bool WaitUntilOutOfTown();
        bool CheckIfInOrOutOfTown();

        bool GoToHideOutStoreAndSellItems(StashHandler stashHandler); //DoStashActions

        bool OpenNewInstance();
        bool ReachWPInTownFromAnywhereAndStartNEwInstance();
        bool ReStartGameLoginAndStartNewInstanceUntilWorks();
    }
}
