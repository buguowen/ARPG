
namespace ARPGDemo.Config
{
    ///<summary>
    /// [配置管理器]
    ///     - 使用: configManager.Skills.Load(id);
    ///</summary>
    public static class ConfigManager
    {
        private static SkillConfig _skill;  //?

        public static SkillConfig Skill     //?
            => _skill ??= new SkillConfig();


        // 预加载所有配置（在游戏加载界面调用）
        public static void PreloadAll()
        {
            _ = Skill;  //?
        }
    }
}