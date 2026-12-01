using UnityEngine;

namespace Brasswind
{
    public sealed class ParallaxBand : MonoBehaviour
    {
        public const float TileWidth = Playfield.HalfWidth * 2f;
        [SerializeField, Min(0f)] private float speed = 1f;
        [SerializeField] private SpriteRenderer leftTile;
        [SerializeField] private SpriteRenderer rightTile;
        private float offset;

        public float Offset => offset;

        public void Apply(Sprite sprite, Color tint)
        {
            ApplyTile(leftTile, sprite, tint);
            ApplyTile(rightTile, sprite, tint);
            offset = 0f;
            Advance(0f);
        }

        public void Advance(float delta)
        {
            // 타일 두 장을 같은 폭으로 이동시켜 이음새 없이 반복한다.
            offset = Mathf.Repeat(offset + delta * speed, TileWidth);
            if (leftTile != null) leftTile.transform.localPosition = Vector3.left * offset;
            if (rightTile != null) rightTile.transform.localPosition = Vector3.right * (TileWidth - offset);
        }

        private static void ApplyTile(SpriteRenderer tile, Sprite sprite, Color tint)
        {
            if (tile == null) return;
            tile.sprite = sprite;
            tile.color = tint;
            if (sprite == null) return;

            var size = sprite.bounds.size;
            tile.transform.localScale = new Vector3(TileWidth / size.x, Playfield.HalfHeight * 2f / size.y, 1f);
        }
    }
}
