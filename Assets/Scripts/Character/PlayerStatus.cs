using System.Collections;
using System.Collections.Generic;
using UnityEngine;

///<summary>
///
///</summary>
namespace ARPGDemo.Character
{
    public class PlayerStatus : CharacterStatus
    {
        
        private void Start()
        {
            animator = GetComponentInChildren<Animator>();
        }

        private void OnGUI()
        {
            // 设置文本样式
            GUIStyle style = new GUIStyle();
            style.fontSize = 20;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleLeft;

            // 在左上角绘制一个背景框
            GUI.Box(new Rect(10, 10, 220, 80), "Player Status");

            // 组装 HP 和 MP (即游戏内的 SP) 信息
            string hudText = string.Format("HP: {0:0}/{1:0}\nMP: {2:0}/{3:0}", Hp, maxHP, SP, maxSP);

            // 在背景框内部绘制文字
            GUI.Label(new Rect(25, 35, 190, 50), hudText, style);
        }


    }
}