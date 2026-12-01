using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed class BattleWorld : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private EnemyUnit enemyPrefab;
        [SerializeField] private BossUnit bossPrefab;
        [SerializeField] private BurstEffect effectPrefab;
        [SerializeField] private AudioSource fxAudio;
        [SerializeField] private AudioClip enemyBurstSound;
        private readonly List<Bullet> bullets = new();
        private readonly List<EnemyUnit> enemies = new();
        private readonly List<BurstEffect> effects = new();
        private ComponentPool<Bullet> bulletPool;
        private ComponentPool<EnemyUnit> enemyPool;
        private ComponentPool<BossUnit> bossPool;
        private ComponentPool<BurstEffect> effectPool;
        private int nextTargetId;

        public float BombFlash { get; private set; }
        public Color BombTint { get; private set; }
        public int Score { get; private set; }
        public int BulletCount => bullets.Count;
        public int EnemyCount => enemies.Count;

        public void SetCombatPrefabs(Bullet projectile, EnemyUnit enemy, BossUnit boss = null)
        {
            SetBulletPrefab(projectile);
            enemyPrefab = enemy;
            bossPrefab = boss;
        }

        public void SetBulletPrefab(Bullet prefab)
        {
            bulletPrefab = prefab;
        }

        public EnemyUnit Spawn(EnemySpec spec, Vector2 position, float healthScale, float projectileScale)
        {
            enemyPool ??= new ComponentPool<EnemyUnit>(enemyPrefab, transform);
            var enemy = enemyPool.Take();
            enemy.Activate(spec, position, healthScale, projectileScale, ++nextTargetId);
            enemy.gameObject.SetActive(true);
            enemies.Add(enemy);
            return enemy;
        }

        public BossUnit SpawnBoss(BossSpec definition, float projectileScale)
        {
            bossPool ??= new ComponentPool<BossUnit>(bossPrefab, transform);
            var boss = bossPool.Take();
            boss.Activate(definition, projectileScale, ++nextTargetId);
            boss.gameObject.SetActive(true);
            enemies.Add(boss);
            return boss;
        }

        public Bullet Fire(Vector2 origin, Vector2 direction, float speed, bool friendly, int damage,
            bool pierces = false, Color? tint = null, float radius = 0.1f)
        {
            bulletPool ??= new ComponentPool<Bullet>(bulletPrefab, transform);
            var bullet = bulletPool.Take();
            bullet.Launch(origin, direction, speed, friendly, damage, pierces,
                tint ?? (friendly ? Color.cyan : new Color(1f, 0.41f, 0.32f)), radius);
            bullet.gameObject.SetActive(true);
            bullets.Add(bullet);
            return bullet;
        }

        public void PlayCue(AudioClip clip, float volume = 1f)
        {
            if (clip != null && fxAudio != null) fxAudio.PlayOneShot(clip, volume);
        }

        public void SetCuesPaused(bool paused)
        {
            if (fxAudio == null) return;
            if (paused) fxAudio.Pause();
            else fxAudio.UnPause();
        }

        public void Bomb(int damage, Color tint, Vector2? origin = null)
        {
            BombFlash = 0.75f;
            BombTint = tint;
            foreach (var enemy in enemies)
            {
                enemy.TakeDamage(damage);
                Burst(enemy.Position, tint, 0.18f);
            }

            for (var index = bullets.Count - 1; index >= 0; index--)
            {
                if (!bullets[index].Friendly) RecycleBullet(index);
            }

            Burst(origin ?? Vector2.zero, tint, 0.18f);
        }

        public void Burst(Vector2 position, Color tint, float size)
        {
            if (effectPrefab == null) return;

            effectPool ??= new ComponentPool<BurstEffect>(effectPrefab, transform);
            var effect = effectPool.Take();
            effect.Begin(position, tint, size);
            effects.Add(effect);
        }

        public void ResetScore() => Score = 0;

        public void ClearBullets()
        {
            for (var index = bullets.Count - 1; index >= 0; index--) RecycleBullet(index);
        }

        public void ClearBattle(bool letEffectsFinish = false)
        {
            BombFlash = 0f;
            ClearBullets();
            foreach (var enemy in enemies)
            {
                if (enemy is BossUnit boss) bossPool.Return(boss);
                else enemyPool.Return(enemy);
            }
            enemies.Clear();

            if (letEffectsFinish) return;
            if (fxAudio != null) fxAudio.Stop();
            foreach (var effect in effects) effectPool.Return(effect);
            effects.Clear();
        }

        public void Advance(float delta, PlayerPilot pilot)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.Defeated) continue;

                enemy.Advance(delta, this, pilot.Position);
                if (SweptHit.Circle(enemy.PreviousPosition, enemy.Position, pilot.PreviousPosition,
                    pilot.Position, enemy.Radius + PlayerPilot.HitRadius, out _)) pilot.TryHit(this);
            }

            for (var index = bullets.Count - 1; index >= 0; index--)
            {
                var bullet = bullets[index];
                bullet.Advance(delta);
                var hit = bullet.Friendly ? HitEnemy(bullet) : HitPilot(bullet, pilot);
                if (hit || Playfield.Outside(bullet.Position, 1.3f)) RecycleBullet(index);
            }

            var enemiesDestroyed = false;
            for (var index = enemies.Count - 1; index >= 0; index--)
            {
                var enemy = enemies[index];
                if (!enemy.Defeated && !enemy.Escaped) continue;

                if (enemy.Defeated)
                {
                    enemiesDestroyed = true;
                    Score += enemy.ScoreValue;
                    Burst(enemy.Position, new Color(1f, 0.72f, 0.42f), 0.22f);
                }
                enemies.RemoveAt(index);
                if (enemy is BossUnit boss) bossPool.Return(boss);
                else enemyPool.Return(enemy);
            }

            // 같은 순간의 처치는 폭발음을 한 번 재생하고, 점수와 불꽃은 각 적에 적용한다.
            if (enemiesDestroyed) PlayCue(enemyBurstSound, 0.55f);
            AdvanceCosmetics(delta);
        }

        public void AdvanceCosmetics(float delta)
        {
            BombFlash = Mathf.Max(BombFlash - delta * 2.8f, 0f);
            for (var index = effects.Count - 1; index >= 0; index--)
            {
                var effect = effects[index];
                if (!effect.Advance(delta)) continue;

                effects.RemoveAt(index);
                effectPool.Return(effect);
            }
        }

        private bool HitEnemy(Bullet bullet)
        {
            EnemyUnit first = null;
            var firstTime = float.PositiveInfinity;
            foreach (var enemy in enemies)
            {
                if (enemy.Defeated || enemy.Escaped || !SweptHit.Circle(bullet.PreviousPosition, bullet.Position,
                    enemy.PreviousPosition, enemy.Position, bullet.Radius + enemy.Radius, out var entry)) continue;

                if (bullet.Pierces)
                {
                    if (bullet.RegisterHit(enemy.TargetId)) enemy.TakeDamage(bullet.Damage);
                }
                else if (entry < firstTime)
                {
                    firstTime = entry;
                    first = enemy;
                }
            }

            if (first == null) return false;

            first.TakeDamage(bullet.Damage);
            return true;
        }

        private bool HitPilot(Bullet bullet, PlayerPilot pilot)
        {
            if (!pilot.Alive || !SweptHit.Circle(bullet.PreviousPosition, bullet.Position,
                pilot.PreviousPosition, pilot.Position, bullet.Radius + PlayerPilot.HitRadius, out _)) return false;

            pilot.TryHit(this);
            return true;
        }

        private void RecycleBullet(int index)
        {
            var bullet = bullets[index];
            bullets.RemoveAt(index);
            bulletPool.Return(bullet);
        }
    }
}
