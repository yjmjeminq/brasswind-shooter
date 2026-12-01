using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class HitTests
    {
        [Test]
        public void SweptHitDetectsCrossingEvenWhenNeitherEndpointOverlaps()
        {
            Assert.That(SweptHit.Circle(new Vector2(-3f, 0f), new Vector2(3f, 0f),
                new Vector2(0f, 1f), new Vector2(0f, -1f), 0.4f, out var impact), Is.True);
            Assert.That(impact, Is.InRange(0.4f, 0.5f));
            Assert.That(SweptHit.Circle(Vector2.left, Vector2.right, Vector2.up, Vector2.up,
                0.2f, out _), Is.False);
        }

        [Test]
        public void AHitConsumesOneLifeThenGrantsBriefInvulnerability()
        {
            var root = new GameObject("Damage test");
            try
            {
                var pilot = root.AddComponent<PlayerPilot>();
                var world = root.AddComponent<BattleWorld>();
                Assert.That(pilot.TryHit(world), Is.True);
                Assert.That(pilot.TryHit(world), Is.False);
                Assert.That(pilot.Lives, Is.EqualTo(2));
                pilot.Advance(default, 2f, world);
                Assert.That(pilot.TryHit(world), Is.True);
                Assert.That(pilot.HitsTaken, Is.EqualTo(2));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
