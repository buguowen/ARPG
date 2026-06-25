using UnityEngine;
using UnityEngine.UI;

namespace UI.Views
{
    /// <summary>
    /// 技能栏冷却遮罩集中管理组件（方案 B，挂载在 SkillItemSlots 父物体上）
    /// </summary>
    public class HUDSkillSlotsView : MonoBehaviour
    {
        [Header("技能冷却遮罩 Image 数组 (索引直接对应技能 ID)")]
        [SerializeField] private Image[] cooldownMasks;

        // 记录每个技能的冷却状态
        private float[] startTimes;
        private float[] coolTimes;
        private bool[] isCooling;

        private void Awake()
        {
            int count = cooldownMasks != null ? cooldownMasks.Length : 0;
            startTimes = new float[count];
            coolTimes = new float[count];
            isCooling = new bool[count];
        }

        /// <summary>
        /// 开启指定技能的冷却计时器
        /// </summary>
        public void StartCooldown(int skillId, float startTime, float coolTime)
        {
            if (cooldownMasks == null || skillId < 0 || skillId >= cooldownMasks.Length) return;

            startTimes[skillId] = startTime;
            coolTimes[skillId] = coolTime;
            isCooling[skillId] = true;

            if (cooldownMasks[skillId] != null)
            {
                cooldownMasks[skillId].gameObject.SetActive(true);
                cooldownMasks[skillId].fillAmount = 1f;
            }
        }

        private void Update()
        {
            if (cooldownMasks == null) return;

            for (int i = 0; i < cooldownMasks.Length; i++)
            {
                if (!isCooling[i]) continue;

                float elapsed = Time.time - startTimes[i];
                float remaining = coolTimes[i] - elapsed;

                if (remaining <= 0)
                {
                    isCooling[i] = false;
                    if (cooldownMasks[i] != null)
                    {
                        cooldownMasks[i].fillAmount = 0f;
                        cooldownMasks[i].gameObject.SetActive(false); // 冷却完毕，隐藏遮罩
                    }
                }
                else
                {
                    if (cooldownMasks[i] != null)
                    {
                        cooldownMasks[i].fillAmount = remaining / coolTimes[i];
                    }
                }
            }
        }
    }
}
