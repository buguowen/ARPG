using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ARPGDemo.Character
{
    public class CharacterStatus:MonoBehaviour
    {
        public CharacterAnimationParameter animParams;  //不在unity编辑器内显示

        public float Hp, maxHP;
        public float SP, maxSP;
        public float baseATK;
        public float defence;
        public float attackInterval;
        public float attackDistance;

        public Animator animator;

        public void Damage(float atk)
        {
            Hp -= atk;
            if (Hp <= 0) Dead();
        }

        public void Dead()
        {
            animator.SetBool(animParams.dead, true);
        }
    }
}
