using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    ///<summary>
    /// 角色状态类
    ///     > 定义角色拥有的各自属性
    ///</summary>
    public class CharacterStatus : MonoBehaviour
    {
        [SerializeField] private int maxHp;

        private int hp;
        private int baseAttack;
        private int baseDef;

        public int Hp => hp;
        public int BaseAttack => baseAttack;
        public int BaseDef => baseDef;

        public bool IsDead => hp<=0;

        protected virtual void Start()
        {
            hp = maxHp;
            baseAttack = 10;
            baseDef = 5;
        }

        public virtual void TakeDamage(int damage)
        {
            if (IsDead) return;

            int finalDamage = Mathf.Max(1, damage - baseDef);

            hp = Mathf.Max(0, hp - finalDamage);
        }
    }
}