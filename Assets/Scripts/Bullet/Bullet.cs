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
    public sealed class Bullet : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer art;
        [SerializeField] private Sprite friendlySprite;
        [SerializeField] private Sprite hostileSprite;
        [CombatAssetField] private Sprite chargeLance;
        [CombatAssetField] private Sprite chargePetal;
        private Vector2 velocity;
        private readonly HashSet<int> hitTargets = new();

        public bool RegisterHit(int targetId) => hitTargets.Add(targetId);
        public bool Friendly { get; private set; }
        public int Damage { get; private set; }
        public bool Pierces { get; private set; }
        public bool Charged { get; private set; }
        public Color Tint { get; private set; }
        private SpriteRenderer core;
        public float Radius { get; private set; }
        public Vector2 Position => transform.position;
        public Vector2 PreviousPosition { get; private set; }

        public void Launch(Vector2 origin, Vector2 direction, float speed, bool friendly, int damage,
            bool pierces, Color tint, float radius)
        {
            transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
            PreviousPosition = origin;
            hitTargets.Clear();
            velocity = direction * speed;
            Friendly = friendly;
            Charged = false;
            Tint = tint;
            if (core != null) core.enabled = false;
            Damage = damage;
            Pierces = pierces;
            Radius = radius;
            transform.localScale = Vector3.one * (radius / 0.1f);
            if (art != null)
            {
                art.sprite = friendly ? friendlySprite : hostileSprite;
                art.color = tint;
                art.sortingOrder = friendly ? 14 : 15;
            }
        }

        public void Advance(float delta)
        {
            PreviousPosition = Position;
            transform.position = Position + velocity * delta;
        }

        public void ShapeCharge(bool lance, float strength)
        {
            Charged = true;
            if (art == null) return;
            var skin = lance ? chargeLance : chargePetal;
            art.sprite = skin != null ? skin : ArcadeArt.Get(lance ? Mark.Lance : Mark.Petal);
            art.color = Tint;
            transform.localScale = new Vector3(lance ? 2.6f : 1.05f, lance ? .78f : .50f, 1f) * strength;
            if (core == null)
            {
                var child = new GameObject("Charge core");
                child.transform.SetParent(transform, false);
                core = child.AddComponent<SpriteRenderer>();
            }
            core.enabled = true;
            core.sprite = art.sprite;
            core.sortingOrder = art.sortingOrder + 1;
            core.color = Color.white;
            core.transform.localScale = new Vector3(.82f,.47f,1f);
        }
    }
}
