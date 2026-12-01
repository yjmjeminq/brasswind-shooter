using UnityEngine;

namespace Brasswind
{
    [CreateAssetMenu(menuName = "Shooter/Stage")]
    public sealed class StageSpec : ScriptableObject
    {
        public string displayName;
        public WaveSpec wave;
        public BossSpec boss;
        public Color sky = new(0.05f, 0.08f, 0.12f);
        public Sprite[] backgroundSprites = new Sprite[3];
        public Color[] backgroundTints = { Color.white, Color.white, Color.white };
        [Min(0.1f)] public float enemyHealthScale = 1f;
        [Min(0.1f)] public float projectileSpeedScale = 1f;
        public AudioClip music;
    }
}
