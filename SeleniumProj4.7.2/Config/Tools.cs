using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumProj.Config
{
    public static class Tools
    {
        public static class Snaps
        {
            public static void SavePic(string FolderPath, string ImageName)
            {
                Rectangle rect = new Rectangle(0, 0, 1920, 1080);
                Bitmap bmp = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppArgb);
                Graphics g = Graphics.FromImage(bmp);
                g.CopyFromScreen(rect.Left, rect.Top, 0, 0, bmp.Size, CopyPixelOperation.SourceCopy);
                bool exists = System.IO.Directory.Exists(FolderPath);
                if (!exists)
                    System.IO.Directory.CreateDirectory(FolderPath);
                bmp.Save(FolderPath + ImageName, ImageFormat.Jpeg);
            }
            public static void MaximizeTheBrowser()
            {
                try { MainTest.Params.driver.Manage().Window.Maximize(); }
                catch (Exception)
                {
                    //MessageBox.Show("Can't Maximize Browser!");//MainTest.Params.ThrowException("Failed To Maximise Window! SnapShot will not appear well! : " + MainTest.Params.defaultdriver.ToString());
                }
                Thread.Sleep(2000);
            }
        }

        static bool IsRowZugi = true;

        public static void Snapshot(string FolderPath, string ImageName)
        {
            Snaps.MaximizeTheBrowser();
            Snaps.SavePic(FolderPath, ImageName);
        }

        public static void SendEmail(string MailSubject, string Recipients, List<string> ProccesssList, List<string> ProccesssResultList, List<string> ImageList)
        {
            if (MainTest.Params.Configuration.SendEmail == true)
            {
                //try { SendTheEmail(MailSubject, Recipients, ProccesssList, ProccesssResultList, ImageList); }
                //catch (Exception) { MainTest.Params.ThrowException("Error in Sending Email! Please Check Recpients List"); }
            }
        }

        //public static void SendTheEmail(string MailSubject, string Recipients, List<string> ProccesssList, List<string> ProccesssResultList, List<string> ImageList)
        //{
        //    Outlook.Application app = new Outlook.Application();
        //    Outlook.MailItem mailItem = app.CreateItem(Outlook.OlItemType.olMailItem);

        //    mailItem.Subject = MailSubject;
        //    mailItem.To = Recipients;

        //    string AddImgHtml = AddImageListToMail(mailItem, ImageList, 800, 600);

        //    string Greetings = GetGreeting();

        //    string TheTable = GetTable(ProccesssList, ProccesssResultList);

        //    string FullBodyText = "<!DOCTYPE html><html><head><style></style></head><body> " + Greetings + TheTable + AddImgHtml + "</body></html>";



        //    mailItem.HTMLBody = FullBodyText;

        //    mailItem.Send();

        //}

        //public static string AddImageListToMail(Outlook.MailItem mailItem, List<string> ImageList, int Width, int Height)

        //{

        //    string AddImgHtml = "";

        //    foreach (var Image in ImageList)

        //        AddImgHtml += AddImageToMail(mailItem, Image, Width, Height);

        //    return AddImgHtml;

        //}

        //public static string AddImageToMail(Outlook.MailItem mailItem, string imageCid, int Width, int Height)

        //{

        //    Outlook.Attachment attachment = mailItem.Attachments.Add(imageCid, Outlook.OlAttachmentType.olEmbeddeditem, null, imageCid);

        //    attachment.PropertyAccessor.SetProperty("http://schemas.microsoft.com/mapi/proptag/0x3712001E", imageCid);

        //    string AddImgHtml = "<p><img src=\"cid:" + imageCid + "\" alt=\"Mountain View\" width=\"" + Width.ToString() + "\" height=\"" + Height.ToString() + "\"><//p>";

        //    return AddImgHtml;

        //}

        public static string GetBgColor()
        {
            string TheColor = "#FFFFFF";
            if (Tools.IsRowZugi)
            {
                TheColor = "#E6E6FA";
                Tools.IsRowZugi = false;
            }
            else
                Tools.IsRowZugi = true;
            return TheColor;
        }

        public static string GetResColor(string Result)
        {
            if (Result.ToLower().IndexOf("fail") != -1)
                return "red";
            return "black";
        }

        public static string GetGreeting()
        {
            string TestRes;
            if (MainTest.Params.IsTestPassed)
                TestRes = "PASSED!";
            else
                TestRes = "FAILED!";
            return "<p><b><font size=\"7\" color=\"black\"> " + MainTest.Params.TestName + "  " + TestRes + " </font></b></p>";
        }

        public static string GetTable(List<string> ProccesssList, List<string> ProccesssResultList)
        {
            string TheTable = "<table style=\"width: 100 % \"><tr><th  bgcolor=\"#000000\"><b><font size=\"4\" color=\"white\">Process Name </font></b></th> <th bgcolor=\"#000000\"><b><font color=\"white\"  size=\"4\" >Result </font></b></th></tr>";
            int i = 0;
            foreach (var item in ProccesssList)
            {
                string Color = GetBgColor();
                string ColorRes = GetResColor(ProccesssResultList[i]);
                TheTable += "<tr bgcolor=\"" + Color + "\" ><td><b><font size=\"4\" color=\"" + ColorRes + "\"> " + item + " </font> </b></td>  <td><b><font size=\"4\" color=\"" + ColorRes + "\"> " + ProccesssResultList[i] + " </font></b></td></tr>";
                i++;
            }
            TheTable += "</table>";
            return TheTable;
        }

        public static void DeleteFilesInFolder(string FolderPath)
        {
            bool exists = System.IO.Directory.Exists(FolderPath);
            if (exists == true)
            {
                System.IO.DirectoryInfo di = new DirectoryInfo(FolderPath);
                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    try { dir.Delete(true); } catch (Exception) { }

                }
            }
        }

        public static void CopyFilesFromFolderToFolder(string SourcePath, string DestinationPath)
        {
            foreach (string dirPath in Directory.GetDirectories(SourcePath, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(dirPath.Replace(SourcePath, DestinationPath));

            foreach (string newPath in Directory.GetFiles(SourcePath, "*.*", SearchOption.AllDirectories))
            {
                try
                {
                    File.Copy(newPath, newPath.Replace(SourcePath, DestinationPath), true);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}
