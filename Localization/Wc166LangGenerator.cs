namespace EscapeFromCasualties.Injectors.Localization
{
    /// <summary>
    /// WC1.6.6 自定义翻译包的语言生成器。
    /// 继承 <see cref="ZhCnLangGenerator"/>，复用同一份简体中文条目，仅改变语言代码。
    /// 新增/修改中文翻译只需维护 ZhCnLangGenerator。
    /// </summary>
    public class Wc166LangGenerator : ZhCnLangGenerator
    {
        protected override string LanguageCode => "WC1.6.6";
    }
}

