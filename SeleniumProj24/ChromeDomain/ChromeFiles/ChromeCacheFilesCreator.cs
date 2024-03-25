using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.ChromeDomain.ChromeFiles
{
    public class ChromeCacheFilesCreator
    {
        string m_RootDir;
        string m_FromPath;
        string m_ToPath;

        ChromeDirectoriesGetter m_ChromeDirectories;
        public ChromeCacheFilesCreator(string fromPath, string rootDir, string toPath)
        {
            m_FromPath = fromPath;
            m_RootDir = rootDir;
            m_ToPath = toPath;

            m_ChromeDirectories = new ChromeDirectoriesGetter();
        }

        public void CopyRelevantCache()
        {
            ReCreateRootFolder();

            CopyFileFromUserData();
        }

        private void CopyFileFromUserData()
        {
            CopyUserDataFiles(m_FromPath, m_RootDir);

            CreateAndCopyRestOFNeededFilesAndFolders();
        }

        private void CreateAndCopyRestOFNeededFilesAndFolders()
        {
            List<string> notRelevantDirectories = m_ChromeDirectories.GetNotRelevantDirectories();

            var directories = Directory.GetDirectories(m_FromPath, "*", SearchOption.AllDirectories)
                                       .Where(p => !notRelevantDirectories.Any(x => p.Contains(x)))
                                       .ToList();

            foreach (string dirPath in directories)
                Directory.CreateDirectory(dirPath.Replace(m_FromPath, m_ToPath));

            foreach (string newPath in Directory.GetFiles(m_FromPath, "*.*", SearchOption.AllDirectories).Where(p => !notRelevantDirectories.Any(x => p.Contains(x))))
            {
                try
                {
                    File.Copy(newPath, newPath.Replace(m_FromPath, m_ToPath));
                }
                catch (Exception ex)
                {
                }
            }
        }

        private void ReCreateRootFolder()
        {
            if (Directory.Exists(m_RootDir))
            {
                System.IO.DirectoryInfo di = new DirectoryInfo(m_RootDir);
                foreach (FileInfo file in di.GetFiles())
                {
                    try
                    {
                        file.Delete();
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("could not delete file");
                    }
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    try
                    {
                        dir.Delete(true);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            Directory.CreateDirectory(m_RootDir);
        }

        private void CopyUserDataFiles(string fromPath, string toPath)
        {
            var rootPath = new DirectoryInfo(fromPath).Parent.FullName;

            DirectoryInfo d = new DirectoryInfo(rootPath);
            FileInfo[] Files = d.GetFiles("*");

            foreach (var file in Files)
            {
                try
                {
                    File.Copy(file.FullName, file.FullName.Replace(rootPath, toPath));
                }
                catch (Exception ex)
                {
                }
            }
        }
    }
}
