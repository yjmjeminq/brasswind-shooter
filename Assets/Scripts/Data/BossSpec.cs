using UnityEngine;

namespace Brasswind
{
    [System.Serializable]
    public struct HullCapsule
    {
        public Vector2 start;
        public Vector2 end;
        [Min(.001f)] public float radius;

        public HullCapsule(Vector2 start, Vector2 end, float radius)
        {
            this.start = start;
            this.end = end;
            this.radius = radius;
        }
    }

    [CreateAssetMenu(menuName = "Shooter/Boss")]
    public sealed class BossSpec : ScriptableObject
    {
        public string displayName = "Iron Sentinel";
        public string nativeName;
        public Sprite sprite;
        public Sprite[] flightFrames = System.Array.Empty<Sprite>();
        [Min(1f)] public float framesPerSecond = 9f;
        public Color tint = Color.white;
        public bool emitsSteam;
        [Tooltip("일제 사격 직전, 탄이 출발할 위치에 수축하는 발광 표식을 표시합니다.")]
        public Sprite volleySignal;
        [Min(.1f)] public float visualScale = 1f;
        [Tooltip("기본 발사구의 로컬 위치. Radius의 배수입니다.")]
        public Vector2 muzzleOffsetInRadii = new(-.8f, 0f);
        [Tooltip("이중 사격의 기본 발사구 기준 로컬 이동량. 위아래 발사구는 Y축 간격을 대칭으로 씁니다.")]
        public Vector2 splitMuzzleOffset = new(0f, .48f);
        [Tooltip("원본 스프라이트의 로컬 단위로 선체를 감싸는 캡슐입니다. 비우면 Radius를 사용합니다.")]
        public HullCapsule[] hull = System.Array.Empty<HullCapsule>();
        [Min(1)] public int health = 190;
        [Min(1)] public int score = 2500;
        [Min(0.1f)] public float radius = 1.15f;
        [Min(0.1f)] public float patternSpeed = 1f;
        [Min(0.1f)] public float bulletSpeed = 5.5f;
        [Min(0f)] public float verticalTravel = 2.1f;
    }
}
