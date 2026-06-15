using System;
using System.IO;
using System.Collections;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using EscapeFromCasualties.Injectors.Localization;
using EscapeFromCasualties.Injectors.Utils;

namespace EscapeFromCasualties.Injectors.Items
{
    /// <summary>
    /// 通过 RshLib 注册自定义医疗物品。
    /// 物品名称与描述通过 MossLib 本地化系统获取。
    /// </summary>
    public static class CustomItems
    {
        // 物品 ID 前缀，避免与其它模组冲突
        private const string Prefix = "escapefromcasualties.";

        private static ManualLogSource _log;

        // BrainDamageRagdoll 是 Body 的私有实例方法（返回 IEnumerator），编译期无法直接访问，
        // 通过反射缓存其 MethodInfo，再以协程方式调用。
        private static readonly MethodInfo _brainDamageRagdoll = typeof(Body).GetMethod(
            "BrainDamageRagdoll",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        /// <summary>在插件 Awake() 中调用，注册全部自定义物品。</summary>
        public static void RegisterAll(ManualLogSource logger)
        {
            _log = logger;

            RegisterMorphineInjector();
            RegisterL1Injector();
            RegisterTrimadolInjector();
            RegisterAdrenalineInjector();
            RegisterPropitalInjector();
            RegisterETGCInjector();
            RegisterXTG12Injector();
            RegisterPerfotoranInjector();
            RegisterAHF1MInjector();
            RegisterZagustinInjector();
            RegisterPNBInjector();
            RegisterP22Injector();
            RegisterMeldoninInjector();
            RegisterSJ1Injector();
            RegisterSJ6Injector();
            Register3bTGInjector();
            Register2a2bTGInjector();
            RegisterObdolbosInjector();
            RegisterObdolbos2Injector();
            RegisterMULEInjector();
            RegisterSJ9Injector();
            RegisterSJ12Injector();
        }

        private static void RegisterMorphineInjector()
        {
            ItemInfo.Use useAction = (Body body, Item item) => 
            {
                item.condition = 0;
                PainkillerEffect("morphineinjector", body, 305.0f);
                RemoveConcussionEffect("morphineinjector", body);
                body.hunger -= 10f;
                body.thirst -= 15f;
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 30,
                rec = new Recognition(10),
                fullName = ModLocale.Get("item.morphineinjector.name"),
                description = ModLocale.Get("item.morphineinjector.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("morphineinjector", info);
        }

        private static void RegisterL1Injector()
        {
            ItemInfo.Use useAction = (Body body, Item item) => 
            {
                item.condition = 0;
                PainkillerEffect("l1injector", body, 120.0f);
                ExhaustionEffect("l1injector", body, -0.45f, -0.45f, 60.0f);
                SkillBuffEffect("l1injector", body, 2, 1, 0, 120.0f);
                
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.l1injector.name"),
                description = ModLocale.Get("item.l1injector.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("l1injector", info);
        }

        private static void RegisterTrimadolInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                PainkillerEffect("trimadolinjector", body, 180.0f);
                ExhaustionEffect("trimadolinjector", body, -0.5f, -0.5f, 180.0f);
                SkillBuffEffect("trimadolinjector", body, 1, 2, 0, 180.0f);
                RemoveConcussionEffect("trimadolinjector", body, 180.0f);
                StaminaRegenerationEffect("trimadolinjector", body, 3f, 180.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.trimadolinjector.name"),
                description = ModLocale.Get("item.trimadolinjector.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("trimadolinjector", info);
        }

        private static void RegisterAdrenalineInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                PainkillerEffect("adrenalineinjector", body, 60.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("adrenalineinjector", body, -0.8f, -1f, 30.0f), 50.0f);
                SkillBuffEffect("adrenalineinjector", body, 1, 1, 0, 60.0f);
                HealEffect("adrenalineinjector", body, 1f, 15.0f);
                RemoveConcussionEffect("adrenalineinjector", body, 60.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.adrenalineinjector.name"),
                description = ModLocale.Get("item.adrenalineinjector.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("adrenalineinjector", info);
        }

        private static void RegisterPropitalInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                PainkillerEffect("propitalinjector", body, 240.0f);
                SkillBuffEffect("propitalinjector", body, 0, 2, 0, 300.0f);
                HealEffect("propitalinjector", body, 0.25f, 300.0f);
                MetabolismEffect("propitalinjector", body, 0.2f, 300.0f);
                RemoveConcussionEffect("propitalinjector", body, 240.0f);
                DelayedActionHelper.Run(body, () => TunnelVisionEffect("propitalinjector", body, 30.0f), 270.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.propitalinjector.name"),
                description = ModLocale.Get("item.propitalinjector.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("propitalinjector", info);
        }

        private static void RegisterETGCInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                RemoveConcussionEffect("etg-c", body);
                MetabolismEffect("etg-c", body, 0.2f, 90.0f);
                ImmunityEffect("etg-c", body, 60f, 90.0f);
                HealEffect("etg-c", body, 1.625f, 60.0f);
                ExhaustionEffect("etg-c", body, 0.5f, 0f, 60.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("etg-c", body, -3f, 0f, 20f), 65.0f);
                DelayedActionHelper.Run(body, () => { body.sicknessAmount += 5.0f ;}, 65.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.etg-c.name"),
                description = ModLocale.Get("item.etg-c.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("etg-c", info);
        }

        private static void RegisterXTG12Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                DelayedActionHelper.Run(body, () => AntidoteEffect("xtg-12", body, 60f), 6.0f);
                DelayedActionHelper.Run(body, () => { body.sicknessAmount += 5.0f ;}, 6.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 20,
                rec = new Recognition(10),
                fullName = ModLocale.Get("item.xtg-12.name"),
                description = ModLocale.Get("item.xtg-12.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("xtg-12", info);
        }

        private static void RegisterPerfotoranInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                MetabolismEffect("perfotoran", body, 0.05f, 60.0f);
                AntidoteEffect("perfotoran", body, 60.0f);
                BloodRegenerationEffect("perfotoran", body, 3.0f, 60.0f);
                StopBleedingEffect("perfotoran", body, 0.9f, 60.0f);
                AntiRadiationEffect("perfotoran", body, 60.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("perfotoran", body, -1.1f, 0f, 60f), 60.0f);
                DelayedActionHelper.Run(body, () => { body.sicknessAmount += 15.0f ;}, 60.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.perfotoran.name"),
                description = ModLocale.Get("item.perfotoran.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("perfotoran", info);
        }

        private static void RegisterAHF1MInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                StopBleedingEffect("ahf1-m", body, 0.8f, 60.0f);
                ExhaustionEffect("ahf1-m", body, 0.0f, -0.3f, 60.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.ahf1-m.name"),
                description = ModLocale.Get("item.ahf1-m.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("ahf1-m", info);
        }

        private static void RegisterZagustinInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                StopBleedingEffect("zagustin", body, 0.8f, 180.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("zagustin", body, 0.0f, -1.4f, 40.0f), 170.0f);
                DelayedActionHelper.Run(body, () => { body.sicknessAmount += 5.0f ;}, 170.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.zagustin.name"),
                description = ModLocale.Get("item.zagustin.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("zagustin", info);
        }

        private static void RegisterPNBInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                RemoveConcussionEffect("pnb", body, 40.0f);
                SkillBuffEffect("pnb", body, 2, 0, 0, 40.0f);
                HealEffect("pnb", body, 0.75f, 40.0f);
                DelayedActionHelper.Run(body, () => { body.sicknessAmount += 20.0f ;}, 40.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.pnb.name"),
                description = ModLocale.Get("item.pnb.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("pnb", info);
        }

        private static void RegisterP22Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("p22", body, 0, 3, 0, 60.0f);
                DelayedActionHelper.Run(body, () => StaminaRegenerationEffect("p22", body, -0.8f, 60.0f), 65.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 20,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.p22.name"),
                description = ModLocale.Get("item.p22.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("p22", info);
        }

        private static void RegisterMeldoninInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("meldonin", body, 1, 2, 0, 900.0f);
                StaminaRegenerationEffect("meldonin", body, 0.5f, 900.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("meldonin", body, -0.1f, -0.1f, 900.0f), 30.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.meldonin.name"),
                description = ModLocale.Get("item.meldonin.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("meldonin", info);
        }

        private static void RegisterSJ1Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("sj1", body, 2, 2, 0, 180.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("sj1", body, -0.2f, -0.3f, 200.0f), 100.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.sj1.name"),
                description = ModLocale.Get("item.sj1.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("sj1", info);
        }

        private static void RegisterSJ6Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("sj6", body, 0, 3, 0, 240.0f);
                StaminaRegenerationEffect("sj6", body, 2f, 240.0f);
                DelayedActionHelper.Run(body, () => TunnelVisionEffect("sj6", body, 40.0f), 200.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 30,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.sj6.name"),
                description = ModLocale.Get("item.sj6.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("sj6", info);
        }

        private static void Register3bTGInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("3btg", body, 1, 0, 3, 240.0f);
                StaminaRegenerationEffect("3btg", body, 1f, 240.0f);
                DelayedActionHelper.Run(body, () => ExhaustionEffect("3btg", body, -0.2f, 0f, 300.0f), 120.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.3btg.name"),
                description = ModLocale.Get("item.3btg.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("3btg", info);
        }

        private static void Register2a2bTGInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("2a2btg", body, 2, 2, 1, 900.0f);
                ExhaustionEffect("2a2btg", body, 0f, -0.1f, 900.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 60,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.2a2btg.name"),
                description = ModLocale.Get("item.2a2btg.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("2a2btg", info);
        }

        private static void RegisterObdolbosInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff1", body, 1, 0, 0, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff2", body, 0, 1, 0, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff3", body, 0, 0, 1, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff4", body, 0, 1, 0, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff5", body, 0, 0, 1, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    SkillBuffEffect("obdolbos_buff6", body, 0, 1, 0, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    HealEffect("obdolbos", body, 0.25f, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    StaminaRegenerationEffect("obdolbos", body, 1f, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    ExhaustionEffect("obdolbos_debuff1", body, -1f, 0f, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    ExhaustionEffect("obdolbos_debuff2", body, 0f, -1f, 600.0f);
                }
                if (UnityEngine.Random.value < 0.33f)
                {
                    HealEffect("obdolbos_debuff3", body, -50f, 600.0f);
                }
                if (UnityEngine.Random.value < 0.25f)
                {
                    if (_brainDamageRagdoll != null)
                    {
                        body.StartCoroutine((IEnumerator)_brainDamageRagdoll.Invoke(body, null));
                    }
                }
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.obdolbos.name"),
                description = ModLocale.Get("item.obdolbos.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("obdolbos", info);
        }

        private static void RegisterObdolbos2Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("obdolbos2_buff1", body, 4, 4, 2, 1800.0f);
                HealEffect("obdolbos2", body, -0.25f, 1800.0f);
                StaminaRegenerationEffect("obdolbos2", body, -1f, 1800.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.obdolbos2.name"),
                description = ModLocale.Get("item.obdolbos2.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("obdolbos2", info);
        }

        private static void RegisterMULEInjector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("mule", body, 4, 4, 0, 900.0f);
                HealEffect("mule", body, -0.025f, 900.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.mule.name"),
                description = ModLocale.Get("item.mule.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("mule", info);
        }

        private static void RegisterSJ9Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                TemperatureChangeEffect("sj9", body, 30.0f, 300.0f);
                BloodRegenerationEffect("sj9", body, -0.1f, 420.0f);
                DelayedActionHelper.Run(body, () => CausePainEffect("sj9", body, 120.0f), 300.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 40,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.sj9.name"),
                description = ModLocale.Get("item.sj9.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("sj9", info);
        }

        private static void RegisterSJ12Injector()
        {
            ItemInfo.Use useAction = delegate (Body body, Item item)
            {
                item.condition = 0;
                SkillBuffEffect("sj12", body, 0, 0, 3, 600.0f);
                TemperatureChangeEffect("sj12", body, 33.0f, 600.0f);
                ExhaustionEffect("sj12", body, 0.1f, 0.1f, 600.0f);
                DelayedActionHelper.Run(body, () => TemperatureChangeEffect("sj12", body, 40.0f, 300.0f), 605.0f);
                Sound.Play("syringe", body.transform.position, false, true, null, 1f, 1f, false, false);
            };
            ItemInfo.UseLimb useLimbAction = (Limb limb, Item item) => useAction(limb.body, item);
            ItemInfo info = new ItemInfo
            {
                category = "drug",
                slotRotation = 0f,
                usable = true,
                usableOnLimb = true,
                destroyAtZeroCondition = true,
                combineable = false,
                weight = 0.1f,
                scaleWeightWithCondition = false,
                value = 50,
                rec = new Recognition(12),
                fullName = ModLocale.Get("item.sj12.name"),
                description = ModLocale.Get("item.sj12.description"),
                useAction = useAction,
                useLimbAction = useLimbAction
            };
            Register("sj12", info);
        }


        private static void PainkillerEffect(string id, Body body, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_painkiller", delegate
            {
                Limb[] limbs = body.limbs;
                for (int i = 0; i < limbs.Length; i++)
                {
                    limbs[i].pain = Mathf.Max(0, limbs[i].pain - 6);
                }
            }, duration);
        }

        private static void CausePainEffect(string id, Body body, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_causepain", delegate
            {
                Limb[] limbs = body.limbs;
                for (int i = 0; i < limbs.Length; i++)
                {
                    limbs[i].pain += 1f;
                }
            }, duration);
        }

        private static void ExhaustionEffect(string id, Body body, float hungerChange, float thirstChange, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_exhaustion", delegate
            {
                if (body.hunger + hungerChange > 115f)
                {
                    body.hunger = 115f;
                }
                else
                {
                    body.hunger += hungerChange;
                }
                if (body.thirst + thirstChange > 100f)
                {
                    body.thirst = 100f;
                }
                else
                {
                    body.thirst += thirstChange;
                }
            }, duration);
        }

        private static void SkillBuffEffect(string id, Body body, int strChange, int resChange, int intChange, float duration)
        {
            TimedBuffHelper.ApplyTimedBuff(
                body,
                id + "_skillbuff",
                () =>
                {
                    body.skills.STR += strChange;
                    body.skills.RES += resChange;
                    body.skills.INT += intChange;
                },
                () =>
                {
                    body.skills.STR -= strChange;
                    body.skills.RES -= resChange;
                    body.skills.INT -= intChange;
                },
                duration);
            
        }

        private static void HealEffect(string id, Body body, float healAmount, float duration)
        {
            if (healAmount >= 0f)
            {
                CoUtils.instance.DoTimedOp(id + "_heal", delegate
                {
                    Limb[] limbs = body.limbs;
                    float leftHeal = healAmount;
                    float toHeal = 0f;
                    for (int i = 0; i < limbs.Length; i++)
                    {
                        if (limbs[i].muscleHealth < 100f)
                        {
                            toHeal = Mathf.Min(leftHeal, 100f - limbs[i].muscleHealth);
                            leftHeal -= toHeal;
                            limbs[i].muscleHealth += toHeal;
                        }
                    }

                    if (body.bloodVolume < 100f)
                    {
                        body.bloodVolume = Mathf.Min(100f, body.bloodVolume + healAmount);
                    }
                }, duration);
            }
            else
            {
                CoUtils.instance.DoTimedOp(id + "_damage", delegate
                {
                    Limb[] limbs = body.limbs;
                    for (int i = 0; i < limbs.Length; i++)
                    {
                        if (limbs[i].muscleHealth > 0f)
                        {
                            limbs[i].muscleHealth = Mathf.Max(0f, limbs[i].muscleHealth + healAmount);
                        }
                    }

                    body.bloodVolume = Mathf.Max(0f, body.bloodVolume + healAmount);
                }, duration);
            }
        }

        private static void BloodRegenerationEffect(string id, Body body, float bloodChange, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_bloodregen", delegate
            {
                if (body.bloodVolume < 100f)
                {
                    body.bloodVolume = Mathf.Min(100f, body.bloodVolume + bloodChange);
                }
            }, duration);
        }

        private static void TunnelVisionEffect(string id, Body body, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_tunnelvision", delegate
            {
                body.consciousness = Mathf.Lerp(body.consciousness, 70f, 0.5f);
            }, duration);
        }

        private static void RemoveConcussionEffect(string id, Body body)
        {
            body.consciousness = 100f;
        }

        private static void RemoveConcussionEffect(string id, Body body, float duration)
        {
            body.consciousness = 100f;
            CoUtils.instance.DoTimedOp(id + "_removeconcussion", delegate
            {
                body.consciousness = Mathf.Lerp(body.consciousness, 100f, 0.5f);
            }, duration);
        }

        private static void MetabolismEffect(string id, Body body, float sicknessChange, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_metabolism", delegate
            {
                body.sicknessAmount -= sicknessChange;
            }, duration);
        }

        private static void ImmunityEffect(string id, Body body, float immunityChange, float duration)
        {
            body.antibioticImmunityTime += immunityChange;
        }

        private static void AntidoteEffect(string id, Body body)
        {
            body.venomTotal = 0f;
            body.venomCurrent = 0f;
        }

        private static void AntidoteEffect(string id, Body body, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_antidote", delegate
            {
                body.venomTotal = 0f;
                body.venomCurrent = 0f;
            }, duration);
        }

        private static void StopBleedingEffect(string id, Body body, float mutiplier, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_stopbleeding", delegate
            {
                body.internalBleeding *= mutiplier;
                body.strokeAmount -= (1f - mutiplier) * 20f;
                Limb[] limbs = body.limbs;
                for (int i = 0; i < limbs.Length; i++)
                {
                    limbs[i].bleedAmount *= mutiplier;
                }
            }, duration);
        }

        private static void AntiRadiationEffect(string id, Body body, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_antiradiation", delegate
            {
                body.radiationSickness -= 1.0f;
            }, duration);
        }

        private static void StaminaRegenerationEffect(string id, Body body, float staminaChange, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_staminaregen", delegate
            {
                body.stamina += staminaChange;
            }, duration);
        }

        private static void TemperatureChangeEffect(string id, Body body, float targetTemperature, float duration)
        {
            CoUtils.instance.DoTimedOp(id + "_temperaturechange", delegate
            {
                body.temperature = Mathf.Lerp(body.temperature, targetTemperature, 0.1f);
            }, duration);
        }

        // ── 通用注册辅助 ──
        private static void Register(string id, ItemInfo info)
        {
            info.SetTags(); // 新物品必须调用

            string fullId = Prefix + id;
            RshLib.Plugin.RegisterItem(fullId, new RshLib.RshItem
            {
                sprite = LoadSprite(id),
                info = info,
            });

            _log?.LogInfo($"Registered custom item: {fullId}");
        }

        // 原版贴图基准：16px 分辨率搭配 PPU=8，对应世界尺寸 2 单位。
        // 高清贴图必须让 PPU 随实际分辨率等比放大，否则持握时按世界单位绘制会撑爆屏幕。
        private const float BaseSpriteSize = 16f;
        private const float BasePpu = 8.0f;

        /// <summary>从插件目录下的 Sprites/ 文件夹加载 PNG 精灵。</summary>
        private static Sprite LoadSprite(string id)
        {
            string path = Path.Combine(Plugin.ModPath, "Sprites", $"{id}.png");
            byte[] fileData = File.ReadAllBytes(path);
            Texture2D texture = new Texture2D(16, 16);
            texture.LoadImage(fileData);
            // 高清贴图用 Point 过滤会有锯齿，改用 Bilinear 让放大更平滑。
            texture.filterMode = FilterMode.Bilinear;

            // 让世界尺寸保持与基准一致：ppu = BasePpu * (实际分辨率 / 基准分辨率)。
            // 例如 128px 贴图 → ppu = 8 * (128 / 16) = 64 → 世界尺寸仍为 2。
            float ppu = BasePpu * (texture.width / BaseSpriteSize);

            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                ppu);
        }
    }
}
