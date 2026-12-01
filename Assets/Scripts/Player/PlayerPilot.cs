using UnityEngine;

namespace Brasswind
{
    public sealed class PlayerPilot : MonoBehaviour
    {
        private const float Padding = 0.34f;
        private WeaponKit kit = new();
        private float nextShot;
        private float chargeTime;
        private bool charging;

        public Vector2 Position => transform.position;
        public int Bombs { get; private set; } = 3;
        public float ChargeFraction => Mathf.Clamp01(chargeTime / kit.chargeTime);

        public void Equip(WeaponKit weapons)
        {
            kit = weapons;
            nextShot = 0f;
            chargeTime = 0f;
            charging = false;
            Bombs = kit.startingBombs;
        }

        public void Advance(FlightInput input, float delta, BattleWorld world)
        {
            transform.position = Playfield.Clamp(Position + input.Move * (kit.moveSpeed * delta), Padding);
            nextShot -= delta;
            if (input.Bomb && Bombs > 0)
            {
                Bombs--;
                world.Bomb(kit.bombDamage, kit.bombTint);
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
                }
                charging = false;
                chargeTime = 0f;
            }

            if (!input.Fire || nextShot > 0f) return;

            nextShot = kit.shotInterval;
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
