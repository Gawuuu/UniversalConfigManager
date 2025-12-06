using UCM.Core;

namespace UCM.Server.Setup
{
    public static class AppEntry
    {
        public static WebApplication Build(string[] args)
        {
            // 【关键修复】
            // 显式指定配置：让 ContentRoot 和 WebRoot 始终跟随 EXE 文件所在的目录
            // 这样无论是 dotnet run 还是直接双击 exe，都能找到 bin 目录下的 wwwroot
            var options = new WebApplicationOptions
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory, 
                WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot")
            };

            var builder = WebApplication.CreateBuilder(options);

            // 1. 注册核心服务
            builder.Services.AddSingleton(new EnvConfigService());
            // 方式 1：最推荐！什么都不传，使用系统标准 AppData 目录 (最安全，不丢数据)
            builder.Services.AddSingleton(new JsonConfigService()); 

            // 方式 2：便携模式。传相对路径，自动锁定在程序运行目录下，随身携带
            // builder.Services.AddSingleton(new JsonConfigService("my-config.json"));

            // 方式 3：硬核模式。强制指定绝对路径 (通常用于服务器部署)
            // builder.Services.AddSingleton(new JsonConfigService(@"D:\ServerConfigs\ucm.json"));

            // 修改后：强制加载当前 AppEntry 类所在的程序集（也就是 Server）
            builder.Services.AddControllers()
                .AddApplicationPart(typeof(AppEntry).Assembly);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });

            var app = builder.Build();

            // 2. 配置管道
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseCors("AllowAll");

            // 关键：启用静态文件，让 Angular 能跑起来
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.MapControllers();

            // 关键：如果访问的路径不是API，就返回 index.html (Angular 路由支持)
            app.MapFallbackToFile("index.html");

            return app;
        }
    }
}