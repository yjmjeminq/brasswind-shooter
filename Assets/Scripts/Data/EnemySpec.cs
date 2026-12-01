using UnityEngine;

namespace Brasswind
{
    public enum EnemyMovement { Straight, Sine, Sentry }

    [CreateAssetMenu(menuName = "Shooter/Enemy")]
    public sealed class EnemySpec : ScriptableObject
    {
        public EnemyMovement movement;
        public Sprite sprite;
        public Sprite[] flightFrames = System.Array.Empty<Sprite>();
        [Min(1f)] public float framesPerSecond = 12f;
        public Color tint = Color.white;
        [Min(1)] public int health = 11;
        [Min(0)] public int score = 120;
        [Min(0.1f)] public float speed = 3.3f;
        [Min(0.1f)] public float radius = 0.45f;
        [Tooltip("기체 중심에서 본 발사 위치. 충돌 반경 하나를 1로 사용합니다.")]
        public Vector2 muzzleOffsetInRadii = Vector2.left;
        [Min(0)] public float amplitude = 1.1f;
        [Min(0.2f)] public float frequency = 3.4f;
        [Range(-0.7f, 0.7f)] public float stopX = 0.5f;
        [Min(0.3f)] public float haltSeconds = 2.6f;
        [Min(0.1f)] public float fireInterval = 1.6f;
        [Min(0.1f)] public float bulletSpeed = 5f;
    }
}
