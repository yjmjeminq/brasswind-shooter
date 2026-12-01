using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class BackdropTests
    {
        [Test]
        public void LongFrameWrapsTheScrollOffset()
        {
            var root = new GameObject("Band");
            try
            {
                var band = root.AddComponent<ParallaxBand>();
                band.Advance(ParallaxBand.TileWidth * 2f + 3f);
                Assert.That(band.Offset, Is.EqualTo(3f).Within(0.0001f));
                band.Advance(2f);
                Assert.That(band.Offset, Is.EqualTo(5f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
