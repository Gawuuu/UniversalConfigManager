using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Photino.NET;
using UCM.Server.Setup;

class Program
{
    // 1. 回归传统的 void Main，避免 async Main 带来的 STA 线程隐患
    [STAThread]
    static void Main(string[] args)
    {
        // 创建 Web 应用构建器
        var app = AppEntry.Build(args);
        
        // 绑定随机端口
        app.Urls.Add("http://127.0.0.1:0");

        // 2. 启动 Server (非阻塞)
        // 注意：这里我们手动 Wait，确保 Server 启动后再往下走
        app.StartAsync().GetAwaiter().GetResult();

        // 3. 获取端口
        var server = app.Services.GetRequiredService<IServer>();
        var addressFeature = server.Features.Get<IServerAddressesFeature>();
        var address = addressFeature?.Addresses.First() ?? "http://localhost:5000";
        
        Console.WriteLine($"Server started at: {address}");

        // 4. 定义一个临时文件夹给 WebView2 用
        // 避免因为旧的缓存文件损坏导致白屏
        var tempUserDir = Path.Combine(Path.GetTempPath(), "UCM_WebView2_Profile");
        Directory.CreateDirectory(tempUserDir);

        // 5. 启动 Photino
        var window = new PhotinoWindow()
            .SetTitle("Universal Config Manager")
            .SetUseOsDefaultSize(false)
            .SetWidth(1000)
            .SetHeight(800)
            .Center()
            
            // 【关键】强制开启调试工具
            .SetDevToolsEnabled(true)
            .SetContextMenuEnabled(true)
            .SetLogVerbosity(3) // 开启详细日志输出到控制台

            // 【关键】强制指定临时目录，规避缓存问题
            .SetTemporaryFilesPath(tempUserDir)
            
            // 加载地址
            .Load(address);

        // 6. 挂载关闭事件
        window.RegisterWindowClosingHandler((sender, e) =>
        {
            // 窗口关闭时，停止服务器
            app.StopAsync().GetAwaiter().GetResult();
            return false;
        });

        // 7. 阻塞主线程，等待窗口关闭
        window.WaitForClose();
    }
}