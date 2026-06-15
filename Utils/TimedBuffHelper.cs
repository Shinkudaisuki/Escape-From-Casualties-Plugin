using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeFromCasualties.Injectors.Utils
{
    /// <summary>
    /// 辅助类，用于应用带有开始和结束动作的定时 buff。
    /// </summary>
    public static class TimedBuffHelper
    {
        /// <summary>记录某个 id 当前激活 buff 的状态。</summary>
        private class BuffState
        {
            public float endTime;       // buff 结束的绝对时间（Time.time）
            public Action endAction;     // 结束时执行的动作（取最近一次调用的值）
        }

        private static readonly Dictionary<string, BuffState> _active =
            new Dictionary<string, BuffState>();

        /// <summary>
        /// 应用定时 buff：立即执行开始动作，等待指定时间后执行结束动作。
        /// 若同一 id 的 buff 仍在持续中再次调用，则只刷新持续时间（不会重复执行开始动作）：
        /// 默认取 max(剩余时间, 本次 duration)，stackDuration 为 true 时取 (剩余时间 + 本次 duration)。
        /// </summary>
        /// <param name="body">目标 Body 对象（用于启动协程）</param>
        /// <param name="id">buff 标识符，相同 id 视为同一 buff</param>
        /// <param name="startAction">开始时立即执行的动作（重复调用时不再执行）</param>
        /// <param name="endAction">持续时间结束后执行的动作</param>
        /// <param name="duration">持续时间（秒）</param>
        /// <param name="stackDuration">
        /// 重复调用时的续时方式：false（默认）取剩余时间与本次 duration 的较大值；
        /// true 则将剩余时间与本次 duration 相加。
        /// </param>
        public static void ApplyTimedBuff(
            Body body,
            string id,
            Action startAction,
            Action endAction,
            float duration,
            bool stackDuration = false)
        {
            if (body == null)
            {
                Debug.LogWarning($"[TimedBuffHelper] Body is null for buff '{id}'");
                return;
            }

            float now = Time.time;

            // buff 仍在持续：只刷新持续时间与结束动作，不重复执行开始动作
            if (_active.TryGetValue(id, out BuffState state))
            {
                float remaining = Mathf.Max(0f, state.endTime - now);
                float newDuration = stackDuration
                    ? remaining + duration
                    : Mathf.Max(remaining, duration);

                state.endTime = now + newDuration;
                state.endAction = endAction;
                return;
            }

            // 新 buff：执行开始动作并启动计时协程
            startAction?.Invoke();
            _active[id] = new BuffState
            {
                endTime = now + duration,
                endAction = endAction,
            };
            body.StartCoroutine(TimedBuffCoroutine(id));
        }

        private static IEnumerator TimedBuffCoroutine(string id)
        {
            // 持续轮询，直到超过结束时间（其间可被刷新而延后）
            while (_active.TryGetValue(id, out BuffState state) && Time.time < state.endTime)
            {
                yield return null;
            }

            if (_active.TryGetValue(id, out BuffState finished))
            {
                finished.endAction?.Invoke();
                _active.Remove(id);
            }
        }
    }
}
