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
        private float repeatWidth = TileWidth;
        private Vector3 origin;

        public float Offset => offset;

        public void Apply(Sprite sprite, Color tint, float start = 0f)
        {
            // 한 화면보다 넓은 원경은 가로 비율을 보존하고, 일반 배경은 한 화면을 채운다.
            var height = 2f * Playfield.HalfHeight;
            var size = sprite != null ? sprite.bounds.size : Vector3.one;
            repeatWidth = Mathf.Max(TileWidth, height * size.x / size.y);
            origin = Vector3.right * ((repeatWidth - TileWidth) * 0.5f);
            if (sprite != null)
            {
                var center = sprite.bounds.center;
                origin -= new Vector3(center.x * repeatWidth / size.x, center.y * height / size.y);
            }
            ApplyTile(leftTile, sprite, tint);
            ApplyTile(rightTile, sprite, tint);
            offset = Mathf.Repeat(start, 1f) * repeatWidth;
            Advance(0f);
        }

        public void Advance(float delta)
        {
            // 타일 두 장을 같은 폭으로 이동시켜 이음새 없이 반복한다.
            offset = Mathf.Repeat(offset + delta * speed, repeatWidth);
            if (leftTile != null) leftTile.transform.localPosition = origin + Vector3.left * offset;
            if (rightTile != null) rightTile.transform.localPosition = origin + Vector3.right * (repeatWidth - offset);
        }

        private void ApplyTile(SpriteRenderer tile, Sprite sprite, Color tint)
        {
            if (tile == null) return;
            tile.sprite = sprite;
            tile.color = tint;
            if (sprite == null) return;

            var size = sprite.bounds.size;
            tile.transform.localScale = new Vector3(repeatWidth / size.x, Playfield.HalfHeight * 2f / size.y, 1f);
        }
    }
}
