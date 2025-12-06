using System.Collections;

namespace UCM.Core
{
    public class EnvConfigService : IConfigService
    {
        private const string SourceName = "Environment";

        public List<ConfigItem> GetAll()
        {
            var result = new List<ConfigItem>();
            // 获取当前进程的所有环境变量
            foreach (DictionaryEntry de in Environment.GetEnvironmentVariables())
            {
                result.Add(new ConfigItem
                {
                    Key = de.Key.ToString() ?? "",
                    Value = de.Value?.ToString(),
                    Source = SourceName
                });
            }
            return result;
        }

        public string? Get(string key)
        {
            return Environment.GetEnvironmentVariable(key);
        }

        public void Set(string key, string value)
        {
            // 1. 判断当前是不是 Windows
            if (OperatingSystem.IsWindows())
            {
                // Windows: 存入用户注册表，永久生效
                Environment.SetEnvironmentVariable(key, value, EnvironmentVariableTarget.User);
            }
            else
            {
                // Linux/Mac: 只能修改当前进程环境 (重启程序失效)
                Environment.SetEnvironmentVariable(key, value, EnvironmentVariableTarget.Process);

                Console.WriteLine($"[Warning] Linux下无法永久设置环境变量 {key}，仅当前进程有效。");
            }
        }

        public void Remove(string key)
        {
            if (OperatingSystem.IsWindows())
            {
                Environment.SetEnvironmentVariable(key, null, EnvironmentVariableTarget.User);
            }
            else
            {
                Environment.SetEnvironmentVariable(key, null, EnvironmentVariableTarget.Process);
            }
        }
    }
}