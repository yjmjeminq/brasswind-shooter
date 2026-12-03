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
        public void SplitVolleyAnnouncesBothLaunchPositionsAndClearsSignalsOnReuse()
        {
            var root = new GameObject("Signal test");
            var config = ScriptableObject.CreateInstance<BossSpec>();
            var texture = new Texture2D(8, 8);
            var signal = Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(.5f, .5f));
            try
            {
                config.health = 120;
                config.volleySignal = signal;
                var world = root.AddComponent<BattleWorld>();
                var template = new GameObject("Bullet template");
                template.transform.SetParent(root.transform);
                world.SetBulletPrefab(template.AddComponent<Bullet>());
                var boss = root.AddComponent<BossUnit>();
                boss.Activate(config, 1, 1);
                boss.TakeDamage(45);
                boss.Advance(2f, world, Vector2.left);
                boss.Advance(.60f, world, Vector2.left);
                var signals = root.GetComponentsInChildren<SpriteRenderer>();
                Assert.That(signals.Length, Is.EqualTo(2));
                foreach (var port in signals)
                {
                    Assert.That(port.enabled, Is.True);
                    Assert.That(port.sprite, Is.SameAs(signal));
                    Assert.That(port.transform.localPosition.x, Is.EqualTo(-.8f * config.radius).Within(.0001f));
                    Assert.That(Mathf.Abs(port.transform.localPosition.y), Is.EqualTo(.48f).Within(.0001f));
                }
                Assert.That(signals[0].transform.localPosition.y, Is.EqualTo(-signals[1].transform.localPosition.y));
                boss.Advance(.21f, world, Vector2.left);
                Assert.That(signals[0].enabled || signals[1].enabled, Is.False);
                boss.Advance(.60f, world, Vector2.left);
                Assert.That(signals[0].enabled, Is.True);
                boss.Activate(config, 1, 2);
                Assert.That(signals[0].enabled || signals[1].enabled, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(signal);
                Object.DestroyImmediate(texture);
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
