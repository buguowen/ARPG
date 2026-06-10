using System;


namespace ARPGDemo.Config
{
    [Serializable]
    public class SkillData : IConfigData
    {
        public int id;
        public string prefabPath;

        public int Id => id;
    }

    ///<summary>
    /// [¼¼ÄÜÅäÖÃÀà]
    ///</summary>
    public class SkillConfig : BaseConfig<SkillData>
    {
        protected override string FileName => "Skills";
    }
}