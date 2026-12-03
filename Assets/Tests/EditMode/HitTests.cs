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
        public void CapsuleSweepUsesTheFirstSideOrEndContact()
        {
            var left = new Vector2(-2f, 0f);
            var right = new Vector2(2f, 0f);
            Assert.That(SweptHit.Capsule(Vector2.up * 2f, Vector2.down * 2f, left, right, .5f, out var side), Is.True);
            Assert.That(side, Is.EqualTo(.375f).Within(.0001f));
            Assert.That(SweptHit.Capsule(left * 2f, Vector2.zero, left, right, .5f, out var cap), Is.True);
            Assert.That(cap, Is.EqualTo(.375f).Within(.0001f));
            Assert.That(SweptHit.Capsule(Vector2.zero, Vector2.zero, left, right, .5f, out var inside), Is.True);
            Assert.That(inside, Is.Zero);
            Assert.That(SweptHit.Capsule(left + Vector2.up, right + Vector2.up, left, right, .5f, out _), Is.False);
            Assert.That(SweptHit.Capsule(Vector2.up, Vector2.down, left, left, .5f, out _), Is.False);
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
