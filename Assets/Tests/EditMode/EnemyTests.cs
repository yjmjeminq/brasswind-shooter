using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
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

        [Test]
        public void ClockworkButterflyShootsFromItsHubAcrossWingPoses()
        {
            var butterfly = AssetDatabase.LoadAssetAtPath<EnemySpec>("Assets/ScriptableObjects/Enemy_Sine.asset");
            var bulletPrefab = AssetDatabase.LoadAssetAtPath<Bullet>("Assets/Prefabs/Bullet.prefab");
            var enemyPrefab = AssetDatabase.LoadAssetAtPath<EnemyUnit>("Assets/Prefabs/Enemy.prefab");
            var battle = root.AddComponent<BattleWorld>();
            battle.SetCombatPrefabs(bulletPrefab, enemyPrefab);
            var enemy = battle.Spawn(butterfly, Vector2.right * 8f, 1f, 1f);
            var art = enemy.GetComponent<SpriteRenderer>();
            var target = new Vector2(-7f, 2f);
            var poses = new HashSet<Sprite>();
            const float step = 1f / 60f;
            for (var tick = 0; tick < 320; tick++)
            {
                enemy.Advance(step, battle, target);
                if (battle.BulletCount == 0) continue;
                var shot = battle.GetComponentInChildren<Bullet>();
                Assert.That(Vector2.Distance(shot.PreviousPosition, enemy.Position), Is.LessThan(.001f),
                    "The muzzle should stay on the butterfly's central hub");
                var aim = (target - shot.PreviousPosition).normalized;
                shot.Advance(step);
                Assert.That(Vector2.Dot((shot.Position - shot.PreviousPosition).normalized, aim), Is.GreaterThan(.9999f));
                poses.Add(art.sprite);
                battle.ClearBullets();
            }
            Assert.That(poses.Count, Is.GreaterThan(1));
        }
    }
}
