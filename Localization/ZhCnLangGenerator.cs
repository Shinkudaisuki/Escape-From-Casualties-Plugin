using MossLib.Base;

namespace EscapeFromCasualties.Injectors.Localization
{
    /// <summary>简体中文语言生成器。</summary>
    public class ZhCnLangGenerator : ModLangGenBase
    {
        protected override string LanguageCode => "zh-CN";

        protected override void BuildLocaleData()
        {
            // 插件通用
            Add("plugin.loaded", "逃离伤亡 已加载");

            // 自定义医疗物品
            Add("item.morphineinjector.name", "吗啡注射器");
            Add("item.morphineinjector.description", "装满大剂量吗啡的一次性注射器，主要用于处理急性和慢性的重度疼痛。");
            
            Add("item.l1injector.name", "L1（去甲肾上腺素）");
            Add("item.l1injector.description", "装有一剂L1的一次性无菌注射器，主要成分是去甲肾上腺素。它是用来短期增加力量和耐力的，还可减少疼痛的影响。它将增强生理反应的执行力，比如“该打还是该跑”。增加水分和能量消耗。");
        
            Add("item.trimadolinjector.name", "曲马多注射器");
            Add("item.trimadolinjector.description", "一种为特种部队行动人员提供的阿片类镇痛剂。它能够促进中枢和脊柱神经细胞中钾离子和钙离子通道的开放，引起细胞膜超极化，并抑制疼痛感。除了镇痛效果，它还能提高战斗能力。药效过后，过量的药物会让机体疲劳。");
        
            Add("item.adrenalineinjector.name", "肾上腺素注射器");
            Add("item.adrenalineinjector.description", "一次性无菌注射器，含有一剂肾上腺素——肾上腺髓质的主要激素。用于在增强生理反应的同时为强烈的肌肉活动做准备。可以短暂提升力量和耐力以及缓解疼痛。");

            Add("item.propitalinjector.name", "Propital");
            Add("item.propitalinjector.description", "军用药物。通过增加嘌呤和嘧啶碱基、RNA、功能性酶促细胞元素的生物合成来刺激再生过程。能够增加新陈代谢、健康和生命力。但是它有长期的副作用。只允许专业医师和护理人员使用。");

            Add("item.etg-c.name", "eTG-change再生兴奋剂注射器");
            Add("item.etg-c.description", "强大的再生过程促进剂。用于伤员受伤后或重伤员运输过程中的快速恢复，只允许专业医师和护理人员使用。有强副作用。");

            Add("item.xtg-12.name", "xTG-12解毒剂");
            Add("item.xtg-12.description", "它能够中和战争中使用过的大多数已知毒素。也能够用于解除一些自然毒素。其成分在血液中时，可提供对毒素的免疫效果。它会导致健康状况下降。");

            Add("item.perfotoran.name", "人造血（蓝血）注射器");
            Add("item.perfotoran.description", "一种能够转运氧气的血液替代品，被用作中毒、辐射的超级解药。它是苏联科学家于20世纪80年代发明的。这是一种基于PFO混合物的亚微米级乳化液。注入血液后，它能暂时加快代谢，并促进组织恢复。过量使用和免疫反应会对健康带来不利影响。");

            Add("item.ahf1-m.name", "AHF1-M兴奋剂注射器");
            Add("item.ahf1-m.description", "基于人类抗血友病因子的军用药物。由 TerraGroup 实验室开发，作为一种强大的凝结剂，专门用于 USEC 行动人员。可以暂时止血，并增强对流血的抵抗力。轻微改善健康指标，会导致脱水。");

            Add("item.zagustin.name", "Zagustin止血剂");
            Add("item.zagustin.description", "军用药物。抑制血纤维蛋白的催化并减慢其向溶纤维蛋白酵素的转化，暂时止血并且增加流血抗性。有导致严重脱水的副作用。");

            Add("item.pnb.name", "PNB（16 号化合物）兴奋剂注射器");
            Add("item.pnb.description", "战斗兴奋剂。由TerraGroup实验室开发，代号PNB。其能短期激活内部肌肉，让它们变为高渗透状态，以此降低人体受到的伤害。它还能同时提高蛋白质的合成速度，加快组织恢复。它被用于在战斗的关键时刻提高机能。仅供特种部队使用。具有一定副作用。");

            Add("item.p22.name", "P22（22 号化合物）兴奋剂注射器");
            Add("item.p22.description", "战斗兴奋剂。由 TerraGroup 实验室开发，编号为P22。当身体组织暴露在外时，它可促使内部肌肉包含被动，使身体组织受到较少的损伤。它被用来在战斗前扩展身体的能力。授权给特种部队士兵使用，有副作用。");
            
            Add("item.meldonin.name", "米屈肼注射器");
            Add("item.meldonin.description", "为运动员研制的药物，让使用者即使在强度更大的训练下也能更快恢复精力。能够在短时间内增加力量、耐力，同时加快恢复速度。但与此同时，米屈肼还有一项未被公布的特性：它能够提升肌肉的内部张力，提升人体组织对物理冲击的抗性。这一性质使得军方将其用作战斗兴奋剂。存在副作用。");

            Add("item.sj1.name", "SJ1 TGLabs战斗兴奋剂注射器");
            Add("item.sj1.description", "战斗兴奋剂。在战斗前注射能够获得力量和耐力。可以降低疼痛敏感度。兴奋剂被允许供特种作战单位使用。由 TerraGroup 实验室开发，上面有SJ1的标记。有副作用。");
        
            Add("item.sj6.name", "SJ6 TGLabs战斗兴奋剂注射器");
            Add("item.sj6.description", "战斗兴奋剂。在战斗前注射能够提高身体能力。兴奋剂被允许供特种作战单位使用。由 TerraGroup 实验室开发，上面有SJ6的标记。有副作用。");

            Add("item.3btg.name", "3-(b-TG) 兴奋剂注射器");
            Add("item.3btg.description", "战斗药物。它对中枢神经系统有刺激作用，可增加感知和注意力。它可以通过给肌肉传递更多更强的信号，来稍微改善肌肉力量。活性物质 3-（b-苯基异丙基）是正二苯胺盐酸盐类化合物。只有军医和医护人员才允许使用。");

            Add("item.2a2btg.name", "2A2-(b-TG)兴奋剂注射器");
            Add("item.2a2btg.description", "TerraGroup继3-(b-TG)之后的又一款新产品。此产品项目旨在创造一种能在远离物资供应点进行侦查或转移时，依然提供战斗支撑的药物。同时，这款产品需要能够进行手工生产。它可以使中枢神经系统长期保持稳定，帮助战斗人员接触不同环境，并提高负重能力。使用此产品时，脱水速度将会提高。");

            Add("item.obdolbos.name", "Obdolbos 鸡尾酒兴奋剂注射器");
            Add("item.obdolbos.description", "装有自制药品的注射器，由 TerraGroup 实验室的前雇员制作，每次带来的副作用都不一样。你大可以冒这个险，反正也没什么损失。");

            Add("item.obdolbos2.name", "Obdolbos 2 鸡尾酒兴奋剂注射器");
            Add("item.obdolbos2.description", "装有Sanitar自制药剂的注射器。这是那款老产品的全新版本。看起来，TerraGroup实验室本身的关闭并没有阻止其实验的进行。");

            Add("item.mule.name", "M.U.L.E. 兴奋剂");
            Add("item.mule.description", "肌肉超大型激励器。它被用来在长途行军之前扩展身体的能力。它能使身体长时间承受更多的重量。它在交通不便地区的作战行动中显示了有效性。授权特种部队士兵使用。由 TerraGroup 实验室开发，标有 M. U. L. E 的记号。");

            Add("item.sj9.name", "SJ9 TGLabs战斗兴奋剂注射器");
            Add("item.sj9.description", "专为特种部队人员定制。它能够在短时间内降低体温，显著减缓代谢。使用SJ9可以显著减少向周围环境散发的热量，同时保持在体内新陈代谢的安全水平上。它被用于夜间行动，让人体在热成像仪器下几乎不可见。");

            Add("item.sj12.name", "SJ12 TGLabs战斗兴奋剂注射器");
            Add("item.sj12.description", "专为特种部队的行动人员设计。其能够减缓某些身体部位的功能，转为恢复体能。此药剂能够强迫下丘脑分泌加压素，使得肾上腺的工作模式发生改变，进而降低体温、提高感知能力。药效结束后，体温通常会直接升高到40-42摄氏度，这是机体系统未能正常工作而产生的代价。");
        }
    }
}
