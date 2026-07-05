using System.Collections;
using System.Collections.Generic;
using UnityEngine;

///<summary>
///
///</summary>

namespace ARPGDemo.Character
{
    public class EnemyStatus : CharacterStatus
    {
        private void Start()
        {
            animator = GetComponentInChildren<Animator>();
        }
        
    }
}