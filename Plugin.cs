using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using MossLib.Tool;
using EscapeFromCasualties.Injectors.Localization;
using EscapeFromCasualties.Injectors.Items;

namespace EscapeFromCasualties.Injectors
{
    [BepInPlugin("com.user.escapefromcasualties", "Escape From Casualties Plugin", "1.0.0")]
    [BepInDependency("com.rushellxyz.rshlib", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("org.explosivehydra.mosslib", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public static string ModPath =>
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);


        private void Awake()
        {
            var harmony = new Harmony("com.user.escapefromcasualties");
            harmony.PatchAll();

            // 1. 生成语言文件（首次运行写入 Lang/，已有条目不会被覆盖）
            LocaleGenerator.SetLogger(Logger);
            LocaleGenerator.Register(new EnLangGenerator(), Logger);
            LocaleGenerator.Register(new ZhCnLangGenerator(), Logger);
            LocaleGenerator.Register(new Wc166LangGenerator(), Logger);
            LocaleGenerator.GenerateAll();

            // 2. 初始化本地化访问入口
            ModLocale.Initialize(Logger);

            // 3. 注册自定义物品
            CustomItems.RegisterAll(Logger);

            Logger.LogInfo(ModLocale.Get("plugin.loaded"));
        }
    }
}
