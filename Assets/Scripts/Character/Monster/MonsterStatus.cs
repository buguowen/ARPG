
using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    /// µÐÈË×´Ì¬Àà
    ///</summary>
    public class MonsterStatus : CharacterStatus
    {
        [SerializeField] private int giveExp;

        public int GiveExp => giveExp;

        public override void Dead()
        {
            Debug.Log("Monster Dead");
        }
        public override void OnDamage(int damage)
        {
            base.OnDamage(damage);

            Debug.Log("Monster OnDamage");
        }
    }
}