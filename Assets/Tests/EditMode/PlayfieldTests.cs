using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class PlayfieldTests
    {
        [Test]
        public void ClampingKeepsTheHitboxWithinTheField()
        {
            var point = Playfield.Clamp(new Vector2(50f, -50f), 0.4f);

            Assert.That(point.x, Is.EqualTo(Playfield.HalfWidth - 0.4f).Within(0.0001f));
            Assert.That(point.y, Is.EqualTo(-Playfield.HalfHeight + 0.4f).Within(0.0001f));
        }
    }
}
