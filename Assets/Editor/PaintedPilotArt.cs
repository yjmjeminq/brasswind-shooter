using System;
using System.IO;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static class PaintedPilotArt
    {
        private const string SourceFolder = "Assets/Editor/PilotMasters/";
        public const int PortraitWidth = 432, PortraitHeight = 520;
        public const int FlightWidth = 400, FlightHeight = 312;
        public const float FlightPixelsPerUnit = 168f;
        private static readonly Vector2 Pivot = new(FlightWidth / 2f, FlightHeight / 2f);

        // 벨트 버클과 실제 발광부를 원화의 좌상단 기준 픽셀에서 측정했다.
        private readonly struct FlightRig
        {
            public readonly Vector2 belt, lowerGlove, upperGlove;
            public readonly float scale;
            public FlightRig(Vector2 belt, Vector2 lower, Vector2 upper, float scale)
            {
                this.belt = belt;
                lowerGlove = lower;
                upperGlove = upper;
                this.scale = scale;
            }
            public Vector2 ToSprite(Vector2 source) => Pivot + (source - belt) * scale;
            public Vector2 ToWorld(Vector2 source)
            {
                var offset = (source - belt) * (scale / FlightPixelsPerUnit);
                return new Vector2(offset.x, -offset.y);
            }
        }

        private static readonly FlightRig[] Rigs =
        {
            new(new Vector2(1024, 477), new Vector2(1742, 349), new Vector2(1742, 349), .1875f),
            new(new Vector2(1004, 548), new Vector2(1672, 474), new Vector2(1746, 230), .193f)
        };

        private static string Source(int pilot, bool portrait) =>
            SourceFolder + (portrait ? "Portraits.png" : pilot == 0 ? "YunFlight.png" : "SeoFlight.png");

        public static bool HasSource(int pilot, bool portrait) => File.Exists(Source(pilot, portrait));

        public static void SetGlovePositions(WeaponKit kit, int pilot)
        {
            if (!HasSource(pilot, false)) return;
            var rig = Rigs[pilot];
            var low = rig.ToWorld(rig.lowerGlove);
            var high = rig.ToWorld(rig.upperGlove);
            kit.muzzleOffset = (low + high) * .5f;
            if (kit.shotLanes < 2) return;
            kit.shotLaneStagger = high.x - low.x;
            kit.shotLaneSpacing = high.y - low.y;
        }

        public static Color32[] Portrait(int pilot, int damage)
        {
            var painting = new Painting(Source(pilot, true), 2);
            var result = new Color32[PortraitWidth * PortraitHeight];
            var panelWidth = painting.width / 2f;
            var step = panelWidth / PortraitWidth;
            for (var y = 0; y < PortraitHeight; y++)
            for (var x = 0; x < PortraitWidth; x++)
            {
                var sourceX = panelWidth * pilot + (x + .5f) * step - .5f;
                result[(PortraitHeight - 1 - y) * PortraitWidth + x] = painting.Sample(sourceX, (y + .5f) * step - .5f);
            }
            PilotEquipmentWear.Apply(result, PortraitWidth, PortraitHeight, pilot, damage, true);
            return result;
        }

        public static Color32[] Flight(int pilot, int damage, int frame)
        {
            var painting = new Painting(Source(pilot, false), 4);
            var rig = Rigs[pilot];
            var result = new Color32[FlightWidth * FlightHeight];
            var phase = frame == 1 ? 1f : frame == 2 ? -1f : 0f;
            for (var y = 0; y < FlightHeight; y++)
            for (var x = 0; x < FlightWidth; x++)
            {
                // 머리끈·도포 자락·뒷다리만 바람을 탄다. 허리와 양손의 위치는 세 자세에서 같다.
                var flex = Mathf.SmoothStep(0f, 1f, (Pivot.x - 14f - x) / 140f) * phase;
                var high = Mathf.SmoothStep(0f, 1f, (147f - y) / 28f);
                var boot = Mathf.SmoothStep(0f, 1f, (y - 157f) / 32f);
                var sway = pilot == 0 ? 9f * high - 7f * (1f - high) + 11f * boot
                    : 6.8f * (1f - boot) - 6f * boot;
                var sourceX = rig.belt.x + (x - Pivot.x - flex * (high - .45f) * 2.8f) / rig.scale;
                var sourceY = rig.belt.y + (y - Pivot.y - flex * sway) / rig.scale;
                var c = painting.Sample(sourceX, sourceY);
                if (c.a > 0)
                {
                    // 어두운 도심 배경에서 남색 천과 머리의 중간 밝기를 읽을 수 있게 한다.
                    c.r = FlightLight[c.r];
                    c.g = FlightLight[c.g];
                    c.b = FlightLight[c.b];
                }
                result[(FlightHeight - 1 - y) * FlightWidth + x] = c;
            }
            PilotEquipmentWear.Apply(result, FlightWidth, FlightHeight, pilot, damage, false);
            var rim = pilot == 0 ? new Color32(150, 193, 184, 255) : new Color32(221, 167, 113, 255);
            EdgeLight(result, rim);
            var enamel = pilot == 0 ? new Color32(112, 205, 189, 255) : new Color32(233, 169, 101, 255);
            PilotEquipmentWear.BeltLight(result, FlightWidth, FlightHeight, Pivot, enamel);
            var tip = pilot == 0 ? new Color32(223, 255, 234, 255) : new Color32(255, 239, 187, 255);
            PilotEquipmentWear.Glow(result, FlightWidth, FlightHeight, rig.ToSprite(rig.lowerGlove), 2.3f, tip);
            if (pilot == 1)
                PilotEquipmentWear.Glow(result, FlightWidth, FlightHeight, rig.ToSprite(rig.upperGlove), 2.3f, tip);
            return result;
        }

        private static readonly byte[] FlightLight = BuildFlightLight();
        private static byte[] BuildFlightLight()
        {
            var values = new byte[256];
            for (var i = 0; i < values.Length; i++)
                values[i] = (byte)Mathf.RoundToInt(255f * Mathf.Pow(i / 255f, .86f));
            return values;
        }

        private static void EdgeLight(Color32[] result, Color32 rim)
        {
            var source = (Color32[])result.Clone();
            for (var y = 2; y < FlightHeight - 2; y++)
            for (var x = 2; x < FlightWidth - 2; x++)
            {
                var i = y * FlightWidth + x;
                var c = source[i];
                if (c.a > 200) continue;
                var behind = Mathf.Max(source[i - FlightWidth * 2].a, source[i + 2].a);
                var outer = behind / 255f * .55f * (1f - c.a / 255f);
                if (outer <= .015f) continue;
                var alpha = c.a / 255f + outer;
                var mixture = Color32.Lerp(c, rim, outer / alpha);
                mixture.a = (byte)Mathf.RoundToInt(alpha * 255f);
                result[i] = mixture;
            }
        }

        // 원화의 투명 배경색이 머리카락 외곽에 번지지 않도록 알파를 곱한 상태에서 축소한다.
        private sealed class Painting
        {
            public readonly int width;
            private readonly int height, stride, rows, factor;
            private readonly Color32[] premultiplied;

            public Painting(string path, int factor)
            {
                this.factor = factor;
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                try
                {
                    if (!texture.LoadImage(File.ReadAllBytes(path))) throw new InvalidDataException(path);
                    width = texture.width;
                    height = texture.height;
                    var raw = texture.GetPixels32();
                    stride = (width + factor - 1) / factor;
                    rows = (height + factor - 1) / factor;
                    premultiplied = new Color32[stride * rows];
                    for (var y = 0; y < rows; y++)
                    for (var x = 0; x < stride; x++)
                    {
                        int red = 0, green = 0, blue = 0, alpha = 0;
                        for (var dy = 0; dy < factor && y * factor + dy < height; dy++)
                        for (var dx = 0; dx < factor && x * factor + dx < width; dx++)
                        {
                            var c = raw[(height - 1 - y * factor - dy) * width + x * factor + dx];
                            var a = Mathf.Clamp((c.a - 3) * 255 / 246, 0, 255);
                            alpha += a;
                            red += c.r * a;
                            green += c.g * a;
                            blue += c.b * a;
                        }
                        var count = factor * factor;
                        premultiplied[y * stride + x] = new Color32((byte)(red / (255 * count)),
                            (byte)(green / (255 * count)), (byte)(blue / (255 * count)), (byte)(alpha / count));
                    }
                }
                finally { UnityEngine.Object.DestroyImmediate(texture); }
            }

            public Color32 Sample(float x, float y)
            {
                if (x < -.5f || y < -.5f || x >= width - .5f || y >= height - .5f) return default;
                x = Mathf.Clamp((x + .5f) / factor - .5f, 0, stride - 1);
                y = Mathf.Clamp((y + .5f) / factor - .5f, 0, rows - 1);
                int x0 = (int)x, y0 = (int)y;
                var x1 = Mathf.Min(x0 + 1, stride - 1);
                var y1 = Mathf.Min(y0 + 1, rows - 1);
                var top = Color32.Lerp(premultiplied[y0 * stride + x0], premultiplied[y0 * stride + x1], x - x0);
                var bottom = Color32.Lerp(premultiplied[y1 * stride + x0], premultiplied[y1 * stride + x1], x - x0);
                var mixed = Color32.Lerp(top, bottom, y - y0);
                if (mixed.a <= 2) return default;
                var gain = 255f / mixed.a;
                return new Color32(Channel(mixed.r * gain), Channel(mixed.g * gain), Channel(mixed.b * gain), mixed.a);
            }
            private static byte Channel(float value) => (byte)Mathf.Clamp(Mathf.RoundToInt(value), 0, 255);
        }
    }
}
