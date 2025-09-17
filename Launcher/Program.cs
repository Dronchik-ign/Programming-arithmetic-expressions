using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Замените пути на реальные exe-файлы ваших проектов
        StartInNewConsole(@"C:\Path\To\FirstApp.exe", "");
        StartInNewConsole(@"C:\Path\To\SecondApp.exe", "");
    }

    static void StartInNewConsole(string exePath, string args)
    {
        // "start" откроет отдельное окно консоли для каждого процесса
        var psi = new ProcessStartInfo("cmd.exe", $"/c start \"{System.IO.Path.GetFileNameWithoutExtension(exePath)}\" \"{exePath}\" {args}")
        {
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi);
    }
}