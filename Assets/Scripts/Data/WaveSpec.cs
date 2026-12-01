using System;
using UnityEngine;

namespace Brasswind
{
    [Serializable]
    public struct WaveSpawn
    {
        [Min(0f)] public float seconds;
        public EnemySpec enemy;
        [Range(-0.9f, 0.9f)] public float height;
        [Range(0f, 3f)] public float entryOffset;
    }

    [CreateAssetMenu(menuName = "Shooter/Wave")]
    public sealed class WaveSpec : ScriptableObject
    {
        public WaveSpawn[] spawns = Array.Empty<WaveSpawn>();
    }
}
