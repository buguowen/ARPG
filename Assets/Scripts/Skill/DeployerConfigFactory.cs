
using System.Collections.Generic;

namespace Skill
{
    ///<summary>
    ///
    ///</summary>
    public static class DeployerConfigFactory
    {
        public static ISkillSelector CreateSelector(SkillData data)
        {
            switch(data.config.skillSelectorType)
            {
                case (SkillSelectorType.Sector):
                    return new SectorSelector();
                case (SkillSelectorType.Circle):
                    return new CircleSelector();
                case (SkillSelectorType.Rectangle):
                    return new RectangleSelector();
                default:
                    return new CircleSelector();
            }
        }

        public static List<ISelfImpact> CreateSelfImpact(SkillData data)
        {
            var list = new List<ISelfImpact>();
            //list.Add(new CostSpSelfImpact());
            return list;
        }
        public static List<ITargetImpact> CreateTargetImpact(SkillData data)
        {
            var list = new List<ITargetImpact>();
            list.Add(new DamageTargetImpact());
            return list;
        }
    }
}