using UnityEngine;

namespace Common
{
    /// <summary>
    /// 挂载在特效预制体根节点上，确保从对象池取出激活时能够重新播放粒子
    /// </summary>
    public class AutoPlayParticle : MonoBehaviour
    {
        private ParticleSystem[] particles;

        private void Awake()
        {
            // 获取自身及所有子物体的粒子系统
            particles = GetComponentsInChildren<ParticleSystem>();
        }

        private void OnEnable()
        {
            if (particles == null) return;
            
            foreach (var ps in particles)
            {
                ps.Clear();      // 1. 清除上一轮残留的粒子残影
                ps.Play(true);   // 2. 重新播放粒子（参数 true 代表包含所有子物体）
            }
        }
    }
}
