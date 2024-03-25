using LogProject;
using ManaFistBooster;
using ManaFistBooster.Builds;
using ManaFistBooster.GuardResques;
using ORBS;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POEAutomation
{
    public enum BuildNum
    {
        RF = 1, Summoner = 2
    }

    public class AreaIdentifierPicks
    {
        private OrbVisual _SkillIconInTown;
        private OrbVisual _SkillIconOutTown;
        public BuildNum Build { get;  }
        public Build Char;

        public AreaIdentifierPicks(BuildNum build , string inTownImg, string outTownImg, Build charBuild, ILogger logger)
        {
            Build = build;
            _SkillIconInTown = new OrbVisual("inTown", inTownImg);
            _SkillIconOutTown = new OrbVisual("outTown", outTownImg);


            Char = charBuild;
        }

        public Color[,] SkillIconInTown
        {
            get
            {
                return _SkillIconInTown.ItemMatrix;
            }
        }

        public Color[,] SkillIconOutTown
        {
            get
            {
                return _SkillIconOutTown.ItemMatrix;
            }
        }
    }

}
