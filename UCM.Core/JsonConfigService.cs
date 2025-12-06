using System.Text.Json;

namespace UCM.Core
{
    public class JsonConfigService : IConfigService
    {
        // 核心变量：当前指向的文件路径
        private string _filePath;
        private readonly object _fileLock = new object();

        // 构造函数：只负责定一个初始默认值
        public JsonConfigService(string? initialPath = null)
        {
            if (string.IsNullOrWhiteSpace(initialPath))
            {
                // 默认还是去 AppData 找，保证安全
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string appFolder = Path.Combine(appData, "UniversalConfigManager");
                if (!Directory.Exists(appFolder)) Directory.CreateDirectory(appFolder);
                _filePath = Path.Combine(appFolder, "config.json");
            }
            else
            {
                _filePath = Path.GetFullPath(initialPath);
            }
        }

        // === 简化后的核心功能 ===

        // 1. 给前端看：现在用的是哪个文件？
        public string GetCurrentPath() => _filePath;

        // 2. 给前端改：切换到别的文件去！
        public void SwitchFile(string newPath)
        {
            if (string.IsNullOrWhiteSpace(newPath)) return;
            
            // 仅仅是更新内存里的路径变量
            // 下次 Get/Set 操作时，自然就会去读写这个新路径了
            lock (_fileLock)
            {
                _filePath = Path.GetFullPath(newPath);
                
                // 如果目标文件夹不存在，顺手创建一下，方便用户
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }
        }

        // === 下面是读写逻辑，几乎不用变 ===

        private Dictionary<string, string> LoadData()
        {
            lock (_fileLock)
            {
                // 读的时候，谁是 _filePath 就读谁
                if (!File.Exists(_filePath)) return new Dictionary<string, string>();
                try
                {
                    return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(_filePath)) 
                           ?? new Dictionary<string, string>();
                }
                catch { return new Dictionary<string, string>(); }
            }
        }

        private void SaveData(Dictionary<string, string> data)
        {
            lock (_fileLock)
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                // 写的时候，谁是 _filePath 就写谁
                File.WriteAllText(_filePath, JsonSerializer.Serialize(data, options));
            }
        }

        // 接口实现部分直接调用 LoadData/SaveData 即可，不需要改动
        public List<ConfigItem> GetAll() 
        {
            var data = LoadData();
            return data.Select(kv => new ConfigItem { Key = kv.Key, Value = kv.Value, Source = "JsonFile" }).ToList();
        }
        public string? Get(string key) => LoadData().TryGetValue(key, out var v) ? v : null;
        public void Set(string key, string val) { var d = LoadData(); d[key] = val; SaveData(d); }
        public void Remove(string key) { var d = LoadData(); if(d.Remove(key)) SaveData(d); }
    }
}