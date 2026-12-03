using System;
using UnityEngine;

namespace Brasswind
{
    [Serializable]
    public struct DamageSpriteSet
    {
        public Sprite flight;
        public Sprite portrait;
        [Tooltip("첫 칸은 기본 비행 그림이며 나머지 칸이 순서대로 재생됩니다.")]
        public Sprite[] flightFrames;
    }

    [CreateAssetMenu(menuName = "Shooter/Pilot")]
    public sealed class PilotData : ScriptableObject
    {
        public string displayName;
        public string nativeName;
        [Min(18)] public int age = 26;
        public string craftName;
        [Tooltip("선택 화면 전체에 표시할 출격 장면입니다. 빈 슬롯은 파일럿의 초상과 편대 비행 그림을 사용합니다.")]
        public Texture2D departureArt;
        [Tooltip("출격 장면 오른쪽 여백에 이름과 장비 정보를 표시합니다.")]
        public bool infoOnRight;
        [TextArea] public string description;
        [TextArea] public string nativeDescription;
        public Color accent = Color.white;
        public WeaponKit weapons = new();
        // 순서: 정상, 손상 1단계, 손상 2단계.
        public DamageSpriteSet[] damageSprites = new DamageSpriteSet[3];
        [Min(0f)] public float flightFramesPerSecond = 7f;
        public Sprite chargeField;
        public Sprite bombField;
        [Min(1f)] public float bombFieldScale = 1.25f;
        public AudioClip shotSound;
        public AudioClip chargeSound;
        public AudioClip bombSound;
        public AudioClip hitSound;

        public int DamageIndex(int hits) => Mathf.Clamp(hits, 0, 2);

        public Sprite FlightSprite(int hits) => ResolveSprite(hits, portrait: false);

        public Sprite AnimatedFlight(int hits, double seconds)
        {
            for (var i = damageSprites == null ? -1 : Mathf.Min(DamageIndex(hits), damageSprites.Length - 1); i >= 0; i--)
            {
                var set = damageSprites[i];
                if (set.flight == null) continue;
                // 인스펙터에서 기본 그림만 바꾼 경우 옛 애니메이션이 섞이지 않게 한다.
                var frames = set.flightFrames;
                if (frames == null || frames.Length < 2 || frames[0] != set.flight || flightFramesPerSecond <= 0f)
                    return set.flight;
                var index = (int)(Math.Max(0d, seconds) * flightFramesPerSecond % frames.Length);
                return frames[index] != null ? frames[index] : set.flight;
            }
            return null;
        }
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
