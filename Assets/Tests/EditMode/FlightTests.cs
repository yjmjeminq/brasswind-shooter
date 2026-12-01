using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class FlightTests
    {
        private GameObject root;
        private PlayerPilot pilot;
        private BattleWorld world;

        [SetUp]
        public void CreateFlight()
        {
            root = new GameObject("Flight test");
            pilot = root.AddComponent<PlayerPilot>();
            world = root.AddComponent<BattleWorld>();
            var template = new GameObject("Bullet template");
            template.transform.SetParent(root.transform);
            world.SetBulletPrefab(template.AddComponent<Bullet>());
        }

        [TearDown]
        public void RemoveFlight()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void HeldFireUsesCooldownAndMovementStaysInsideTheField()
        {
            pilot.Advance(new FlightInput(new Vector2(1f, 1f), fire: true), 0.02f, world);
            Assert.That(pilot.Position.magnitude, Is.EqualTo(7.2f * 0.02f).Within(0.0001f));
            pilot.Advance(new FlightInput(Vector2.right, fire: true), 0.02f, world);
            Assert.That(world.BulletCount, Is.EqualTo(3));
            pilot.Advance(new FlightInput(Vector2.right, fire: true), 2f, world);
            Assert.That(pilot.Position.x, Is.LessThan(Playfield.HalfWidth));
            Assert.That(world.BulletCount, Is.EqualTo(6));
        }

        [Test]
        public void OnlyFullChargeFiresOnReleaseAndBombSweepsHostileProjectiles()
        {
            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.3f, world);
            pilot.Advance(default, 0.1f, world);
            Assert.That(world.BulletCount, Is.Zero);

            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.8f, world);
            pilot.Advance(default, 0.1f, world);
            world.Fire(Vector2.zero, Vector2.left, 1f, false, 1);
            pilot.Advance(new FlightInput(Vector2.zero, bomb: true), 0.02f, world);

            Assert.That(world.BulletCount, Is.EqualTo(1));
            Assert.That(pilot.Bombs, Is.EqualTo(2));
        }
    }
}
