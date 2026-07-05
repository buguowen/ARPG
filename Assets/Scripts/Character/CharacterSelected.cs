using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ARPGDemo.Character
{
    ///<summary>
    ///
    ///</summary>
    public class CharacterSelected : MonoBehaviour
    {
        private GameObject selectGO;
        public string selectedName = "selected";
        public float displayTime = 3;
        private void Start()
        {
            selectGO = transform.Find(selectedName).gameObject;
        }

        private float hideTime;
        public void SetSelectedActive(bool state)
        {
            selectGO.SetActive(state);
            if(state)
            {
                hideTime = Time.time + displayTime;
            }
        }

        private void Update()
        {
            if(hideTime <= Time.time) {SetSelectedActive(false);}
        }
    }
}