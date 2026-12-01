using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class BossTests
    {
        [Test]
        public void ConfiguredBossUsesThreeHealthPhasesAndFiresDifferentPatterns()
        {
            var root = new GameObject("Boss test");
            var config = ScriptableObject.CreateInstance<BossSpec>();
            try
            {
                config.health = 120;
                var world = root.AddComponent<BattleWorld>();
                var template = new GameObject("Bullet template");
                template.transform.SetParent(root.transform);
                world.SetBulletPrefab(template.AddComponent<Bullet>());
                var boss = root.AddComponent<BossUnit>();

                boss.Activate(config, 1f, 1);
                boss.Advance(2f, world, Vector2.left);
                Assert.That(boss.Phase, Is.EqualTo(1));
                Assert.That(world.BulletCount, Is.EqualTo(3));
                boss.TakeDamage(40);
                boss.Advance(2f, world, Vector2.left);
                Assert.That(boss.Phase, Is.EqualTo(2));
                Assert.That(world.BulletCount, Is.EqualTo(11));
                boss.TakeDamage(40);
                boss.Advance(2f, world, Vector2.left);
                Assert.That(boss.Phase, Is.EqualTo(3));
                Assert.That(world.BulletCount, Is.EqualTo(21));
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(config);
            }
        }
    }
}
