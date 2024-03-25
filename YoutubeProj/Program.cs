using LogProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeProj
{
    class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new Logger(@"C:\Users\Eddie\Desktop\temp\Linktree\logger.txt");
            YoutubeWeb youtubeWeb = new YoutubeWeb(logger);

            //youtubeWeb.OpenURLAndAddToList();
            youtubeWeb.OpenURLAndSubscribe();
        }
    }
}
