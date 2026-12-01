using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed class BattleWorld : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private EnemyUnit enemyPrefab;
        private readonly List<Bullet> bullets = new();
        private readonly List<EnemyUnit> enemies = new();
        private int nextTargetId;

        public int BulletCount => bullets.Count;
        public int EnemyCount => enemies.Count;

        public void SetCombatPrefabs(Bullet projectile, EnemyUnit enemy)
        {
            bulletPrefab = projectile;
            enemyPrefab = enemy;
        }

        public EnemyUnit Spawn(EnemySpec spec, Vector2 position, float healthScale, float projectileScale)
        {
            var enemy = Instantiate(enemyPrefab, transform);
            enemy.Activate(spec, position, healthScale, projectileScale, ++nextTargetId);
            enemies.Add(enemy);
            return enemy;
        }

        public void SetBulletPrefab(Bullet prefab)
        {
            bulletPrefab = prefab;
        }

        public void Fire(Vector2 origin, Vector2 direction, float speed, bool friendly, int damage,
            bool pierces = false, Color? tint = null, float radius = 0.1f)
        {
            var bullet = Instantiate(bulletPrefab, transform);
            bullet.Launch(origin, direction, speed, friendly, damage, pierces, tint ?? (friendly ? Color.cyan : new Color(1f, 0.41f, 0.32f)), radius);
            bullets.Add(bullet);
        }

        public void Bomb(int damage, Color tint)
        {
            foreach (var enemy in enemies) enemy.TakeDamage(damage);
            for (var index = bullets.Count - 1; index >= 0; index--)
            {
                if (bullets[index].Friendly) continue;

                var bullet = bullets[index];
                bullets.RemoveAt(index);
                Remove(bullet.gameObject);
            }
        }

        public void Advance(float delta, PlayerPilot pilot)
        {
            for (var index = enemies.Count - 1; index >= 0; index--)
            {
                var enemy = enemies[index];
                if (!enemy.Defeated) enemy.Advance(delta, this, pilot.Position);
                if (!enemy.Defeated && !enemy.Escaped) continue;

                enemies.RemoveAt(index);
                Remove(enemy.gameObject);
            }
            for (var index = bullets.Count - 1; index >= 0; index--)
            {
                var bullet = bullets[index];
                bullet.Advance(delta);
                if (!Playfield.Outside(bullet.Position, 1.3f)) continue;

                bullets.RemoveAt(index);
                Remove(bullet.gameObject);
            }
        }

        private static void Remove(GameObject instance)
        {
            if (Application.isPlaying) Destroy(instance);
            else DestroyImmediate(instance);
        }
    }
}
