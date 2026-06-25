namespace Character
{
    /// <summary>
    /// 主角本地存档数据结构（核心数据层，仅包含血量）
    /// </summary>
    [System.Serializable]
    public class PlayerSaveData
    {
        public int currentHP;
        public int maxHP;

        public PlayerSaveData()
        {
            currentHP = 80;
            maxHP = 100;
        }
    }
}
