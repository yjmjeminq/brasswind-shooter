using UnityEngine;

namespace Brasswind
{
    public static class SweptHit
    {
        public static bool Capsule(Vector2 from, Vector2 to, Vector2 start, Vector2 end, float radius,
            out float entry)
        {
            var axis = end - start;
            var length = axis.magnitude;
            if (length < .00001f) return Circle(from, to, start, start, radius, out entry);

            var tangent = axis / length;
            var normal = new Vector2(-tangent.y, tangent.x);
            var along = Vector2.Dot(from - start, tangent);
            var across = Vector2.Dot(from - start, normal);
            entry = 0f;
            if (along >= 0f && along <= length && Mathf.Abs(across) <= radius) return true;

            entry = float.PositiveInfinity;
            if (Circle(from, to, start, start, radius, out var first)) entry = first;
            if (Circle(from, to, end, end, radius, out var last)) entry = Mathf.Min(entry, last);

            // 둥근 양 끝 외에 두 평행한 옆면으로 처음 들어오는 시각도 비교한다.
            var step = to - from;
            var crossStep = Vector2.Dot(step, normal);
            if (Mathf.Abs(across) > radius && across * crossStep < 0f)
            {
                var time = (Mathf.Sign(across) * radius - across) / crossStep;
                var point = along + time * Vector2.Dot(step, tangent);
                if (time <= 1f && point >= 0f && point <= length) entry = Mathf.Min(entry, time);
            }
            return entry <= 1f;
        }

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
