using UnityEngine;

namespace Brasswind
{
    [CreateAssetMenu(menuName = "Shooter/Stage")]
    public sealed class StageSpec : ScriptableObject
    {
        public string displayName;
        public string nativeName;
        public WaveSpec wave;
        public BossSpec boss;
        public Color sky = new(0.05f, 0.08f, 0.12f);
        [Tooltip("출격할 때 보일 원경의 가로 시작 위치입니다. 1에서 다시 0으로 이어집니다.")]
        [Range(0f, 1f)] public float horizonStart;
        public Sprite[] backgroundSprites = new Sprite[3];
        public Color[] backgroundTints = { Color.white, Color.white, Color.white };
        [Min(0.1f)] public float enemyHealthScale = 1f;
        [Min(0.1f)] public float projectileSpeedScale = 1f;
        public AudioClip music;
    }
}
