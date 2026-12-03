using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class BackdropTests
    {
        [TestCase(32, 9, 2f)]
        [TestCase(16, 9, 1f)]
        [TestCase(12, 9, 1f)]
        public void TilesCoverTheViewportAtEveryOffsetWithAnOffCenterPivot(int width, int height, float screens)
        {
            var root = new GameObject("Parallax");
            var texture = new Texture2D(width, height);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(.25f, .75f),
                10f, 0, SpriteMeshType.FullRect);
            try
            {
                var band = root.AddComponent<ParallaxBand>();
                var left = new GameObject("Left").AddComponent<SpriteRenderer>();
                var right = new GameObject("Right").AddComponent<SpriteRenderer>();
                left.transform.SetParent(root.transform);
                right.transform.SetParent(root.transform);
                var fields = new SerializedObject(band);
                fields.FindProperty("leftTile").objectReferenceValue = left;
                fields.FindProperty("rightTile").objectReferenceValue = right;
                fields.ApplyModifiedPropertiesWithoutUndo();
                band.Apply(sprite, Color.white);
                var span = ParallaxBand.TileWidth * screens;
                Assert.That(left.bounds.size.x, Is.EqualTo(span).Within(.001f));
                for (var frame = 0; frame < 100; frame++)
                {
                    Assert.That(left.bounds.min.x, Is.LessThanOrEqualTo(-Playfield.HalfWidth + .001f));
                    Assert.That(right.bounds.max.x, Is.GreaterThanOrEqualTo(Playfield.HalfWidth - .001f));
                    Assert.That(left.bounds.max.x, Is.EqualTo(right.bounds.min.x).Within(.001f));
                    Assert.That(left.bounds.center.y, Is.EqualTo(0f).Within(.001f));
                    band.Advance(span / 37f);
                }
                band.Apply(sprite, Color.white, .82f);
                Assert.That(band.Offset, Is.EqualTo(.82f * span).Within(.001f));
                band.Advance(.22f * span);
                Assert.That(band.Offset, Is.EqualTo(.04f * span).Within(.001f));
                Assert.That(left.bounds.max.x, Is.EqualTo(right.bounds.min.x).Within(.001f));
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(sprite);
                Object.DestroyImmediate(texture);
            }
        }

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
