using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class BossTests
    {
        [Test]
        public void ChangingPatternsPreservesTheFlightArcAndReuseRestartsIt()
        {
            const float step = 1f / 60f;
            var root = new GameObject("Flight arc test");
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
                boss.Advance(step, world, Vector2.left);
                var first = boss.Position;
                for (var i = 1; i < 600; i++) boss.Advance(step, world, Vector2.left);

                for (var phase = 2; phase <= 3; phase++)
                {
                    var before = boss.Position.y;
                    boss.TakeDamage(40);
                    boss.Advance(step, world, Vector2.left);
                    var travel = Mathf.Abs(boss.Position.y - before);
                    Debug.Log($"Boss phase {phase}: vertical step {travel:F4}");
                    Assert.That(boss.Phase, Is.EqualTo(phase));
                    Assert.That(travel, Is.LessThanOrEqualTo(config.verticalTravel * 1.42f * step));
                    for (var i = 0; i < 120; i++) boss.Advance(step, world, Vector2.left);
                }

                boss.Activate(config, 1f, 2);
                boss.Advance(step, world, Vector2.left);
                Assert.That(boss.Position, Is.EqualTo(first));
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(config);
            }
        }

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
