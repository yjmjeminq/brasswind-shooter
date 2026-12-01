using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class EnemyTests
    {
        private GameObject root;
        private EnemySpec data;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("Target practice");
            data = ScriptableObject.CreateInstance<EnemySpec>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(data);
        }

        [TestCase(EnemyMovement.Straight)]
        [TestCase(EnemyMovement.Sine)]
        [TestCase(EnemyMovement.Sentry)]
        public void EachMovementPatternMovesAsAuthoredAndFiresAtTheTarget(EnemyMovement movement)
        {
            data.movement = movement;
            var battle = root.AddComponent<BattleWorld>();
            var pilot = root.AddComponent<PlayerPilot>();
            var enemyTemplate = new GameObject("Enemy template");
            enemyTemplate.transform.SetParent(root.transform);
            var bulletTemplate = new GameObject("Bullet template");
            bulletTemplate.transform.SetParent(root.transform);
            battle.SetCombatPrefabs(bulletTemplate.AddComponent<Bullet>(), enemyTemplate.AddComponent<EnemyUnit>());

            var enemy = battle.Spawn(data, new Vector2(8f, 0f), 1.4f, 1f);
            battle.Advance(0.6f, pilot);
            Assert.That(enemy.Health, Is.EqualTo(16));
            Assert.That(enemy.Position.x, Is.LessThan(8f));
            if (movement == EnemyMovement.Sentry)
            {
                Assert.That(battle.BulletCount, Is.Zero, "Sentry fired before stopping");
                battle.Advance(1f, pilot);
                var stopped = enemy.Position;
                battle.Advance(0.6f, pilot);
                Assert.That(enemy.Position, Is.EqualTo(stopped));
            }
            Assert.That(battle.BulletCount, Is.EqualTo(1));
            Assert.That(enemy.Position.y, movement == EnemyMovement.Sine ? Is.Not.EqualTo(0f) : Is.EqualTo(0f));
            Assert.That(EnemyUnit.Aim(new Vector2(3f, 4f), Vector2.zero), Is.EqualTo(new Vector2(-0.6f, -0.8f)));
            battle.Bomb(3, Color.white);
            Assert.That(enemy.Health, Is.EqualTo(13));
            Assert.That(battle.BulletCount, Is.Zero);
        }
    }
}
