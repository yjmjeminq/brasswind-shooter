using System;
using UnityEngine;

namespace Brasswind
{
    [Serializable]
    public struct DamageSpriteSet
    {
        public Sprite flight;
        public Sprite portrait;
    }

    [CreateAssetMenu(menuName = "Shooter/Pilot")]
    public sealed class PilotData : ScriptableObject
    {
        public string displayName;
        [Min(18)] public int age = 26;
        public string craftName;
        [TextArea] public string description;
        public Color accent = Color.white;
        public WeaponKit weapons = new();
        // 순서: 정상, 손상 1단계, 손상 2단계.
        public DamageSpriteSet[] damageSprites = new DamageSpriteSet[3];
        public Sprite chargeField;
        public Sprite bombField;
        [Min(1f)] public float bombFieldScale = 1.25f;
        public AudioClip shotSound;
        public AudioClip chargeSound;
        public AudioClip bombSound;
        public AudioClip hitSound;

        public int DamageIndex(int hits) => Mathf.Clamp(hits, 0, 2);

        public Sprite FlightSprite(int hits) => ResolveSprite(hits, portrait: false);
        public Sprite Portrait(int hits) => ResolveSprite(hits, portrait: true);

        private Sprite ResolveSprite(int hits, bool portrait)
        {
            if (damageSprites == null) return null;

            // 아직 교체하지 않은 손상 슬롯은 직전의 유효한 이미지를 사용한다.
            for (var index = Mathf.Min(DamageIndex(hits), damageSprites.Length - 1); index >= 0; index--)
            {
                var sprite = portrait ? damageSprites[index].portrait : damageSprites[index].flight;
                if (sprite != null) return sprite;
            }

            return null;
        }
    }
}
