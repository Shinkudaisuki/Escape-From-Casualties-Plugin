using MossLib.Base;

namespace EscapeFromCasualties.Injectors.Localization
{
    /// <summary>英文语言生成器（回退语言）。</summary>
    public class EnLangGenerator : ModLangGenBase
    {
        protected override string LanguageCode => "EN";

        protected override void BuildLocaleData()
        {
            // 插件通用
            Add("plugin.loaded", "Escape From Casualties loaded");

            // 自定义医疗物品
            Add("item.morphineinjector.name", "Morphine Injector");
            Add("item.morphineinjector.description", "A single-use syringe full of morphine. A powerful drug, used primarily to treat both acute and chronic severe pain."); 

            Add("item.l1injector.name", "L1 (Norepinephrine) injector");
            Add("item.l1injector.description", "A sterile disposable syringe with a dose of L1, based on norepinephrine. It is used for short-term increase of strength and endurance, as well as to reduce the pain effect. This activates the implementation of a physiological response such as \"hit or run\". Increases water and energy consumption.");
        
            Add("item.trimadolinjector.name", "Tramadol Stimulant Injector");
            Add("item.trimadolinjector.description", "An opioid synthetic analgesic developed for special forces operatives. It has a central and spinal cord action (promotes the opening of K+ and Ca2+ channels, causes hyperpolarization of membranes and inhibits the conduction of pain impulses). In addition to the analgesic effect, it increases combat characteristics. Overdose leads to exhaustion of the body after the effects wear off.");

            Add("item.adrenalineinjector.name", "Adrenaline Injector");
            Add("item.adrenalineinjector.description", "A sterile disposable syringe with a dose of adrenaline - the main hormone of the adrenal medulla. It is used to enhance the physiological response associated with the preparation of all muscles to increased activity. Temporarily boosts strength and endurance. Relieves the sensation of pain.");

            Add("item.propitalinjector.name", "Propital Regenerative Stimulant Injector");
            Add("item.propitalinjector.description", "A military-issue stimulant permitted to only be used by medical officers and paramedics. It stimulates regeneration processes by increasing the biosynthesis of purine and pyrimidine bases, RNA, functional, and enzymatic cell elements. Increases metabolism, health, and vitality. Has continuous side effects.");

            Add("item.etg-c.name", "eTG-change regenerative stimulant injector");
            Add("item.etg-c.description", "A powerful stimulant for regeneration processes. It is used for rapid recovery of a soldier after injury, or during transportation of heavily wounded personnel. Allowed to be used only by medical officers and paramedics. Has strong side effects.");

            Add("item.xtg-12.name", "xTG-12 antidote injector");
            Add("item.xtg-12.description", "Removes most of the known poisons and toxins used in the combat industry. Can be used to relieve the effects of natural poisons. Gives immunity to poisoning while the components are in the blood system. Can reduce health status.");

            Add("item.perfotoran.name", "Perfotoran (Blue Blood) stimulant injector");
            Add("item.perfotoran.description", "A blood substitute with the function of oxygen transfer, used as a powerful antidote capable of relieving toxins, poisons, and radiation damage. It was developed by Soviet scientists in the 1980s. It is a submicron emulsion based on PFO compounds. Once in the blood, it temporarily speeds up the metabolism and regenerates tissues. Negatively affects health in case of overdose or rejection.");

            Add("item.ahf1-m.name", "AHF1-M stimulant injector");
            Add("item.ahf1-m.description", "A military drug based on human antihemophilic factor. Developed by TerraGroup Labs as a powerful coagulant specifically for USEC operatives. Temporarily stops bleeding and increases resistance to new ones. Slightly improves health indicators, leads to dehydration.");

            Add("item.zagustin.name", "Zagustin hemostatic drug injector");
            Add("item.zagustin.description", "A military-issue drug. Inhibits activators of profibrinolysin and slows down its transformation in fibrinolysin. Temporarily stops the bleeding and increases resistance to bloodloss. Has side effects. Leads to severe dehydration.");

            Add("item.pnb.name", "PNB (Product 16) stimulant injector");
            Add("item.pnb.description", "A combat stimulant. Developed by TerraGroup Labs, labeled PNB. Allows a short-term activation of the inner muscles, bringing them into a state of hypertonicity, which in turn reduces the received damage. At the same time there is an active synthesis of proteins for accelerated tissue regeneration. Used for the expansion of the organism abilities at the key moment of the combat. Allowed for use by Special Forces. Has some side effects.");

            Add("item.p22.name", "P22 (Product 22) stimulant injector");
            Add("item.p22.description", "A combat stimulant. Developed by TerraGroup Labs, marked as P22. It allows the tissues of the body to receive less damage when physically exposed due to passive inclusion in the work of internal muscles. It is used to expand the bodys abilities before a fight. Authorized for use by special forces soldiers. Has side effects.");

            Add("item.meldonin.name", "Meldonin injector");
            Add("item.meldonin.description", "A drug developed for athletes. Allows conducting more intensive training and recovering stamina faster. Temporarily increases strength, endurance, and also accelerates recovery. An undocumented property was also found: it increases the resistance of tissues to physical impact due to internal muscle tension. Because of its properties, it was later adopted by the military as a combat stimulant. Has side effects.");

            Add("item.sj1.name", "SJ1 TGLabs combat stimulant injector");
            Add("item.sj1.description", "A combat stimulant. It is used for gaining strength and endurance before combat. Decreases sensation of pain. Stimulant is allowed for use by the special forces units. Developed by TerraGroup Labs, marked as SJ1. Has side effects.");

            Add("item.sj6.name", "SJ6 TGLabs combat stimulant injector");
            Add("item.sj6.description", "A combat stimulant. It is used to increase the body abilities before combat. Stimulant is allowed to use by the special forces units. Developed by TerraGroup Labs, marked as SJ6. Has side effects.");

            Add("item.3btg.name", "3-(b-TG) stimulant injector");
            Add("item.3btg.description", "Combat drug. It has a stimulating effect on the Central nervous system. Increases perception and attention. It can slightly improve strength indicators, due to more powerful signals to the muscles. The active substance is 3-(b-Phenylisopropyl)-sydnonimine hydrochloride. Allowed for use only by military doctors and paramedics.");

            Add("item.2a2btg.name", "2A2-(b-TG) stimulant injector");
            Add("item.2a2btg.description", "TerraGroup's next development after the 3-(b-TG) stimulant. The goal of the project was to obtain a drug that would give an advantage in reconnaissance and crossing combat zones far away from supply points. At the same time, the drug is required to be manufacturable in handicraft conditions. The obtained substance allows to keep the CNS in tone for a long period of time, which positively affects the fighter's efficiency to assess the environment, and also enhances their ability to carry equipment. The stimulant’s effective duration is accompanied by increased loss of hydration.");

            Add("item.obdolbos.name", "Obdolbos cocktail injector");
            Add("item.obdolbos.description", "A syringe with a homemade drug, authored by a former employee of TerraGroup Labs. The negative effects are different each time. You could take the risk, got nothing to lose anyway.");

            Add("item.obdolbos2.name", "Obdolbos 2 cocktail injector");
            Add("item.obdolbos2.description", "A syringe with a homemade drug, developed by Sanitar. A new version of the old classic. Looks like TerraGroup Labs' experiments did not end with the closure of TerraGroup Labs itself.");

            Add("item.mule.name", "M.U.L.E. stimulant injector");
            Add("item.mule.description", "Muscular Ultra Large Exciter. It is used to expand the body's abilities before long marches. It allows the body to carry an increased weight for a long time. It has shown effectiveness in combat operations in areas where transport is not available. Authorized for use by special forces soldiers. Developed by TerraGroup Labs, marked with the name M. U. L. E.");

            Add("item.sj9.name", "SJ9 TGLabs combat stimulant injector");
            Add("item.sj9.description", "Designed for special forces personnel. It makes it possible to reduce the human body temperature for a short time, significantly slowing down the metabolism. The use of SJ9 leads to a significant reduction in the amount of heat released into the environment, while maintaining a safe level of metabolism inside. It is used during night operations, allowing to be hardly visible for thermal imaging devices.");

            Add("item.sj12.name", "SJ12 TGLabs combat stimulant injector");
            Add("item.sj12.description", "Developed for the operatives of special units. Slows down some functions of the body and they temporarily start working with energy regeneration. The drug forces the release of vasopressin in the hypothalamus, which leads to a change in the work of the adrenal glands, lowers body temperature and increases perception. After the end of the action, there is usually a jump in temperature to 40-42 degrees as a compensation for the incorrect functioning of the body systems.");
        }
    }
}
