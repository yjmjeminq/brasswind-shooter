using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class WaveTests
    {
        [Test]
        public void TimetableHandlesUnsortedEntriesAndSpawnsAllCrossedTimestamps()
        {
            var root = new GameObject("Wave test");
            var data = ScriptableObject.CreateInstance<WaveSpec>();
            var enemy = ScriptableObject.CreateInstance<EnemySpec>();
            try
            {
                var world = root.AddComponent<BattleWorld>();
                var source = new GameObject("Enemy template");
                source.transform.SetParent(root.transform);
                world.SetCombatPrefabs(null, source.AddComponent<EnemyUnit>());
                data.spawns = new[]
                {
                    new WaveSpawn { seconds = 2f, enemy = enemy },
                    new WaveSpawn { seconds = 0.5f, enemy = enemy },
                    new WaveSpawn { seconds = 1.25f, enemy = enemy, height = 0.4f }
                };
                var player = new WavePlayer(data);
                player.Advance(0.4f, world, 1f, 1f);
                Assert.That(world.EnemyCount, Is.Zero);
                player.Advance(1f, world, 1f, 1f);
                Assert.That(world.EnemyCount, Is.EqualTo(2));
                Assert.That(player.Complete, Is.False);
                player.Advance(0.64f, world, 1f, 1f);
                Assert.That(world.EnemyCount, Is.EqualTo(3));
                Assert.That(player.Complete, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(data);
                Object.DestroyImmediate(enemy);
            }
        }
    }
}
