using System.IO;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static class CombatMachineAtlas
    {
        private const string Source = CombatPainting.Folder + "Machines.png";
        public static bool Available => File.Exists(Source);
        private static CombatPainting sheet;
        private static RectInt[] regions;
        public static int Width(bool boss) => boss ? 480 : 176;
        public static int Height(bool boss) => boss ? 288 : 112;
        public static float Scale(bool boss) => boss ? 130f : 126f;

        private static RectInt Region(int design, bool boss)
        {
            if (sheet == null)
            {
                sheet = new CombatPainting(Source);
                regions = new RectInt[6];
                // 왼쪽의 긴 보스가 행의 약 64%를 쓴다. 분할선은 원화의 투명 여백을 지난다.
                var columns = new[] { 0, Mathf.RoundToInt(sheet.Width * .64f), sheet.Width };
                var rows = new[] { 0, Mathf.RoundToInt(sheet.Height * .326f),
                    Mathf.RoundToInt(sheet.Height * .600f), sheet.Height };
                for (var row = 0; row < 3; row++)
                for (var col = 0; col < 2; col++)
                {
                    var cell = new RectInt(columns[col], rows[row],
                        columns[col + 1] - columns[col], rows[row + 1] - rows[row]);
                    regions[row * 2 + col] = sheet.VisibleRegion(cell);
                }
            }
            return regions[design * 2 + (boss ? 0 : 1)];
        }

        public static Color32[] Render(int design, bool boss, int frame)
        {
            var source = Region(design, boss);
            var width = Width(boss);
            var height = Height(boss);
            var scale = Mathf.Min((width * .94f) / source.width, (height * .85f) / source.height);
            var angle = frame * 2f * Mathf.PI / (boss ? 6 : 9);
            var phase = Mathf.Sin(angle);
            var result = new Color32[width * height];
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var u = .5f + (x + .5f - width * .5f) / (scale * source.width);
                var v = .5f + (y + .5f - height * .5f) / (scale * source.height);
                if (boss && design == 1)
                {
                    var tail = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.56f, .97f, u));
                    v -= phase * tail * .078f;
                    u -= (1f - Mathf.Cos(angle)) * tail * .013f;
                }
                else if (boss && design == 2)
                {
                    var dx = u - .5f; var dy = (v - .5f) * source.height / source.width;
                    var radius = Mathf.Sqrt(dx * dx + dy * dy);
                    var rim = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.15f, .32f, radius));
                    var roll = .055f * phase * rim;
                    // 다른 축의 원근 변화가 더해져 고리가 돌아가는 여섯 자세가 서로 구별된다.
                    var tilt = 1f + .049f * (1f - Mathf.Cos(angle)) * rim;
                    u = .5f + (dx * Mathf.Cos(roll) - dy * Mathf.Sin(roll)) * tilt;
                    v = .5f + (dx * Mathf.Sin(roll) + dy * Mathf.Cos(roll)) * source.width / (source.height * tilt);
                }
                else if (boss)
                {
                    var rods = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.60f, .91f, v));
                    u -= phase * .012f * rods;
                    v -= (1f - Mathf.Cos(angle)) * .013f * rods;
                }
                else if (design == 1)
                {
                    // 나방의 몸통은 화면 중심에 두고 위아래 날개만 접었다 편다.
                    var wing = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.05f, .40f, Mathf.Abs(v - .5f)));
                    v = .5f + (v - .5f) * (1f + .28f * wing * (1f - Mathf.Cos(angle)));
                    u -= phase * wing * .016f;
                }
                if (u < 0 || u > 1 || v < 0 || v > 1) continue;
                var c = sheet.Sample(source.x + u * (source.width - 1), source.y + v * (source.height - 1), true);
                result[(height - 1 - y) * width + x] = c;
            }
            EdgeLight(result, width, height);
            return result;
        }

        private static void EdgeLight(Color32[] colors, int width, int height)
        {
            var raw = (Color32[])colors.Clone();
            // 그림 내부의 명암을 살리고 가는 역광만 둘러 배경 위의 측면 윤곽을 읽게 한다.
            for (var y = 1; y < height - 1; y++)
            for (var x = 1; x < width - 1; x++)
            {
                var i = y * width + x;
                if (raw[i].a >= 105) continue;
                var top = Mathf.Max(raw[i - width].a, raw[i + 1].a);
                var bottom = Mathf.Max(raw[i + width].a, raw[i - 1].a);
                var edge = Mathf.Max(top * .60f, bottom * .57f) / 255f * (1f - raw[i].a / 255f);
                if (edge < .06f) continue;
                var rim = top > bottom ? new Color32(201, 190, 157, 255) : new Color32(34, 44, 49, 255);
                var alpha = raw[i].a / 255f + edge;
                var value = Color32.Lerp(raw[i], rim, edge / alpha);
                value.a = (byte)Mathf.RoundToInt(alpha * 255f);
                colors[i] = value;
            }
        }
    }
}
