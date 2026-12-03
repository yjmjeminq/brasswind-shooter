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
        private int volley;
        private SpriteRenderer upperSignal;
        private SpriteRenderer lowerSignal;

        public int Phase => Health * 3 > MaxHealth * 2 ? 1 : Health * 3 > MaxHealth ? 2 : 3;
        public string DisplayName => spec.displayName;
        public string NativeName => spec.nativeName;

        public void Activate(BossSpec config, float projectileScale, int id)
        {
            spec = config;
            if (steam != null) steam.Clear();
            fireIn = 0.65f;
            flightAngle = 0f;
            volley = 0;
            ShowSignal(upperSignal, false);
            ShowSignal(lowerSignal, false);
            Begin(new Vector2(Playfield.HalfWidth + 2.2f, 0f), spec.health, spec.score, spec.radius,
                projectileScale, id, spec.sprite, spec.tint, spec.flightFrames, spec.framesPerSecond);
        }

        protected override void MoveAndFire(float delta, BattleWorld world, Vector2 target)
        {
            const float anchor = 7.5f;
            var position = Position;
            position.x = Mathf.MoveTowards(position.x, anchor, 4f * delta);
            // 패턴이 바뀌어도 현재 비행 각도에서 이어서 움직인다.
            flightAngle = Mathf.Repeat(flightAngle + delta * (1.05f + Phase * 0.12f), 2f * Mathf.PI);
            position.y = Mathf.Sin(flightAngle) * spec.verticalTravel;
            transform.position = position;
            if (steam != null && spec.emitsSteam) steam.Advance(delta, .45f + Phase*.15f);
            if (position.x > anchor + 0.05f) return;

            fireIn -= delta * spec.patternSpeed;
            UpdateSignals(fireIn / Mathf.Max(.1f, spec.patternSpeed));
            if (fireIn > 0f) return;

            volley++;
            var muzzle = position + Vector2.left * (Radius * 0.8f);
            var aim = Aim(muzzle, target);
            var speed = spec.bulletSpeed * BulletSpeedScale;

            // 체력이 줄수록 조준탄, 교차 부채꼴, 회전 탄막 순으로 전환한다.
            switch (Phase)
            {
                case 1:
                    fireIn = 1.15f;
                    Fan(world, muzzle, aim, speed, 1, 13f, Amber);
                    break;
                case 2:
                    fireIn = 0.79f;
                    Fan(world, muzzle + Vector2.up * 0.48f, Playfield.Angled(aim, -6f), speed, 2, 12f, Vermilion);
                    Fan(world, muzzle - Vector2.up * 0.48f, Playfield.Angled(aim, 9f), speed * 0.75f, 1, 19f, Amber);
                    break;
                default:
                    fireIn = 0.42f;
                    var sweep = Mathf.Sin(volley * 0.74f) * 29f;
                    Fan(world, muzzle, Playfield.Angled(Vector2.left, sweep), speed, 3, 13f, Violet);
                    if (volley % 3 == 0) Fan(world, muzzle, aim, speed * 1.23f, 1, 8f, Vermilion);
                    break;
            }
        }

        private void UpdateSignals(float remaining)
        {
            const float warningTime = .30f;
            if (remaining <= 0 || remaining > warningTime || spec.volleySignal == null)
            {
                ShowSignal(upperSignal, false);
                ShowSignal(lowerSignal, false);
                return;
            }
            // 실제 발사구와 같은 로컬 좌표를 써서 이중 부채꼴의 발사 높이까지 예고한다.
            var split = Phase == 2;
            var x = -Radius * .8f;
            var progress = 1f - remaining / warningTime;
            PositionSignal(ref upperSignal, new Vector2(x, split ? .48f : 0f),
                Phase == 1 ? Amber : split ? Vermilion : Violet, progress);
            if (split) PositionSignal(ref lowerSignal, new Vector2(x, -.48f), Amber, progress);
            else ShowSignal(lowerSignal, false);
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
            signal.transform.localScale = Vector3.one * Mathf.Lerp(.81f, .35f, progress);
        }

        private static void Fan(BattleWorld world, Vector2 muzzle, Vector2 aim, float speed,
            int pairs, float spacing, Color tint)
        {
            for (var index = -pairs; index <= pairs; index++)
                world.Fire(muzzle, Playfield.Angled(aim, index * spacing), speed, false, 1, tint: tint, radius: 0.16f);
        }
    }
}
