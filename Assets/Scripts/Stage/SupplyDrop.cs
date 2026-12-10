using UnityEngine;

namespace Brasswind
{
    public enum SupplyKind { None, Power, Bomb }

    public sealed class SupplyDrop : MonoBehaviour
    {
        private SpriteRenderer art;
        private Vector2 drift;
        private float elapsed;
        public SupplyKind Kind { get; private set; }
        public Vector2 Position => transform.position;

        public void Open(SupplyKind kind, Sprite badge, Vector2 position)
        {
            Kind = kind;
            art = GetComponent<SpriteRenderer>();
            art.sprite = badge;
            art.sortingOrder = 17;
            elapsed = 0f;
            drift = new Vector2(Mathf.Clamp(position.x,-9.6f,10f),Mathf.Clamp(position.y,-4.55f,3.95f));
            transform.position = drift;
            transform.localScale = Vector3.one * .72f;
            gameObject.SetActive(true);
        }

        public bool Advance(float delta, PlayerPilot pilot, out bool collected)
        {
            elapsed += delta;
            var previous = Position;
            drift.x -= 2.55f * delta;
            var next = drift + Vector2.up * (.28f * Mathf.Sin(elapsed * 3.8f));
            // 가까이 접근한 훈장은 탄을 피하며 움직여도 손에 들어온다.
            if ((previous - pilot.Position).sqrMagnitude < 1.65f * 1.65f)
            {
                next = Vector2.MoveTowards(previous, pilot.Position, 10.5f * delta);
                drift = next - Vector2.up * (.28f * Mathf.Sin(elapsed * 3.8f));
            }
            transform.position = next;
            transform.localScale = Vector3.one * (.72f + .045f * Mathf.Sin(elapsed * 7f));
            collected = pilot.Alive && SweptHit.Circle(previous,next,pilot.PreviousPosition,pilot.Position,.57f,out _);
            return collected || Playfield.Outside(next,1f) || elapsed > 11f;
        }
    }
}
