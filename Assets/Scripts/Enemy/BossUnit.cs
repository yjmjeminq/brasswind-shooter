using UnityEngine;

namespace Brasswind
{
    public sealed class BossUnit : EnemyUnit
    {
        [SerializeField] private SteamVent steam;
        private static readonly Color Amber = new(1f, 0.68f, 0.28f);
        private static readonly Color Vermilion = new(1f, 0.36f, 0.40f);
        private static readonly Color Violet = new(0.84f, 0.50f, 1f);
        private BossSpec spec;
        private float fireIn;
        private float flightAngle;
        private float anchorX;
        private float visualScale;
        private int volley;
        private float tempo;
        private int activePhase;
        private float recovery;
        public bool Entering => Position.x > anchorX + .05f;
        public bool Regrouping => recovery > 0f;
        private SpriteRenderer upperSignal;
        private SpriteRenderer lowerSignal;

        public int Phase => Health * 3 > MaxHealth * 2 ? 1 : Health * 3 > MaxHealth ? 2 : 3;
        public string DisplayName => spec.displayName;
        public string NativeName => spec.nativeName;

        public void Activate(BossSpec config, float projectileScale, int id, float endurance = 1f, float pace = 1f)
        {
            spec = config;
            visualScale = Mathf.Max(.1f, spec.visualScale);
            transform.localScale = Vector3.one * visualScale;
            // 여섯 비행 자세 중 가장 긴 앞뒤 끝을 기준으로 진입점과 정박 위치를 정한다.
            var extent = new Bounds(Vector3.zero, Vector3.zero);
            if (spec.sprite != null) extent.Encapsulate(spec.sprite.bounds);
            if (spec.flightFrames != null)
                foreach (var frame in spec.flightFrames)
                    if (frame != null) extent.Encapsulate(frame.bounds);
            anchorX = Mathf.Min(7.5f, Playfield.HalfWidth - extent.max.x * visualScale - .40f);
            var startX = Playfield.HalfWidth + Mathf.Max(2.2f, -extent.min.x * visualScale + .10f);
            if (steam != null) steam.Clear();
            fireIn = 0.65f;
            flightAngle = 0f;
            volley = 0;
            tempo = Mathf.Max(.35f, pace);
            activePhase = 1;
            recovery = 0;
            ShowSignal(upperSignal, false);
            ShowSignal(lowerSignal, false);
            Begin(new Vector2(startX, 0f), Mathf.RoundToInt(spec.health * endurance), spec.score, spec.radius * visualScale,
                projectileScale, id, spec.sprite, spec.tint, spec.flightFrames, spec.framesPerSecond);
        }

        protected override void MoveAndFire(float delta, BattleWorld world, Vector2 target)
        {
            var position = Position;
            position.x = Mathf.MoveTowards(position.x, anchorX, 4f * delta);
            // 패턴이 바뀌어도 현재 비행 각도에서 이어서 움직인다.
            flightAngle = Mathf.Repeat(flightAngle + delta * tempo * (1.05f + Phase * 0.12f), 2f * Mathf.PI);
            position.y = Mathf.Sin(flightAngle) * spec.verticalTravel;
            transform.position = position;
            if (steam != null && spec.emitsSteam) steam.Advance(delta, .45f + Phase*.15f);
            if (position.x > anchorX + 0.05f) return;

            if (activePhase != Phase)
            {
                activePhase = Phase;
                volley = 0;
                recovery = .85f;
                fireIn = .58f;
                ShowSignal(upperSignal, false);
                ShowSignal(lowerSignal, false);
                world.Stamp(position, Mark.Ring, Amber, 1.7f, .36f);
            }
            if (recovery > 0f)
            {
                var held = Mathf.Min(delta, recovery);
                recovery -= held;
                delta -= held;
                if (delta <= 0f) return;
            }
            var cadence = spec.patternSpeed * tempo;
            fireIn -= delta * cadence;
            UpdateSignals(fireIn / Mathf.Max(.1f, cadence));
            if (fireIn > 0f) return;

            volley++;
            Vector2 muzzle = transform.TransformPoint(LocalMuzzle(0));
            var aim = Aim(muzzle, target);
            var speed = spec.bulletSpeed * BulletSpeedScale * Mathf.Sqrt(tempo);

            // 체력이 줄수록 조준탄, 교차 부채꼴, 회전 탄막 순으로 전환한다.
            switch (Phase)
            {
                case 1:
                    fireIn = 1.15f;
                    Fan(world, muzzle, aim, speed, 1, 13f, Amber);
                    break;
                case 2:
                    fireIn = 0.79f;
                    Fan(world, transform.TransformPoint(LocalMuzzle(1)), Playfield.Angled(aim, -6f), speed, 2, 12f, Vermilion);
                    Fan(world, transform.TransformPoint(LocalMuzzle(-1)), Playfield.Angled(aim, 9f), speed * 0.75f, 1, 19f, Amber);
                    break;
                default:
                    fireIn = 0.42f;
                    var sweep = Mathf.Sin(volley * 0.74f) * 29f;
                    Fan(world, muzzle, Playfield.Angled(Vector2.left, sweep), speed, 3, 13f, Violet);
                    if (volley % 3 == 0) Fan(world, muzzle, aim, speed * 1.23f, 1, 8f, Vermilion);
                    if (volley % 3 == 0) fireIn += .68f;
                    break;
            }
        }

        private void UpdateSignals(float remaining)
        {
            const float warningTime = .50f;
            if (remaining <= 0 || remaining > warningTime || spec.volleySignal == null)
            {
                ShowSignal(upperSignal, false);
                ShowSignal(lowerSignal, false);
                return;
            }
            // 실제 발사구와 같은 로컬 좌표를 써서 이중 부채꼴의 발사 높이까지 예고한다.
            var split = Phase == 2;
            var progress = 1f - remaining / warningTime;
            PositionSignal(ref upperSignal, LocalMuzzle(split ? 1 : 0),
                Phase == 1 ? Amber : split ? Vermilion : Violet, progress);
            if (split) PositionSignal(ref lowerSignal, LocalMuzzle(-1), Amber, progress);
            else ShowSignal(lowerSignal, false);
        }

        private Vector2 LocalMuzzle(int side)
        {
            var muzzle = spec.muzzleOffsetInRadii * spec.radius;
            if (side != 0) muzzle += new Vector2(spec.splitMuzzleOffset.x, side * spec.splitMuzzleOffset.y);
            return muzzle;
        }

        public override bool IntersectsSweep(Vector2 from, Vector2 to, float movingRadius, out float entry)
        {
            if (spec.hull == null || spec.hull.Length == 0)
                return base.IntersectsSweep(from, to, movingRadius, out entry);

            var relativeStart = from - PreviousPosition;
            var relativeEnd = to - Position;
            entry = float.PositiveInfinity;
            foreach (var part in spec.hull)
                if (SweptHit.Capsule(relativeStart, relativeEnd, part.start * visualScale, part.end * visualScale,
                    part.radius * visualScale + movingRadius, out var time))
                    entry = Mathf.Min(entry, time);
            return entry <= 1f;
        }

        private static void ShowSignal(SpriteRenderer signal, bool enabled)
        {
            if (signal != null) signal.enabled = enabled;
        }

        private void PositionSignal(ref SpriteRenderer signal, Vector2 offset, Color color, float progress)
        {
            if (signal == null)
            {
                var mount = new GameObject("Volley signal");
                mount.transform.SetParent(transform, false);
                signal = mount.AddComponent<SpriteRenderer>();
                var hull = GetComponent<SpriteRenderer>();
                if (hull != null)
                {
                    signal.sortingLayerID = hull.sortingLayerID;
                    signal.sortingOrder = hull.sortingOrder + 1;
                }
            }
            signal.sprite = spec.volleySignal;
            signal.enabled = true;
            color.a = Mathf.Lerp(.45f, 1f, progress);
            signal.color = color;
            signal.transform.localPosition = offset;
            signal.transform.localRotation = Quaternion.Euler(0f, 0f, 42f * progress);
            // 고리는 탄 크기에 맞춰 유지해 대형 기체에서도 발사구를 가리지 않는다.
            signal.transform.localScale = Vector3.one * (Mathf.Lerp(.81f, .35f, progress) / visualScale);
        }

        private static void Fan(BattleWorld world, Vector2 muzzle, Vector2 aim, float speed,
            int pairs, float spacing, Color tint)
        {
            for (var index = -pairs; index <= pairs; index++)
                world.Fire(muzzle, Playfield.Angled(aim, index * spacing), speed, false, 1, tint: tint, radius: 0.16f);
        }
    }
}
