using System;
using System.Collections;
using UnityEngine;

namespace EscapeFromCasualties.Injectors.Utils
{
    /// <summary>
    /// 辅助类，用于等待指定时间后执行一次传入的动作（可携带参数）。
    /// 与每秒重复执行的 CoUtils.instance.DoTimedOp 不同，这里只在延时结束时执行一次。
    /// </summary>
    public static class DelayedActionHelper
    {
        /// <summary>
        /// 等待 <paramref name="delay"/> 秒后执行一次无参动作。
        /// </summary>
        /// <param name="body">目标 Body 对象（用于启动协程）</param>
        /// <param name="action">延时结束后执行的动作</param>
        /// <param name="delay">等待时间（秒）</param>
        public static void Run(Body body, Action action, float delay)
        {
            if (body == null)
            {
                Debug.LogWarning("[DelayedActionHelper] Body is null, action will not run.");
                return;
            }

            body.StartCoroutine(DelayCoroutine(action, delay));
        }

        /// <summary>
        /// 等待 <paramref name="delay"/> 秒后执行一次带一个参数的动作。
        /// </summary>
        public static void Run<T>(Body body, Action<T> action, T arg, float delay)
        {
            Run(body, () => action?.Invoke(arg), delay);
        }

        /// <summary>
        /// 等待 <paramref name="delay"/> 秒后执行一次带两个参数的动作。
        /// </summary>
        public static void Run<T1, T2>(Body body, Action<T1, T2> action, T1 arg1, T2 arg2, float delay)
        {
            Run(body, () => action?.Invoke(arg1, arg2), delay);
        }

        /// <summary>
        /// 等待 <paramref name="delay"/> 秒后执行一次带三个参数的动作。
        /// </summary>
        public static void Run<T1, T2, T3>(Body body, Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3, float delay)
        {
            Run(body, () => action?.Invoke(arg1, arg2, arg3), delay);
        }

        private static IEnumerator DelayCoroutine(Action action, float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            action?.Invoke();
        }
    }
}
