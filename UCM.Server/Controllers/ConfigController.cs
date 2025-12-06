using Microsoft.AspNetCore.Mvc;
using UCM.Core;

namespace UCM.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly EnvConfigService _envService;
        private readonly JsonConfigService _jsonService;

        // 注入我们在 Program.cs 里注册的两个服务
        public ConfigController(EnvConfigService envService, JsonConfigService jsonService)
        {
            _envService = envService;
            _jsonService = jsonService;
        }

        // 辅助方法：根据 source 参数选择服务
        private IConfigService GetService(string source)
        {
            return source.ToLower() switch
            {
                "env" => _envService,
                "json" => _jsonService,
                _ => throw new ArgumentException("Unknown source. Use 'env' or 'json'.")
            };
        }

        // GET api/config/env (或 json)
        [HttpGet("{source}")]
        public IActionResult GetAll(string source)
        {
            try
            {
                var data = GetService(source).GetAll();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST api/config/env
        [HttpPost("{source}")]
        public IActionResult Set(string source, [FromBody] ConfigItem item)
        {
            try
            {
                GetService(source).Set(item.Key, item.Value ?? "");
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/config/env/MyKey
        [HttpDelete("{source}/{key}")]
        public IActionResult Delete(string source, string key)
        {
            try
            {
                GetService(source).Remove(key);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 获取路径
        [HttpGet("json/path")]
        public IActionResult GetPath()
        {
            return Ok(new { path = _jsonService.GetCurrentPath() });
        }

        // 切换路径
        [HttpPost("json/path")]
        public IActionResult ChangePath([FromBody] PathDto dto)
        {
            try
            {
                _jsonService.SwitchFile(dto.Path);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public class PathDto
        {
            public string Path { get; set; } = string.Empty;
        }
    }
}