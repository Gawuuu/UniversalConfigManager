namespace UCM.Core
{
    // 定义配置项的模型
    public class ConfigItem
    {
        public string Key { get; set; } = string.Empty;
        public string? Value { get; set; }
        public string Source { get; set; } = "Unknown"; // 例如 "EnvVar", "JsonFile"
    }

    // 定义通用接口：不管底层是文件还是环境变量，都要实现这个
    public interface IConfigService
    {
        // 获取所有配置
        List<ConfigItem> GetAll();
        
        // 获取单个
        string? Get(string key);
        
        // 设置 (如果不存在则创建，存在则覆盖)
        void Set(string key, string value);
        
        // 删除
        void Remove(string key);
    }
}