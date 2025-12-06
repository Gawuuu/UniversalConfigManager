using UCM.Core;
using UCM.Server.Setup;

// Web 模式入口
var app = AppEntry.Build(args);
// 如果是直接运行 Server (Web模式)，默认用 5000
// 如果是 Desktop 运行，这里不会被执行，因为 Desktop 调用的是 AppEntry.Build
app.Run();