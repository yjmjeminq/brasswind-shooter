using UnityEngine;

namespace Brasswind
{
    public static class Playfield
    {
        public const float HalfWidth = 10.666667f;
        public const float HalfHeight = 6f;

        public static Vector2 Clamp(Vector2 point, float padding)
        {
            return new Vector2(
                Mathf.Clamp(point.x, -HalfWidth + padding, HalfWidth - padding),
                Mathf.Clamp(point.y, -HalfHeight + padding, HalfHeight - padding));
        }

        public static bool Outside(Vector2 point, float margin)
        {
            return Mathf.Abs(point.x) > HalfWidth + margin || Mathf.Abs(point.y) > HalfHeight + margin;
        }

        public static Vector2 Angled(Vector2 direction, float degrees)
        {
            var radians = degrees * Mathf.Deg2Rad;
            var sine = Mathf.Sin(radians);
            var cosine = Mathf.Cos(radians);
            return new Vector2(direction.x * cosine - direction.y * sine, direction.x * sine + direction.y * cosine);
        }
    }
}
