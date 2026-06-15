using System.Reflection;
using BepInEx.Logging;
using MossLib.Base;

namespace EscapeFromCasualties.Injectors.Localization
{
    /// <summary>
    /// 本地化访问入口，基于 MossLib 的 <see cref="ModLocaleBase"/> 封装为单例。
    /// 语言文件从插件目录下的 Lang/ 文件夹加载（EN.json、zh-CN.json ...）。
    /// </summary>
    public class ModLocale : ModLocaleBase
    {
        private static ModLocale _instance;

        /// <summary>在插件 Awake() 中调用，初始化本地化系统。</summary>
        public static void Initialize(ManualLogSource logger)
        {
            _instance = new ModLocale();
            _instance.Initialize(logger, Assembly.GetExecutingAssembly());
        }

        /// <summary>根据键获取本地化字符串，缺失时返回 [key] 占位符。</summary>
        public static string Get(string key) => _instance?.GetString(key) ?? $"[{key}]";

        /// <summary>获取本地化字符串并格式化参数。</summary>
        public static string GetFormat(string key, params object[] args) =>
            _instance?.GetStringFormatted(key, args) ?? $"[{key}]";

        /// <summary>检查翻译键是否存在。</summary>
        public static bool Has(string key) => _instance?.HasKey(key) ?? false;
    }
}
