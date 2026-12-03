using UnityEngine;

namespace Brasswind
{
    public class EnemyUnit : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer art;
        private EnemySpec spec;
        private float originY;
        private float fireIn;
        private float haltRemaining;
        private Sprite stillSprite;
        private Sprite[] flightFrames;
        private float frameRate;

        public Vector2 Position => transform.position;
        public Vector2 PreviousPosition { get; private set; }
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int ScoreValue { get; private set; }
        public int TargetId { get; private set; }
        public float Radius { get; private set; }
        public bool Defeated => Health <= 0;
        public bool Escaped => Position.x < -Playfield.HalfWidth - 1.6f;
        protected float Age { get; private set; }
        protected float BulletSpeedScale { get; private set; }

        public void Activate(EnemySpec enemy, Vector2 position, float healthScale, float projectileScale, int id)
        {
            spec = enemy;
            originY = position.y;
            fireIn = 0.55f;
            haltRemaining = spec.haltSeconds;
            Begin(position, Mathf.CeilToInt(spec.health * healthScale), spec.score, spec.radius,
                projectileScale, id, spec.sprite, spec.tint, spec.flightFrames, spec.framesPerSecond);
        }

        protected void Begin(Vector2 position, int health, int score, float radius, float projectileScale,
            int id, Sprite sprite, Color tint, Sprite[] frames, float framesPerSecond)
        {
            transform.position = position;
            PreviousPosition = position;
            Health = MaxHealth = Mathf.Max(1, health);
            ScoreValue = score;
            Radius = radius;
            BulletSpeedScale = projectileScale;
            TargetId = id;
            Age = 0f;
            stillSprite = sprite;
            flightFrames = frames;
            frameRate = Mathf.Max(1f, framesPerSecond);
            if (art != null)
            {
                art.sprite = frames != null && frames.Length > 0 && frames[0] != null ? frames[0] : sprite;
                art.color = tint;
            }
        }

        public void Advance(float delta, BattleWorld world, Vector2 target)
        {
            PreviousPosition = Position;
            Age += delta;
            if (art != null && flightFrames != null && flightFrames.Length > 0)
            {
                var frame = Mathf.FloorToInt(Age * frameRate) % flightFrames.Length;
                art.sprite = flightFrames[frame] != null ? flightFrames[frame] : stillSprite;
            }
            MoveAndFire(delta, world, target);
        }

        public void TakeDamage(int damage)
        {
            Health = Mathf.Max(0, Health - damage);
        }

        public virtual bool IntersectsSweep(Vector2 from, Vector2 to, float movingRadius, out float entry)
        {
            return SweptHit.Circle(from, to, PreviousPosition, Position, Radius + movingRadius, out entry);
        }

        public static Vector2 Aim(Vector2 muzzle, Vector2 target)
        {
            var offset = target - muzzle;
            return offset.sqrMagnitude > 0.0001f ? offset.normalized : Vector2.left;
        }

        protected virtual void MoveAndFire(float delta, BattleWorld world, Vector2 target)
        {
            var position = Position;
            var step = spec.speed * delta;
            var canFire = true;
            switch (spec.movement)
            {
                case EnemyMovement.Sine:
                    position.x -= step;
                    position.y = Mathf.Clamp(originY + spec.amplitude * Mathf.Sin(Age * spec.frequency),
                        -Playfield.HalfHeight + Radius, Playfield.HalfHeight - Radius);
                    break;
                case EnemyMovement.Sentry:
                    var stop = spec.stopX * Playfield.HalfWidth;
                    canFire = position.x <= stop && haltRemaining > 0f;
                    if (position.x > stop) position.x = Mathf.Max(stop, position.x - step);
                    else if (canFire) haltRemaining -= delta;
                    else position.x -= step * 1.25f;
                    break;
                default:
                    position.x -= step;
                    break;
            }

            transform.position = position;
            if (!canFire) return;

            fireIn -= delta;
            if (fireIn > 0f || position.x > Playfield.HalfWidth - 0.3f) return;

            fireIn = spec.fireInterval;
            var muzzle = position + spec.muzzleOffsetInRadii * Radius;
            world.Fire(muzzle, Aim(muzzle, target), spec.bulletSpeed * BulletSpeedScale, false, 1,
                radius: 0.15f);
        }
    }
}
