
using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// Íæ¼Ò×´Ì¬Àà
    ///</summary>
    public class PlayerStatus : CharacterStatus
    {
        [SerializeField] private int maxExp;

        private int exp;
       
        public int Exp => exp;

        protected override void Start()
        {
            base.Start();

            exp = 0;
        } 


        public void CollectExp(int exp)
        {
            this.exp += exp;
        }
        public void LevelUp()
        {
            exp = 0;
            Debug.Log("Player LevelUp");
        }


        public override void Dead()
        {
            Debug.Log("Player Dead");
        }
        public override void OnDamage(int damage)
        {
            base.OnDamage(damage);

            Debug.Log("Player OnDamage");
        }
    }
}