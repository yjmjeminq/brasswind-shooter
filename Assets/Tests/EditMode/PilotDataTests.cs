using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class PilotDataTests
    {
        [Test]
        public void DamageIndexSaturatesAndEmptySlotsFallBack()
        {
            var data = ScriptableObject.CreateInstance<PilotData>();
            var texture = new Texture2D(8, 8);
            var intact = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), Vector2.one * 0.5f);
            var damaged = Sprite.Create(texture, new Rect(4f, 4f, 4f, 4f), Vector2.one * 0.5f);
            try
            {
                data.damageSprites[0].flight = intact;
                data.damageSprites[1].flight = damaged;
                Assert.That(data.DamageIndex(-2), Is.Zero);
                Assert.That(data.DamageIndex(8), Is.EqualTo(2));
                Assert.That(data.FlightSprite(0), Is.SameAs(intact));
                Assert.That(data.FlightSprite(2), Is.SameAs(damaged));
                Assert.That(data.Portrait(2), Is.Null);
            }
            finally
            {
                Object.DestroyImmediate(intact);
                Object.DestroyImmediate(damaged);
                Object.DestroyImmediate(texture);
                Object.DestroyImmediate(data);
            }
        }
    }
}
