using ARPGDemo.Character;
using Common;
using ns;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace ARPGDemo.Skill
{
    ///<summary>
    ///技能管理器
    ///</summary>
    public class CharacterSkillManager : MonoBehaviour
    {
        //技能列表
        public SkillData[] skillArray;

        private void Awake()
        {
            for (int i = 0; i < skillArray.Length; i++)
            {
                InitSkill(skillArray[i]);
            }
        }
        //初始化技能
        private void InitSkill(SkillData skillData)
        {
            skillData.skillPrefab = ResourceManager.Load<GameObject>(skillData.prefabName);
            skillData.Owner = gameObject;
        } 
        //准备技能 - 找到技能{id-skill} 冷却 法力
        public SkillData PrepareSkill(int id)
        {
            SkillData skillData =  skillArray.Find(s=> s.skillID == id);
            //SkillData skillData = ArrayHelper.Find(skillArray,s=>s.skillID == id);
            float Sp = GetComponent<CharacterStatus>().SP;
            if (skillData != null && skillData.coolRemain <= 0 && skillData.costSP <= Sp)
                return skillData;
            else return null;

        }
        //生成技能
        public void GenerateSkill(SkillData skillData)
        {
            //生成技能
            //GameObject skillGO =  Instantiate(skillData.skillPrefab, transform.position, transform.rotation);
            //生成技能预制件
            GameObject skillGO = GameObjectPool.Instance.CreateObject
                (skillData.prefabName, skillData.skillPrefab, transform.position, transform.rotation);
            
            //释放技能
            SkillDeployer deployer = skillGO.GetComponent<SkillDeployer>(); //获取 技能预制件 上挂的 技能释放器
            deployer.SkillData = skillData;     //传递技能数据

            deployer.DeploySkill();     //执行技能效果

            //销毁技能
            //Destroy(skillGO,skillData.durationTime);
            GameObjectPool.Instance.CollectObject(skillGO,skillData.durationTime);
            //技能冷却
            StartCoroutine(CoolTimeDown(skillData));
        }
        //冷却时间 倒计时
        private IEnumerator CoolTimeDown(SkillData skillData)
        {
            skillData.coolRemain = skillData.coolTime;

            while (skillData.coolRemain >= 1)
            {
                yield return new WaitForSeconds(1);
                skillData.coolRemain--;
            }
        }
    }
}