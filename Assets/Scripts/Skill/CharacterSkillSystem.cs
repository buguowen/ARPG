using ARPGDemo.Character;
using Common;
using Config;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    ///<summary>
    /// 角色技能系统
    ///</summary>
    public class CharacterSkillSystem : MonoBehaviour
    {
        [SerializeField] private SkillData[] skills;

        private CharacterAnimation chAnim;
        private AnimationEventBehaviour animEventBehaviour;

        private Dictionary<int, float> skillCoolDowns = new Dictionary<int, float>();
        private SkillData currentSkill;

        // 技能冷却开始事件。参数：技能ID，冷却开始时间(Time.time)，冷却总时长
        public event System.Action<int, float, float> OnSkillCooldownStarted;

        private void Awake()
        {
            chAnim = GetComponentInChildren<CharacterAnimation>();
            animEventBehaviour = GetComponentInChildren<AnimationEventBehaviour>();
        }
        private void OnEnable()
        {
            animEventBehaviour.attackHandler += GenerateSkill;
        }
        private void OnDisable()
        {
            animEventBehaviour.attackHandler -= GenerateSkill;
        }
        public bool UseSkill(int id)
        {
            // 1. 寻找
            currentSkill = null;
            foreach (SkillData skill in skills)
            {
                if (skill.config.id == id)
                {
                    currentSkill = skill;
                    break;
                }
            }
            if (currentSkill == null)
            {
                Debug.Log($"[UseSkill] 无法找到ID");
                return false;
            } 

            // 2. 冷却时间
            if(skillCoolDowns.ContainsKey(id))
            {
                if (Time.time < skillCoolDowns[id] + currentSkill.config.coolTime) 
                    return false;
            }

            // 3. 冷却与释放
            skillCoolDowns[id] = Time.time;
            chAnim.PlayAnimation(currentSkill.config.animName);

            // 触发事件通知UI层
            OnSkillCooldownStarted?.Invoke(id, Time.time, currentSkill.config.coolTime);

            return true;
        }
        public void GenerateSkill()
        {
            GameObject skillPrefab = null;
            if (currentSkill.config.skillPrefab!=null)
            {
                Debug.Log("[开始生成技能预制体]");
                skillPrefab = GameObjectPool.Instance.CreateGameObject(
                    currentSkill.config.skillPrefab.name,
                    currentSkill.config.skillPrefab,
                    transform.position,
                    transform.rotation
                );
                Debug.Log("[生成预制体成功]");
            }
            if(skillPrefab == null)
            {
                Debug.Log("[生成预制体] 无法找到 null");
                return;
            }

            Debug.Log("[正在释放技能]");
            SkillDeployer deployer = skillPrefab.GetComponent<SkillDeployer>();
            currentSkill.owner = this.gameObject;
            deployer.SkillData = currentSkill;
            deployer.DeploySkill();
            Debug.Log("[释放技能完成]");
        }
    }
}