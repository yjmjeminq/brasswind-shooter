using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class PoolTests
    {
        [Test]
        public void RecycledBulletStartsWithFreshAllegianceAndPosition()
        {
            var root = new GameObject("Pool test");
            try
            {
                var battle = root.AddComponent<BattleWorld>();
                var template = new GameObject("Template");
                template.transform.SetParent(root.transform);
                battle.SetBulletPrefab(template.AddComponent<Bullet>());
                var first = battle.Fire(Vector2.left, Vector2.left, 3f, false, 1);
                battle.Bomb(5, Color.white);
                var second = battle.Fire(Vector2.up, Vector2.right, 6f, true, 3);

                Assert.That(second, Is.SameAs(first));
                Assert.That(second.gameObject.activeSelf, Is.True);
                Assert.That(second.Friendly, Is.True);
                Assert.That(second.Position, Is.EqualTo(Vector2.up));
                Assert.That(second.PreviousPosition, Is.EqualTo(Vector2.up));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
