
using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// [角色状态类]
    ///     > 定义角色拥有的各自属性
    ///</summary>
    public abstract class CharacterStatus : MonoBehaviour, IOnDamage
    {
        // 静态数据
        [SerializeField] protected int maxHp;
        [SerializeField] protected int maxSp;
        [SerializeField] protected float attackDistance;
        [SerializeField] protected float attackSpeed;
        [SerializeField] protected int baseDef;
        [SerializeField] protected int baseAttack;
        [SerializeField] protected Transform hitFxTF; //受击特效挂点

        // 动态数据
        protected int hp;
        protected int sp;

        public int Sp => sp;
        public int Hp => hp;
        public int BaseAttack => baseAttack;
        public int BaseDef => baseDef;
        public Transform HitFxTF => hitFxTF;

        public bool IsDead => hp<=0;


        protected virtual void Start()
        {
            hp = maxHp;
            sp = maxSp;
        }
        public virtual void OnDamage(int damage)
        {
            if (IsDead) return;

            int finalDamage = Mathf.Max(1, damage - baseDef);

            hp = Mathf.Max(0, hp - finalDamage);
        }
        public abstract void Dead();

        public void ConsumeSp(int cost)
        {
            sp = Mathf.Max(0, sp - cost);
        }
    }
}