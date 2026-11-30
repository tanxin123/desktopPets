using Avalonia;
using System;

namespace Spider;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // 单实例：拿不到全局互斥体说明已有一只蜘蛛在运行，直接退出
        using var mutex = new System.Threading.Mutex(true, "Global\\Spider.SingleInstance", out bool createdNew);
        if (!createdNew) return;
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log(e.ExceptionObject as Exception);
        System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (_, e) => { Log(e.Exception); e.SetObserved(); };
        try { BuildAvaloniaApp().StartWithClassicDesktopLifetime(args); }
        catch (Exception ex) { Log(ex); throw; }
    }

    // 崩溃日志：写到 %AppData%\DesktopPet\log.txt，超过 512 KB 就清空重写；写日志本身出错不再向外抛
    static void Log(Exception? ex)
    {
        try
        {
            string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPet");
            System.IO.Directory.CreateDirectory(dir);
            string file = System.IO.Path.Combine(dir, "log.txt");
            if (System.IO.File.Exists(file) && new System.IO.FileInfo(file).Length > 512 * 1024) System.IO.File.Delete(file);
            System.IO.File.AppendAllText(file, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] v{typeof(Program).Assembly.GetName().Version}\n{ex}\n\n");
        }
        catch { }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
