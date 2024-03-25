using LogProject;

namespace PlaylistAdder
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
