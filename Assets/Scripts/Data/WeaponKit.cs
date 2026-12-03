using System;
using UnityEngine;

namespace Brasswind
{
    [Serializable]
    public sealed class WeaponKit
    {
        public Vector2 muzzleOffset = new(0.84f, 0f);
        [Min(0f)] public float shotLaneSpacing = 0.48f;
        [Tooltip("위쪽 장갑과 아래쪽 장갑의 가로 위치 차이입니다.")]
        public float shotLaneStagger;
        [Min(0.1f)] public float moveSpeed = 7.2f;
        [Min(0.04f)] public float shotInterval = 0.14f;
        [Range(1, 3)] public int shotLanes = 1;
        [Min(1)] public int shotDamage = 3;
        [Min(1f)] public float shotSpeed = 18f;
        [Range(0, 3)] public int spreadPairs = 1;
        [Range(5f, 35f)] public float spreadAngle = 17f;
        [Min(0.3f)] public float chargeTime = 0.75f;
        [Range(0, 3)] public int chargeSpreadPairs;
        [Min(1)] public int chargeDamage = 34;
        public bool chargePierces = true;
        [Min(1)] public int bombDamage = 58;
        [Min(0.5f)] public float bombShield = 1.25f;
        [Min(0)] public int startingBombs = 3;
        public Color glow = new Color(0.37f, 0.96f, 0.87f);
        public Color bombTint = new Color(0.38f, 0.93f, 1f);
    }
}
