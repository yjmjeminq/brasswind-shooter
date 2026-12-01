using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed class BattleWorld : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        private readonly List<Bullet> bullets = new();

        public int BulletCount => bullets.Count;

        public void SetBulletPrefab(Bullet prefab)
        {
            bulletPrefab = prefab;
        }

        public void Fire(Vector2 origin, Vector2 direction, float speed, bool friendly, int damage)
        {
            var bullet = Instantiate(bulletPrefab, transform);
            bullet.Launch(origin, direction, speed, friendly, damage);
            bullets.Add(bullet);
        }

        public void Advance(float delta)
        {
            for (var index = bullets.Count - 1; index >= 0; index--)
            {
                var bullet = bullets[index];
                bullet.Advance(delta);
                if (!Playfield.Outside(bullet.Position, 1.3f)) continue;

                bullets.RemoveAt(index);
                Destroy(bullet.gameObject);
            }
        }
    }
}
