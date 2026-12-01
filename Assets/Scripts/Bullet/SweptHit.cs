using UnityEngine;

namespace Brasswind
{
    public static class SweptHit
    {
        public static bool Circle(Vector2 from, Vector2 to, Vector2 targetFrom, Vector2 targetTo,
            float radius, out float entry)
        {
            // 두 물체의 상대 이동을 사용해 프레임 사이를 건너가는 탄도 검출한다.
            var start = from - targetFrom;
            var step = to - targetTo - start;
            var c = start.sqrMagnitude - radius * radius;
            entry = 0f;
            if (c <= 0f) return true;

            var a = step.sqrMagnitude;
            if (a < 0.000001f) return false;

            var b = Vector2.Dot(start, step);
            if (b >= 0f) return false;

            var discriminant = b * b - a * c;
            if (discriminant < 0f) return false;

            entry = (-b - Mathf.Sqrt(discriminant)) / a;
            return entry <= 1f;
        }
    }
}
