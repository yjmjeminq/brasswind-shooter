using UnityEngine;

namespace Brasswind
{
    public sealed class PlayerPilot : MonoBehaviour
    {
        private const float Padding = 0.34f;
        public const float HitRadius = 0.21f;
        [SerializeField] private SpriteRenderer art;
        private float invulnerableFor;

        private PilotData profile;
        private WeaponKit kit = new();
        private float nextShot;
        private float chargeTime;
        private bool charging;

        public int Lives { get; private set; } = 3;
        public int HitsTaken { get; private set; }
        public bool Alive => Lives > 0;
        public bool Invulnerable => invulnerableFor > 0f;
        public Vector2 PreviousPosition { get; private set; }
        public Vector2 Position => transform.position;
        public int Bombs { get; private set; } = 3;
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
            Lives = 3;
            HitsTaken = 0;
            invulnerableFor = 0f;
            RefreshArt();
        }

        public void ResetPosition(Vector2 position)
        {
            transform.position = position;
            PreviousPosition = position;
            charging = false;
            chargeTime = 0f;
            nextShot = 0f;
        }

        public bool TryHit(BattleWorld world)
        {
            if (!Alive || Invulnerable) return false;

            Lives--;
            HitsTaken++;
            invulnerableFor = 1.45f;
            RefreshArt();
            world.Burst(Position, Color.white, 0.23f);
            world.PlayCue(profile != null ? profile.hitSound : null);
            return true;
        }

        private void RefreshArt()
        {
            if (art == null) return;

            if (profile != null) art.sprite = profile.FlightSprite(HitsTaken);
            var tint = Color.white;
            if (Invulnerable && Mathf.FloorToInt(invulnerableFor * 16f) % 2 == 1) tint.a = 0.38f;
            art.color = tint;
            art.enabled = Alive;
        }

        public void Advance(FlightInput input, float delta, BattleWorld world)
        {
            if (!Alive) return;

            PreviousPosition = Position;
            invulnerableFor = Mathf.Max(0f, invulnerableFor - delta);
            RefreshArt();
            var position = Playfield.Clamp(Position + input.Move * (kit.moveSpeed * delta), Padding);
            position.y = Mathf.Clamp(position.y, -5.14f, 4.23f);
            transform.position = position;
            nextShot -= delta;
            if (input.Bomb && Bombs > 0)
            {
                Bombs--;
                invulnerableFor = Mathf.Max(invulnerableFor, kit.bombShield);
                world.Bomb(kit.bombDamage, kit.bombTint);
                world.PlayCue(profile != null ? profile.bombSound : null);
            }

            if (input.Charge)
            {
                charging = true;
                chargeTime = Mathf.Min(chargeTime + delta, kit.chargeTime);
                return;
            }

            var muzzle = Position + Vector2.right * 0.45f;
            if (charging)
            {
                if (chargeTime >= kit.chargeTime)
                {
                    for (var lane = -kit.chargeSpreadPairs; lane <= kit.chargeSpreadPairs; lane++)
                        world.Fire(muzzle, Playfield.Angled(Vector2.right, lane * 11f), kit.shotSpeed + 4f, true,
                            kit.chargeDamage, kit.chargePierces, kit.bombTint, kit.chargePierces ? 0.29f : 0.17f);
                    nextShot = kit.shotInterval;
                    world.PlayCue(profile != null ? profile.chargeSound : null);
                }
                charging = false;
                chargeTime = 0f;
            }

            if (!input.Fire || nextShot > 0f) return;

            nextShot = kit.shotInterval;
            world.PlayCue(profile != null ? profile.shotSound : null, 0.38f);
            for (var lane = 0; lane < kit.shotLanes; lane++)
            {
                var offset = (lane - (kit.shotLanes - 1) * 0.5f) * 0.29f;
                world.Fire(muzzle + Vector2.up * offset, Vector2.right, kit.shotSpeed, true, kit.shotDamage, tint: kit.glow);
            }

            // 기본 샷과 함께 바깥쪽으로 퍼지는 보조탄을 발사한다.
            for (var pair = 1; pair <= kit.spreadPairs; pair++)
            {
                var angle = pair * kit.spreadAngle;
                world.Fire(muzzle, Playfield.Angled(Vector2.right, angle), kit.shotSpeed * 0.78f, true, 1, tint: kit.glow, radius: 0.07f);
                world.Fire(muzzle, Playfield.Angled(Vector2.right, -angle), kit.shotSpeed * 0.78f, true, 1, tint: kit.glow, radius: 0.07f);
            }
        }
    }
}
