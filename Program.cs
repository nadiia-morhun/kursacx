using System;
using System.Windows.Forms;
using HydrologistGuide.Forms;

namespace HydrologistGuide;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}