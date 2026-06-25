using System;
using UnityEngine;

namespace Character
{
    /// <summary>
    /// 生命值组件（挂载于角色 GameObject 上，作为核心逻辑组件）
    /// </summary>
    public class Health : MonoBehaviour
    {
        public int CurrentHP { get; private set; }
        public int MaxHP { get; private set; }

        // 血量变化事件 (当前值, 最大值)
        public event Action<int, int> OnHPChanged;

        /// <summary>
        /// 初始化生命值组件（由读档器调用）
        /// </summary>
        public void Init(int current, int max)
        {
            MaxHP = max;
            CurrentHP = Mathf.Clamp(current, 0, max);
            
            // 立即派发一次事件，通知绑定的 UI 重绘
            OnHPChanged?.Invoke(CurrentHP, MaxHP);
        }

        /// <summary>
        /// 扣减生命值（受到伤害）
        /// </summary>
        public void TakeDamage(int damage)
        {
            if (damage <= 0) return;

            CurrentHP = Mathf.Max(0, CurrentHP - damage);
            OnHPChanged?.Invoke(CurrentHP, MaxHP);

            Debug.Log($"[Health] 角色受到伤害: {damage}，当前血量: {CurrentHP}/{MaxHP}");
            if (CurrentHP <= 0)
            {
                OnDeath();
            }
        }

        /// <summary>
        /// 恢复生命值
        /// </summary>
        public void Heal(int amount)
        {
            if (amount <= 0) return;

            CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
            OnHPChanged?.Invoke(CurrentHP, MaxHP);

            Debug.Log($"[Health] 角色恢复生命: {amount}，当前血量: {CurrentHP}/{MaxHP}");
        }

        private void OnDeath()
        {
            Debug.Log("[Health] 角色已战死！");
        }
    }
}
