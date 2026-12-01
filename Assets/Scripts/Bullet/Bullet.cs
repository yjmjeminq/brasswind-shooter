using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed class Bullet : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer art;
        [SerializeField] private Sprite friendlySprite;
        [SerializeField] private Sprite hostileSprite;
        private Vector2 velocity;
        private readonly HashSet<int> hitTargets = new();

        public bool RegisterHit(int targetId) => hitTargets.Add(targetId);
        public bool Friendly { get; private set; }
        public int Damage { get; private set; }
        public bool Pierces { get; private set; }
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
    }
}
