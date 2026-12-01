using UnityEngine;

namespace Brasswind
{
    [CreateAssetMenu(menuName = "Shooter/Boss")]
    public sealed class BossSpec : ScriptableObject
    {
        public string displayName = "Iron Sentinel";
        public Sprite sprite;
        public Sprite[] flightFrames = System.Array.Empty<Sprite>();
        [Min(1f)] public float framesPerSecond = 9f;
        public Color tint = Color.white;
        public bool emitsSteam;
        [Min(1)] public int health = 190;
        [Min(1)] public int score = 2500;
        [Min(0.1f)] public float radius = 1.15f;
        [Min(0.1f)] public float patternSpeed = 1f;
        [Min(0.1f)] public float bulletSpeed = 5.5f;
        [Min(0f)] public float verticalTravel = 2.1f;
    }
}
