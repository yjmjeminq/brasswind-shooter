using System;
using System.Linq;
using UnityEngine;

namespace Brasswind
{
    public sealed class WavePlayer
    {
        private readonly WaveSpawn[] schedule;
        private int cursor;

        public WavePlayer(WaveSpec wave)
        {
            // 에셋에 적힌 순서를 보존하며 같은 시각의 편대를 함께 처리한다.
            schedule = wave == null || wave.spawns == null
                ? Array.Empty<WaveSpawn>()
                : wave.spawns.Where(spawn => spawn.enemy != null).OrderBy(spawn => spawn.seconds).ToArray();
        }

        public float Elapsed { get; private set; }
        public bool Complete => cursor >= schedule.Length;

        public void Advance(float delta, BattleWorld world, float healthScale, float projectileScale)
        {
            Elapsed += delta;
            while (!Complete && schedule[cursor].seconds <= Elapsed)
            {
                var entry = schedule[cursor++];
                world.Spawn(entry.enemy,
                    new Vector2(Playfield.HalfWidth + 0.65f + entry.entryOffset, entry.height * Playfield.HalfHeight),
                    healthScale, projectileScale);
            }
        }
    }
}
