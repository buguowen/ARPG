using UnityEngine;
using UnityEngine.UI;
using UI.Framework;

namespace UI.Views
{
    /// <summary>
    /// 战斗内 HUD 视图层（负责血条与技能冷却）
    /// </summary>
    public class HUDView : UIBasePanel
    {
        [Header("血条 Slider 组件")]
        [SerializeField] private Slider hpSlider;

        [Header("技能冷却集中控制器 (方案 B)")]
        [SerializeField] private HUDSkillSlotsView skillSlotsView;

        protected override void Awake()
        {
            base.Awake();
            LayerType = UILayerType.Normal; // 挂载在普通常驻层
        }

        /// <summary>
        /// 开启指定技能的冷却遮罩
        /// </summary>
        public void StartSkillCooldown(int skillId, float startTime, float coolTime)
        {
            if (skillSlotsView != null)
            {
                skillSlotsView.StartCooldown(skillId, startTime, coolTime);
            }
        }

        /// <summary>
        /// 更新血量进度条
        /// </summary>
        public void UpdateHP(int current, int max)
        {
            if (hpSlider != null)
            {
                float hpRatio = (float)current / max;
                hpSlider.value = hpRatio;
            }
        }
    }
}
