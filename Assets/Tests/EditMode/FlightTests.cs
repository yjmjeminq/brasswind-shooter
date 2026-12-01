using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class FlightTests
    {
        [Test]
        public void HeldFireUsesCooldownAndMovementStaysInsideTheField()
        {
            var root = new GameObject("Flight test");
            try
            {
                var pilot = root.AddComponent<PlayerPilot>();
                var world = root.AddComponent<BattleWorld>();
                var template = new GameObject("Bullet template");
                template.transform.SetParent(root.transform);
                world.SetBulletPrefab(template.AddComponent<Bullet>());

                pilot.Advance(new FlightInput(new Vector2(1f, 1f), fire: true), 0.02f, world);
                Assert.That(pilot.Position.magnitude, Is.EqualTo(7.2f * 0.02f).Within(0.0001f));
                pilot.Advance(new FlightInput(Vector2.right, fire: true), 0.02f, world);
                Assert.That(world.BulletCount, Is.EqualTo(1));
                pilot.Advance(new FlightInput(Vector2.right, fire: true), 2f, world);
                Assert.That(pilot.Position.x, Is.LessThan(Playfield.HalfWidth));
                Assert.That(world.BulletCount, Is.EqualTo(2));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
