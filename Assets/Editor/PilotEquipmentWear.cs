using UnityEngine;

namespace Brasswind.Editor
{
    internal static class PilotEquipmentWear
    {
        public static void Apply(Color32[] image, int width, int height, int pilot, int damage, bool portrait)
        {
            if (damage == 0) return;
            var yun = pilot == 0;
            if (portrait)
            {
                if (yun)
                {
                    Scuff(image, width, height, new Vector2(345, 308), 38, 18, 28, false);
                    if (damage >= 2)
                    {
                        Scuff(image, width, height, new Vector2(284, 483), 41, 16, -33, true);
                        Scuff(image, width, height, new Vector2(270, 267), 22, 10, -55, true);
                    }
                }
                else
                {
                    Scuff(image, width, height, new Vector2(101, 315), 36, 18, -57, false);
                    if (damage >= 2)
                    {
                        Scuff(image, width, height, new Vector2(370, 262), 30, 15, 39, true);
                        Scuff(image, width, height, new Vector2(225, 76), 25, 9, -12, true);
                    }
                }
            }
            else if (yun)
            {
                Scuff(image, width, height, new Vector2(252, 127), 18, 10, -22, false);
                if (damage >= 2) Scuff(image, width, height, new Vector2(302, 130), 20, 7, -10, true);
            }
            else
            {
                Scuff(image, width, height, new Vector2(227, 111), 16, 10, 32, false);
                if (damage >= 2) Scuff(image, width, height, new Vector2(186, 102), 13, 13, -33, true);
            }
        }

        private static void Scuff(Color32[] image, int width, int height, Vector2 center,
            float radiusX, float radiusY, float angle, bool metal)
        {
            var sin = Mathf.Sin(angle * Mathf.Deg2Rad);
            var cos = Mathf.Cos(angle * Mathf.Deg2Rad);
            var size = Mathf.CeilToInt(Mathf.Max(radiusX, radiusY) + 1);
            var soot = metal ? new Color32(54, 46, 48, 255) : new Color32(52, 45, 49, 255);
            var exposed = metal ? new Color32(243, 188, 123, 255) : new Color32(196, 174, 153, 255);
            for (var y = Mathf.Max(0, (int)center.y - size); y < Mathf.Min(height, (int)center.y + size); y++)
            for (var x = Mathf.Max(0, (int)center.x - size); x < Mathf.Min(width, (int)center.x + size); x++)
            {
                var i = (height - 1 - y) * width + x;
                var original = image[i];
                if (original.a < 200) continue;
                var dx = x - center.x;
                var dy = y - center.y;
                var u = (dx * cos + dy * sin) / radiusX;
                var v = (dy * cos - dx * sin) / radiusY;
                var edge = 1f - u * u - v * v;
                if (edge <= 0f) continue;
                // 타원 전체를 칠하지 않고 원단 결을 따라 그을음·찢긴 틈·드러난 실밥을 겹친다.
                var grain = Mathf.PerlinNoise(x * .24f + 47f, y * .35f + 23f);
                var coverage = Mathf.Clamp01((edge - .16f + (grain - .5f) * .55f) * 1.7f);
                var damage = Color32.Lerp(original, soot, coverage * (.42f + grain * .38f));
                var furrow = v - .25f * u + .1f * Mathf.Sin(u * 8f);
                var line = Mathf.Min(Mathf.Abs(furrow + .23f), Mathf.Abs(furrow - .31f + .07f * u));
                if (line < .14f) damage = Color32.Lerp(damage, new Color32(46, 42, 45, 255),
                    coverage * Mathf.Clamp01(1f - line / .14f));
                var glint = Mathf.Min(Mathf.Abs(furrow + .32f), Mathf.Abs(furrow - .23f + .07f * u));
                var thread = Mathf.Clamp01((.085f - glint) * 14f) * coverage * (grain * .62f + .38f);
                damage = Color32.Lerp(damage, exposed, thread);
                damage.a = original.a;
                image[i] = damage;
            }
        }

        public static void BeltLight(Color32[] image, int width, int height, Vector2 center, Color32 enamel)
        {
            // 720p에서도 피격점이 읽히도록 버클에 실제 플레이어 좌표와 일치하는 빛을 새긴다.
            Glow(image, width, height, center, 9f, new Color32(90, 77, 63, 255));
            Glow(image, width, height, center, 7.8f, new Color32(196, 159, 107, 255));
            Glow(image, width, height, center, 6.4f, new Color32(41, 53, 61, 255));
            Glow(image, width, height, center, 5.1f, enamel);
            Glow(image, width, height, center, 2.85f, new Color32(255, 239, 211, 255));
        }

        public static void Glow(Color32[] image, int width, int height, Vector2 center, float radius, Color32 color)
        {
            var left = Mathf.Max(0, Mathf.FloorToInt(center.x - radius - 1));
            var top = Mathf.Max(0, Mathf.FloorToInt(center.y - radius - 1));
            var right = Mathf.Min(width - 1, Mathf.CeilToInt(center.x + radius + 1));
            var bottom = Mathf.Min(height - 1, Mathf.CeilToInt(center.y + radius + 1));
            for (var y = top; y <= bottom; y++)
            for (var x = left; x <= right; x++)
            {
                var coverage = Mathf.Clamp01(radius + .45f - Vector2.Distance(center, new Vector2(x, y)));
                if (coverage == 0) continue;
                var i = (height - 1 - y) * width + x;
                image[i] = Color32.Lerp(image[i], color, coverage);
            }
        }
    }
}
