using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.ChromeDomain
{
    public class CleanBrowserCreator
    {
        string m_FromPath;
        string m_ToPath;

        public CleanBrowserCreator(string fromPath, string toPath)
        {
            m_FromPath = fromPath;
            m_ToPath = toPath;
        }

        public void CopyAllAboveSpecificDate(DateTime wantedDatetime)
        {
            foreach (string dirPath in Directory.GetDirectories(m_FromPath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(m_FromPath, m_ToPath));
            }


            foreach (string newPath in Directory.GetFiles(m_FromPath, "*.*", SearchOption.AllDirectories))
            {
                DateTime lastModified = System.IO.File.GetLastWriteTime(newPath);
                if (lastModified >= wantedDatetime)
                {
                    try
                    {
                        File.Copy(newPath, newPath.Replace(m_FromPath, m_ToPath), true);
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

    }
}
