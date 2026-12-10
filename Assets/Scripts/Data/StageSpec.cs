using UnityEngine;
#if BRASSWIND_PACKED_SCENE
// 이전 Windows 플레이어에 들어 있는 씬은 새 직렬화 슬롯을 포함하지 않는다.
using CombatAssetField = System.NonSerializedAttribute;
#else
using CombatAssetField = UnityEngine.SerializeField;
#endif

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
        [CombatAssetField, Min(.1f)] public float bossEndurance = 3.25f;
        [CombatAssetField, Range(.35f,1.5f)] public float bossTempo = .71f;

        // 이전 버전에서 저장한 스테이지에도 새 전투 박자를 적용한다.
        public float BossEndurance => bossEndurance > 0f ? bossEndurance : 3.25f;
        public float BossTempo => bossTempo > 0f ? bossTempo : .71f;
    }
}
