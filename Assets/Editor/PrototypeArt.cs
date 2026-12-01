using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static class PrototypeArt
    {
        private const string Root = "Assets/PrototypeArt";
        private static readonly Color32 Dark = Hex(0x16222c);
        private static readonly Color32 Light = Hex(0xe8dbb6);

        public static Sprite PilotCraft(int pilot, int damage)
        {
            return Save($"pilot_{pilot}_flight_{damage}", 172, 88, 88f, p =>
            {
                var accent = pilot == 0 ? Hex(0x6ff1d8) : Hex(0xffb157);
                var shade = pilot == 0 ? Hex(0x23798a) : Hex(0x9b4b4b);
                p.Poly(Dark, 13,43, 31,31, 8,9, 38,11, 79,24, 137,30, 165,43, 130,54, 90,64, 44,81, 19,78, 31,56);
                p.Poly(shade, 24,43, 47,36, 24,18, 58,21, 103,32, 148,41, 104,53, 52,68, 36,69, 49,51);
                p.Poly(accent, 31,40, 68,30, 121,34, 159,43, 120,49, 65,54);
                p.Poly(Light, 57,44, 81,57, 111,55, 128,46, 105,42);
                p.Poly(shade, 76,47, 92,55, 109,53, 117,47, 104,44);
                p.Rect(29, 40, 23, 6, Light);
                p.Rect(13, 41, 15, 4, accent);
                if (pilot == 1)
                {
                    p.Poly(Light, 92,27, 128,27, 151,31, 129,34, 96,33);
                    p.Poly(Light, 92,53, 128,53, 151,57, 129,60, 96,59);
                }
                if (damage > 0) p.Poly(Dark, 72,30, 83,51, 91,52, 82,38, 93,38, 79,26);
                if (damage > 1) p.Poly(Hex(0xf46641), 45,47, 59,60, 54,47, 68,40, 50,40, 49,29);
            });
        }

        public static Sprite Portrait(int pilot, int damage)
        {
            return Save($"pilot_{pilot}_portrait_{damage}", 192, 228, 100f, p =>
            {
                var accent = pilot == 0 ? Hex(0x66d9cc) : Hex(0xfaa052);
                var shade = pilot == 0 ? Hex(0x216273) : Hex(0x8b4256);
                var skin = pilot == 0 ? Hex(0xba7b63) : Hex(0xd7a17a);
                p.Disc(96, 121, 91, Hex(0x203646));
                p.Disc(96, 121, 88, Hex(0x294657));
                p.Poly(Dark, 14,16, 22,52, 61,77, 75,98, 55,146, 53,171, 68,203, 95,215, 136,204, 155,181, 153,151, 134,99, 144,74, 172,55, 181,16);
                p.Poly(shade, 22,23, 34,53, 70,73, 95,59, 122,75, 162,54, 170,23);
                p.Poly(accent, 22,23, 38,51, 52,56, 43,25);
                p.Poly(accent, 150,23, 142,55, 155,50, 170,23);
                p.Poly(skin, 70,148, 80,181, 114,182, 136,153, 128,126, 111,107, 93,101, 77,118);
                p.Poly(Light, 73,175, 85,197, 109,207, 139,194, 150,174, 128,168, 91,172);
                p.Poly(shade, 68,175, 85,187, 111,185, 136,180, 150,170, 140,154, 125,151, 105,164, 88,151, 63,154);
                p.Poly(Dark, 72,169, 103,173, 128,167, 142,163, 136,151, 112,153, 102,161, 87,151, 71,153);
                p.Poly(accent, 76,165, 96,168, 90,159, 75,157);
                p.Poly(accent, 111,168, 134,162, 133,156, 116,157);
                p.Poly(Dark, 87,123, 99,122, 109,127, 106,118, 93,115);
                p.Poly(Light, 67,77, 93,64, 115,68, 129,81, 140,62, 126,47, 88,47, 55,64);
                p.Rect(89, 36, 26, 5, accent);
                if (damage > 0) p.Poly(Dark, 114,156, 122,175, 131,182, 123,159, 128,149);
                if (damage > 1) p.Poly(Hex(0xef6447), 28,39, 49,64, 43,44, 56,32, 40,35, 34,25);
            });
        }

        public static Sprite Enemy(int design, bool boss)
        {
            var size = boss ? 270 : 120;
            var tints = new[] { Hex(0xd98d65), Hex(0xbf82bd), Hex(0xcfb068) };
            return Save((boss ? "boss_" : "enemy_") + design, size, size * 2 / 3, boss ? 81f : 87f, p =>
            {
                var center = size / 3;
                var color = tints[design];
                const int x0 = 8;
                p.Poly(Dark, x0,center, size/4,center+14, size/2,size*2/3-5, size*3/4,size*2/3-8,
                    size-9,center+10, size-8,center-12, size*3/4,8, size/2,5, size/4,center-14);
                p.Poly(color, 14,center, size/3,center+10, size/2,size*2/3-12, size*3/4,size*2/3-13,
                    size-13,center+4, size-13,center-8, size*3/4,15, size/2,13, size/3,center-10);
                p.Poly(Dark, 21,center, size/3,center+11, size*3/4,center+13, size-17,center+3,
                    size*3/4,center-12, size/3,center-9);
                p.Disc(size*3/5, center, boss ? 24 : 9, color);
                p.Disc(size*3/5, center, boss ? 16 : 5, Dark);
                p.Rect(size/6, center-2, size/3, 4, Light);
                p.Rect(size*4/5, center-3, size/8, 6, Light);
                if (boss)
                {
                    p.Poly(Dark, 32,center+11, 122,center+62, 177,center+76, 161,center+31, 125,center+9);
                    p.Poly(Dark, 32,center-11, 122,center-62, 177,center-76, 161,center-31, 125,center-9);
                    p.Poly(color, 50,center+14, 131,center+58, 164,center+67, 150,center+39, 112,center+16);
                    p.Poly(color, 50,center-14, 131,center-58, 164,center-67, 150,center-39, 112,center-16);
                    p.Disc(140, center+40, 9, Light);
                    p.Disc(140, center-40, 9, Light);
                }
            });
        }

        public static Sprite Projectile(string name)
        {
            return Save("projectile_" + name, 56, 36, 104f, p =>
            {
                if (name == "hostile")
                {
                    p.Disc(28, 18, 13, new Color32(255, 255, 255, 94));
                    p.Disc(28, 18, 8, Hex(0xffffff));
                    p.Disc(28, 18, 4, Hex(0xffe9d6));
                }
                else
                {
                    p.Poly(new Color32(255,255,255,115), 2,18, 36,3, 53,18, 36,33);
                    p.Poly(Hex(0xffffff), 9,18, 42,10, 52,18, 42,26);
                }
            });
        }

        public static Sprite Terrain(int stage, int depth)
        {
            var palettes = new[]
            {
                new[] { Hex(0x1b3a52), Hex(0x20394e), Hex(0x172833), Hex(0xe3a36b) },
                new[] { Hex(0x333755), Hex(0x373348), Hex(0x271e34), Hex(0xf5a672) },
                new[] { Hex(0x513b49), Hex(0x423143), Hex(0x2a2536), Hex(0xee826b) }
            };
            return Save($"sector_{stage + 1}_band_{depth + 1}", 768, 432, 100f, p =>
            {
                var palette = palettes[stage];
                var rng = new System.Random(2026 + stage * 101 + depth * 21);
                if (depth == 0)
                {
                    for (var i = 0; i < 92; i++)
                        p.Rect(rng.Next(0, p.Width - 2), rng.Next(143, 411), i % 11 == 0 ? 3 : 1, 1,
                            new Color32(205, 220, 218, (byte)rng.Next(50, 168)));
                    p.Disc(567 - stage * 135, 302, 46, new Color32(palette[3].r, palette[3].g, palette[3].b, 133));
                    p.Disc(576 - stage * 135, 310, 31, Hex(stage == 1 ? 0x19172c : stage == 2 ? 0x241727 : 0x101e2e));
                    p.Ridge(125, 39f, palette[0], stage);
                }
                else if (depth == 1)
                {
                    p.Ridge(96, 19f, palette[1], stage + 3);
                    for (var i = 0; i < 16; i++)
                    {
                        var x = 9 + i * 47;
                        var h = rng.Next(57, 149);
                        p.Rect(x, 20, 24, h, palette[1]);
                        p.Rect(x + 10, h + 19, 2, 16, palette[1]);
                        if (i % 4 == stage || i % 7 == 1)
                        {
                            for (var level = 0; level < 3; level++)
                            {
                                var roof = h - level * 15;
                                var wide = level * 3;
                                p.Poly(palette[1], x - 10 - wide,roof+10, x+12,roof+26, x+34+wide,roof+10);
                                p.Rect(x+6, roof+3, 3, 3, palette[3]);
                                p.Rect(x+15, roof+3, 3, 3, palette[3]);
                            }
                        }
                        else
                        {
                            for (var y = 44; y < h + 13; y += 20)
                            {
                                p.Rect(x+4, y, 3, 7, palette[3]);
                                if (i % 2 == 0) p.Rect(x+15, y, 3, 7, palette[3]);
                            }
                        }
                    }
                }
                else
                {
                    p.Rect(0, 0, p.Width, 35, palette[2]);
                    p.Rect(0, 25, p.Width, 6, Dark);
                    for (var x = 17; x < p.Width - 35; x += 73)
                    {
                        var h = rng.Next(38, 78);
                        p.Rect(x, 26, 7, h - 26, palette[2]);
                        p.Rect(x-6, h, 27, 4, palette[2]);
                        p.Poly(palette[2], x+4,34, x+4,h-6, x+29,h-6, x+16,h-12);
                        p.Rect(x+13, h-3, 4, 3, palette[3]);
                    }
                }
            }, smooth: true);
        }

        private static Sprite Save(string name, int width, int height, float pixelsPerUnit, Action<Pixels> render,
            bool smooth = false)
        {
            var path = $"{Root}/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;

            Directory.CreateDirectory(Root);
            if (!File.Exists(path))
            {
                var pixels = new Pixels(width, height);
                render(pixels);
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                texture.SetPixels32(pixels.Data);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var import = (TextureImporter)AssetImporter.GetAtPath(path);
            import.textureType = TextureImporterType.Sprite;
            import.spriteImportMode = SpriteImportMode.Single;
            var definition = new TextureImporterSettings();
            import.ReadTextureSettings(definition);
            definition.spriteMeshType = SpriteMeshType.FullRect;
            import.SetTextureSettings(definition);
            import.spritePixelsPerUnit = pixelsPerUnit;
            import.mipmapEnabled = false;
            import.alphaIsTransparency = true;
            import.filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point;
            import.wrapMode = TextureWrapMode.Clamp;
            import.textureCompression = TextureImporterCompression.Uncompressed;
            import.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Color32 Hex(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        private sealed class Pixels
        {
            public int Width { get; }
            public int Height { get; }
            public Color32[] Data { get; }

            public Pixels(int width, int height)
            {
                Width = width;
                Height = height;
                Data = new Color32[width * height];
            }

            public void Rect(int x, int y, int width, int height, Color32 color)
            {
                var left = Mathf.Max(0, x);
                var right = Mathf.Min(Width, x + width);
                for (var row = Mathf.Max(0, y); row < Mathf.Min(Height, y + height); row++)
                    for (var col = left; col < right; col++) Data[row * Width + col] = color;
            }

            public void Disc(int x, int y, int radius, Color32 color)
            {
                for (var row = -radius; row <= radius; row++)
                {
                    var span = Mathf.FloorToInt(Mathf.Sqrt(radius * radius - row * row));
                    Rect(x - span, y + row, span * 2 + 1, 1, color);
                }
            }

            public void Poly(Color32 color, params int[] points)
            {
                var intersections = new int[points.Length / 2];
                for (var y = 0; y < Height; y++)
                {
                    var count = 0;
                    for (var i = 0; i < points.Length; i += 2)
                    {
                        var j = (i + 2) % points.Length;
                        var a = points[i + 1];
                        var b = points[j + 1];
                        if ((a > y) == (b > y)) continue;

                        intersections[count++] = Mathf.RoundToInt(points[i] + (points[j] - points[i]) * (y - a) / (float)(b - a));
                    }

                    Array.Sort(intersections, 0, count);
                    for (var i = 0; i + 1 < count; i += 2)
                        Rect(intersections[i], y, intersections[i + 1] - intersections[i] + 1, 1, color);
                }
            }

            public void Ridge(int baseline, float variance, Color32 color, int phase)
            {
                // 주기 함수로 가장자리 높이가 이어지도록 만든다.
                for (var x = 0; x < Width; x++)
                {
                    var angle = x * (Mathf.PI * 2f / Width);
                    var crest = baseline + variance * (0.55f * Mathf.Sin(angle * 2f + phase)
                        + 0.25f * Mathf.Sin(angle * 5f + phase) + 0.2f * Mathf.Sin(angle * 9f));
                    Rect(x, 0, 1, Mathf.RoundToInt(crest), color);
                }
            }
        }
    }
}
