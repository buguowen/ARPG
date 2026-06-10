using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    ///<summary>
    /// Íæ¼Ò×´Ì¬Àà
    ///</summary>
    public class PlayerStatus : CharacterStatus
    {
        [SerializeField] private int maxSp;

        private int sp;
        public int Sp => sp;

        protected override void Start()
        {
            base.Start();

            sp = maxSp;
        } 

        public void ConsumeSp(int cost)
        {
            sp = Mathf.Max(0, sp - cost);
        }
    }
}