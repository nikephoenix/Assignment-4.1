using System;
using System.Windows.Forms;

namespace Assignment_4._1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1()); // must be Form1
        }
    }
}