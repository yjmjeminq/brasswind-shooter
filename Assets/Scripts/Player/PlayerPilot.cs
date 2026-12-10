using UnityEngine;

namespace Brasswind
{
    public sealed class PlayerPilot : MonoBehaviour
    {
        private const float Padding = 0.34f;
        public const float HitRadius = 0.21f;
        [SerializeField] private SpriteRenderer art;
        [SerializeField] private SpriteRenderer weaponField;
        [SerializeField] private SteamVent steam;
        private float invulnerableFor;

        private PilotData profile;
        private WeaponKit kit = new();
        private float nextShot;
        private float chargeTime;
        private bool charging;
        private float bombFieldTime;
        private float fieldAngle;
        private double flightSeconds;

        public int Lives { get; private set; } = 3;
        public int HitsTaken { get; private set; }
        public bool Alive => Lives > 0;
        public bool Invulnerable => invulnerableFor > 0f;
        public Vector2 PreviousPosition { get; private set; }
        public Vector2 Position => transform.position;
        public int Bombs { get; private set; } = 3;
        public int PowerLevel { get; private set; } = 1;
        public const int MaxPower = 3;
        public float ChargeFraction => Mathf.Clamp01(chargeTime / kit.chargeTime);

        public void Equip(PilotData data)
        {
            profile = data;
            Equip(data.weapons);
        }

        private void Equip(WeaponKit weapons)
        {
            kit = weapons;
            nextShot = 0f;
            chargeTime = 0f;
            charging = false;
            Bombs = kit.startingBombs;
            PowerLevel = 1;
            Lives = 3;
            HitsTaken = 0;
            invulnerableFor = 0f;
            bombFieldTime = 0f;
            fieldAngle = 0f;
            flightSeconds = 0d;
            if (steam != null) steam.Clear();
            RefreshWeaponField();
            RefreshArt();
        }

        public void ResetPosition(Vector2 position)
        {
            PreviousPosition = ClampPosition(position);
            transform.position = PreviousPosition;
            StopWeaponFields();
            nextShot = 0f;
        }

        public void StopWeaponFields()
        {
            charging = false;
            chargeTime = 0f;
            bombFieldTime = 0f;
            if (steam != null) steam.Clear();
            RefreshWeaponField();
        }

        public void CancelCharge()
        {
            charging = false;
            chargeTime = 0f;
            RefreshWeaponField();
        }

        public bool TryHit(BattleWorld world)
        {
            if (!Alive || Invulnerable) return false;

            var impact = Position;
            Lives--;
            HitsTaken++;
            PowerLevel = Mathf.Max(1, PowerLevel - 1);
            CancelCharge();
            // 피격 순간에는 새 손상 단계의 첫 자세를 보여 준 뒤 다시 옷자락을 움직인다.
            flightSeconds = 0d;
            invulnerableFor = 1.45f;
            RefreshArt();
            if (Alive)
            {
                var inside = ClampPosition(impact);
                if (inside != impact)
                {
                    // 교체 그림의 피벗이 달라진 경우 위치 보정을 실제 이동 경로에서 제외한다.
                    transform.position = inside;
                    PreviousPosition = inside;
                }
            }
            RefreshWeaponField();
            world.Burst(impact, Color.white, Alive ? 0.23f : 0.40f);
            world.PilotImpact(impact);
            world.PlayCue(profile != null ? profile.hitSound : null);
            return true;
        }

        public bool Collect(SupplyKind kind)
        {
            if (kind == SupplyKind.Power && PowerLevel < MaxPower) { PowerLevel++; return true; }
            if (kind == SupplyKind.Bomb && Bombs < kit.startingBombs) { Bombs++; return true; }
            return false;
        }

        private void RefreshArt()
        {
            if (art == null) return;

            if (profile != null) art.sprite = profile.AnimatedFlight(HitsTaken, flightSeconds);
            var tint = Color.white;
            if (Invulnerable && Mathf.FloorToInt(invulnerableFor * 16f) % 2 == 1) tint.a = 0.38f;
            art.color = tint;
            art.enabled = Alive;
        }

        public void AdvanceRecovery(float delta)
        {
            invulnerableFor = Mathf.Max(0f, invulnerableFor - delta);
            RefreshArt();
        }

        private void RefreshWeaponField()
        {
            if (weaponField == null) return;
            var bomb = bombFieldTime > 0f;
            var sprite = profile == null ? null : bomb ? profile.bombField : profile.chargeField;
            weaponField.enabled = Alive && sprite != null && (bomb || charging);
            if (!weaponField.enabled) return;

            var fraction = bomb ? Mathf.Clamp01(1f - bombFieldTime / kit.bombShield) : ChargeFraction;
            var scale = bomb ? Mathf.Lerp(0.8f, profile.bombFieldScale, Mathf.Sqrt(fraction))
                : Mathf.Lerp(.25f,.82f,fraction) * (fraction >= 1f ? 1f+.13f*Mathf.Sin(fieldAngle*.18f) : 1f);
            var tint = bomb ? kit.bombTint : kit.glow;
            tint.a = bomb ? 1f - fraction * fraction : Mathf.Lerp(.5f, 1f, fraction);
            weaponField.sprite = sprite;
            weaponField.color = tint;
            var pivot = weaponField.transform;
            pivot.localPosition = bomb ? Vector3.zero : (Vector3)kit.muzzleOffset;
            pivot.localRotation = Quaternion.Euler(0f, 0f, fieldAngle);
            pivot.localScale = Vector3.one * scale;
        }

        public Vector2 ClampPosition(Vector2 position)
        {
            // 상단 보스 HUD 85px, 하단 조작 안내 30px을 비행 영역에서 제외한다.
            const float unitsPerPixel = 2f * Playfield.HalfHeight / ScreenFrame.Height;
            var lower = new Vector2(-Playfield.HalfWidth, -Playfield.HalfHeight + 30f * unitsPerPixel);
            var upper = new Vector2(Playfield.HalfWidth, Playfield.HalfHeight - 85f * unitsPerPixel);
            var minimum = lower + Vector2.one * Padding;
            var maximum = upper - Vector2.one * Padding;
            if (art != null && art.sprite != null)
            {
                // 피벗 위치와 현재 손상 스프라이트의 실제 크기를 함께 반영한다.
                var bounds = art.bounds;
                minimum = Vector2.Max(minimum, lower + (Position - (Vector2)bounds.min));
                maximum = Vector2.Min(maximum, upper - ((Vector2)bounds.max - Position));
            }

            return new Vector2(ClampAxis(position.x, minimum.x, maximum.x),
                ClampAxis(position.y, minimum.y, maximum.y));
        }

        private static float ClampAxis(float value, float minimum, float maximum)
        {
            // 교체 이미지가 화면보다 크면 해당 축을 중앙에 고정한다.
            return minimum <= maximum ? Mathf.Clamp(value, minimum, maximum) : (minimum + maximum) * 0.5f;
        }

        public void Advance(FlightInput input, float delta, BattleWorld world)
        {
            if (!Alive) return;

            PreviousPosition = Position;
            flightSeconds += delta;
            AdvanceRecovery(delta);
            bombFieldTime = Mathf.Max(0f, bombFieldTime - delta);
            fieldAngle = Mathf.Repeat(fieldAngle + delta * 92f, 360f);
            transform.position = ClampPosition(Position + input.Move * (kit.moveSpeed * delta));
            if (steam != null) steam.Advance(delta, HitsTaken * .44f);
            nextShot -= delta;
            if (input.Bomb && Bombs > 0)
            {
                Bombs--;
                invulnerableFor = Mathf.Max(invulnerableFor, kit.bombShield);
                bombFieldTime = kit.bombShield;
                world.Bomb(kit.bombDamage, kit.bombTint, Position);
                world.PlayCue(profile != null ? profile.bombSound : null);
            }

            var muzzle = Position + kit.muzzleOffset;
            if (input.Charge)
            {
                var wasReady = ChargeFraction >= 1f;
                charging = true;
                chargeTime = Mathf.Min(chargeTime + delta, kit.chargeTime);
                if (!wasReady && ChargeFraction >= 1f)
                {
                    world.Stamp(muzzle,Mark.Ring,Color.white,.90f,.20f);
                    world.Sound(CombatCue.Ready,.46f);
                }
            }
            else if (charging)
            {
                ReleaseCharge(world,muzzle);
                CancelCharge();
                nextShot = kit.shotInterval;
                return;
            }

            RefreshWeaponField();
            if (!input.Fire || nextShot > 0f) return;

            nextShot = kit.shotInterval * (charging ? 1.65f : 1f);
            world.PlayCue(profile != null ? profile.shotSound : null, 0.38f);
            for (var lane = 0; lane < kit.shotLanes; lane++)
            {
                var laneIndex = lane - (kit.shotLanes - 1) * 0.5f;
                var offset = new Vector2(kit.shotLaneStagger, kit.shotLaneSpacing) * laneIndex;
                world.Fire(muzzle + offset, Vector2.right, kit.shotSpeed, true, kit.shotDamage+PowerLevel-1, tint: kit.glow);
            }

            // 기본 샷과 함께 바깥쪽으로 퍼지는 보조탄을 발사한다.
            if (charging) return;
            for (var pair = 1; pair <= kit.spreadPairs + (PowerLevel == MaxPower ? 1 : 0); pair++)
            {
                var angle = pair * kit.spreadAngle;
                world.Fire(muzzle, Playfield.Angled(Vector2.right, angle), kit.shotSpeed * 0.78f, true, 1, tint: kit.glow, radius: 0.07f);
                world.Fire(muzzle, Playfield.Angled(Vector2.right, -angle), kit.shotSpeed * 0.78f, true, 1, tint: kit.glow, radius: 0.07f);
            }
        }

        private void ReleaseCharge(BattleWorld world, Vector2 muzzle)
        {
            var fraction = ChargeFraction;
            if (fraction < .45f)
            {
                world.Fire(muzzle,Vector2.right,kit.shotSpeed,true,kit.shotDamage+PowerLevel-1,tint:kit.glow);
                world.PlayCue(profile != null ? profile.shotSound : null,.50f);
                return;
            }
            var full = fraction >= 1f;
            var pairs = full ? kit.chargeSpreadPairs : Mathf.Min(1,kit.chargeSpreadPairs);
            var damage = full ? kit.chargeDamage : Mathf.Max(kit.shotDamage+1,Mathf.RoundToInt(kit.chargeDamage*.46f));
            var strength = full ? 1f : .67f;
            for (var lane = -pairs; lane <= pairs; lane++)
            {
                var direction = Playfield.Angled(Vector2.right,lane*(full ? 9f : 7f));
                var bullet = world.Fire(muzzle,direction,kit.shotSpeed+(kit.chargePierces ? 7f : 2f),true,
                    damage,kit.chargePierces,kit.glow,(kit.chargePierces ? .32f : .20f)*strength);
                bullet.ShapeCharge(kit.chargePierces,strength);
            }
            world.Stamp(muzzle,Mark.Spark,Color.white,full ? 1.55f : .85f,.16f);
            world.PlayCue(profile != null ? profile.chargeSound : null,full ? .92f : .62f);
        }
    }
}
