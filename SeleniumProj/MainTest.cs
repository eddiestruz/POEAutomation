
using OpenQA.Selenium;
using SeleniumProj.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class MainTest
    {
        public static string ChromDrivePath = @"C:\Users\Eddie\Documents\Visual Studio 2015\Projects\POEAutomation\SeleniumProj\bin\Debug\Data";
        public static TestGlobalParams Params = new TestGlobalParams("1", "Chrome", "SeleniumDB.accdb");
    }
}

