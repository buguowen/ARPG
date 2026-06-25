using UnityEngine;
using Character;
using Skill;
using UI.Views;

namespace UI.Controllers
{
    /// <summary>
    /// 战斗内 HUD 控制器组件（负责协调生命值与技能冷却）
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        private Health playerHealth;
        private CharacterSkillSystem skillSystem;
        private HUDView view;

        /// <summary>
        /// 初始化控制器，绑定生命值组件 Health、技能系统与视图 View
        /// </summary>
        public void Init(Health health, CharacterSkillSystem skillSystem, HUDView view)
        {
            this.playerHealth = health;
            this.skillSystem = skillSystem;
            this.view = view;

            if (playerHealth != null)
            {
                // 订阅生命值变化事件
                playerHealth.OnHPChanged += OnHPChanged;
                // 初始刷新一次血条显示
                OnHPChanged(playerHealth.CurrentHP, playerHealth.MaxHP);
            }

            if (this.skillSystem != null)
            {
                // 订阅技能冷却开始事件
                this.skillSystem.OnSkillCooldownStarted += OnSkillCooldownStarted;
            }
        }

        private void OnDestroy()
        {
            // 安全解绑事件
            if (playerHealth != null)
            {
                playerHealth.OnHPChanged -= OnHPChanged;
            }
            if (skillSystem != null)
            {
                skillSystem.OnSkillCooldownStarted -= OnSkillCooldownStarted;
            }
        }

        private void OnHPChanged(int current, int max)
        {
            if (view != null)
            {
                view.UpdateHP(current, max);
            }
        }

        private void OnSkillCooldownStarted(int id, float startTime, float coolTime)
        {
            if (view != null)
            {
                view.StartSkillCooldown(id, startTime, coolTime);
            }
        }
    }
}
