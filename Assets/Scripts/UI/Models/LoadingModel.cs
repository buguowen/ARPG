using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.Models
{
    [System.Serializable]
    public class LoadingTip
    {
        public string bgImagePath;
        public string tipsTitle;
        public string tipsContent;
    }

    [System.Serializable]
    public class TipsWrapper
    {
        public LoadingTip[] tips;
    }

    /// <summary>
    /// 加载界面数据模型（数据仓库）
    /// </summary>
    public class LoadingModel
    {
        private List<LoadingTip> tipsList = new List<LoadingTip>();

        public LoadingModel()
        {
            LoadTipsFromJson();
        }

        /// <summary>
        /// 从 Resources 下的 Configs/loading_tips.json 读取配置并解析
        /// </summary>
        private void LoadTipsFromJson()
        {
            TextAsset jsonAsset = Resources.Load<TextAsset>("Configs/loading_tips");
            if (jsonAsset != null)
            {
                try
                {
                    TipsWrapper wrapper = JsonUtility.FromJson<TipsWrapper>(jsonAsset.text);
                    if (wrapper != null && wrapper.tips != null)
                    {
                        tipsList.AddRange(wrapper.tips);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"LoadingModel 解析 JSON 失败: {e.Message}");
                }
            }

            // 如果读取失败，注入保底数据
            if (tipsList.Count == 0)
            {
                tipsList.Add(new LoadingTip
                {
                    bgImagePath = "",
                    tipsTitle = "反斩攻击",
                    tipsContent = "配合敌人攻击按下【L1】进行格挡和反斩。"
                });
            }
        }

        /// <summary>
        /// 随机获取一个 Tip 数据
        /// </summary>
        public LoadingTip GetRandomTip()
        {
            if (tipsList.Count > 0)
            {
                int index = UnityEngine.Random.Range(0, tipsList.Count);
                return tipsList[index];
            }
            return null;
        }
    }
}
