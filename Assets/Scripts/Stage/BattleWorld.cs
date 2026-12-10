using System.Collections.Generic;
using UnityEngine;
#if BRASSWIND_PACKED_SCENE
// 이전 Windows 플레이어에 들어 있는 씬은 새 직렬화 슬롯을 포함하지 않는다.
using CombatAssetField = System.NonSerializedAttribute;
#else
using CombatAssetField = UnityEngine.SerializeField;
#endif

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
        [CombatAssetField] private AudioClip strikeSound;
        [CombatAssetField] private AudioClip heavyStrikeSound;
        [CombatAssetField] private AudioClip hurtSound;
        [CombatAssetField] private AudioClip chargeReadySound;
        [CombatAssetField] private AudioClip supplySound;
        private readonly List<Bullet> bullets = new();
        private readonly List<EnemyUnit> enemies = new();
        private readonly List<BurstEffect> effects = new();
        private ComponentPool<Bullet> bulletPool;
        private ComponentPool<EnemyUnit> enemyPool;
        private ComponentPool<BossUnit> bossPool;
        private ComponentPool<BurstEffect> effectPool;
        private int nextTargetId;
        private readonly List<SupplyDrop> supplies = new();
        private readonly Stack<SupplyDrop> reserve = new();
        private int formationSlot;
        private float strikeCooldown;
        private float shakeTime;
        private float shakeSize;
        private float shakeDuration;
        [CombatAssetField] private Sprite powerBadge;
        [CombatAssetField] private Sprite bombBadge;
        public int SupplyCount => supplies.Count;
        public float DamageCue { get; private set; }
        public float SupplyCue { get; private set; }
        public SupplyKind LastSupply { get; private set; }
        public bool StockWasFull { get; private set; }
        public Vector2 CameraOffset { get; private set; }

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
            var slot = formationSlot++ % 8;
            var cargo = slot == 4 ? SupplyKind.Bomb : slot == 1 || slot == 6 ? SupplyKind.Power : SupplyKind.None;
            if (cargo != SupplyKind.None) enemy.SetCargo(cargo, Badge(cargo));
            enemy.gameObject.SetActive(true);
            enemies.Add(enemy);
            return enemy;
        }

        public BossUnit SpawnBoss(BossSpec definition, float projectileScale, float endurance = 1f, float pace = 1f)
        {
            bossPool ??= new ComponentPool<BossUnit>(bossPrefab, transform);
            var boss = bossPool.Take();
            boss.Activate(definition, projectileScale, ++nextTargetId, endurance, pace);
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

        internal void Sound(CombatCue cue, float volume)
        {
            if (fxAudio == null) return;
            var clip = cue switch
            {
                CombatCue.Strike => strikeSound,
                CombatCue.Heavy => heavyStrikeSound,
                CombatCue.Hurt => hurtSound,
                CombatCue.Ready => chargeReadySound,
                _ => supplySound
            };
            PlayCue(clip != null ? clip : CombatSounds.Get(cue), volume);
        }

        private Sprite Badge(SupplyKind kind) => kind == SupplyKind.Bomb
            ? (bombBadge != null ? bombBadge : ArcadeArt.Get(Mark.Bomb))
            : (powerBadge != null ? powerBadge : ArcadeArt.Get(Mark.Power));

        private void DropSupply(EnemyUnit carrier)
        {
            SupplyDrop drop;
            if (reserve.Count > 0) drop = reserve.Pop();
            else
            {
                var token = new GameObject("Supply medal", typeof(SpriteRenderer), typeof(SupplyDrop));
                token.transform.SetParent(transform, false);
                drop = token.GetComponent<SupplyDrop>();
            }
            drop.Open(carrier.Cargo, Badge(carrier.Cargo), carrier.Position);
            supplies.Add(drop);
        }

        private void ReturnSupply(int index)
        {
            var drop = supplies[index];
            supplies.RemoveAt(index);
            drop.gameObject.SetActive(false);
            reserve.Push(drop);
        }

        private void AdvanceSupplies(float delta, PlayerPilot pilot)
        {
            for (int i = supplies.Count-1; i >= 0; i--)
            {
                var supply = supplies[i];
                if (!supply.Advance(delta, pilot, out var collected)) continue;
                if (collected)
                {
                    LastSupply = supply.Kind;
                    StockWasFull = !pilot.Collect(LastSupply);
                    Score += StockWasFull ? 750 : 250;
                    SupplyCue = 1.15f;
                    Stamp(pilot.Position, Mark.Ring, new Color(.6f,1f,.75f), .85f,.25f);
                    Sound(CombatCue.Supply,.65f);
                }
                ReturnSupply(i);
            }
        }

        internal void Stamp(Vector2 point, Mark mark, Color color, float size, float duration)
        {
            if (effectPrefab == null) return;
            effectPool ??= new ComponentPool<BurstEffect>(effectPrefab, transform);
            var effect = effectPool.Take();
            effect.Stamp(point,mark,color,size,duration);
            effects.Add(effect);
        }

        private void Kick(float size, float duration)
        {
            if (shakeTime > 0 && shakeSize * shakeTime/shakeDuration > size) return;
            shakeSize = size;
            shakeTime = shakeDuration = duration;
        }

        public void PilotImpact(Vector2 position)
        {
            DamageCue = .38f;
            Kick(.19f,.27f);
            Stamp(position, Mark.Ring, new Color(1f,.22f,.09f),1.65f,.28f);
            Sound(CombatCue.Hurt,.9f);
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
            formationSlot = 0;
            SupplyCue = strikeCooldown = 0f;
            for (var i = supplies.Count-1; i >= 0; i--) ReturnSupply(i);
            if (!letEffectsFinish)
            {
                DamageCue = shakeTime = 0f;
                CameraOffset = Vector2.zero;
            }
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
                if (enemy.IntersectsSweep(pilot.PreviousPosition, pilot.Position, PlayerPilot.HitRadius, out _))
                    pilot.TryHit(this);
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
                    var isBoss = enemy is BossUnit;
                    Burst(enemy.Position, new Color(1f,.72f,.42f), isBoss ? .74f : .31f);
                    if (isBoss)
                    {
                        Kick(.14f,.34f);
                        Stamp(enemy.Position, Mark.Ring, new Color(1f,.70f,.32f),3.2f,.46f);
                        Sound(CombatCue.Heavy,.85f);
                    }
                    if (enemy.Cargo != SupplyKind.None) DropSupply(enemy);
                }
                enemies.RemoveAt(index);
                if (enemy is BossUnit boss) bossPool.Return(boss);
                else enemyPool.Return(enemy);
            }

            // 같은 순간의 처치는 폭발음을 한 번 재생하고, 점수와 불꽃은 각 적에 적용한다.
            if (enemiesDestroyed) PlayCue(enemyBurstSound, 0.55f);
            AdvanceSupplies(delta,pilot);
            AdvanceCosmetics(delta);
        }

        public void AdvanceCosmetics(float delta)
        {
            DamageCue = Mathf.Max(0,DamageCue-delta);
            SupplyCue = Mathf.Max(0,SupplyCue-delta);
            strikeCooldown = Mathf.Max(0,strikeCooldown-delta);
            shakeTime = Mathf.Max(0,shakeTime-delta);
            if (shakeTime > 0)
            {
                var age = shakeDuration-shakeTime;
                CameraOffset = new Vector2(Mathf.Cos(78f*age),Mathf.Sin(59f*age)) * (shakeSize*shakeTime/shakeDuration);
            }
            else CameraOffset = Vector2.zero;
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
                if (enemy.Defeated || enemy.Escaped ||
                    !enemy.IntersectsSweep(bullet.PreviousPosition, bullet.Position, bullet.Radius, out var entry)) continue;

                if (bullet.Pierces)
                {
                    if (bullet.RegisterHit(enemy.TargetId)) Strike(enemy,bullet,entry);
                }
                else if (entry < firstTime)
                {
                    firstTime = entry;
                    first = enemy;
                }
            }

            if (first == null) return false;

            Strike(first,bullet,firstTime);
            return true;
        }

        private void Strike(EnemyUnit enemy, Bullet bullet, float entry)
        {
            enemy.TakeDamage(bullet.Damage);
            var contact = Vector2.Lerp(bullet.PreviousPosition,bullet.Position,entry);
            var heavy = bullet.Charged;
            Stamp(contact,Mark.Spark,Color.Lerp(bullet.Tint,Color.white,.65f),heavy ? 1.55f : .65f,heavy ? .18f : .105f);
            if (heavy) Kick(.068f,.13f);
            if (strikeCooldown > 0f && !heavy) return;
            // 같은 산탄 묶음이 한 프레임에 다 맞아도 금속 충격음이 겹쳐 깨지지 않는다.
            if (!heavy || strikeCooldown < .075f)
                Sound(heavy ? CombatCue.Heavy : CombatCue.Strike,heavy ? .61f : .28f);
            strikeCooldown = heavy ? .095f : .055f;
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
