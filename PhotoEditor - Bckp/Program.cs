using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PhotoEditor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var t = new Thread((ThreadStart)(() =>
            //{
            //    var picform = new Form1();
            //    picform.ShowDialog();
            //}));

            //t.SetApartmentState(ApartmentState.STA);
            //t.Start();
            //t.Join();
            //Console.WriteLine("editor started");
            //Console.ReadKey();

            var t = new Thread((ThreadStart)(() =>
            {
                Editor editor = new Editor();
                editor.ShowDialog();
            }));

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            Console.WriteLine("editor started");
            Console.ReadKey();

        }
    }
}
