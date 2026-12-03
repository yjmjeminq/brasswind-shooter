using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private const string Root = "Assets/PrototypeArt";
        private static readonly Color32 Dark = Hex(0x16222c);
        private static readonly Color32 Light = Hex(0xe8dbb6);
        private static readonly Color32 Iron = Hex(0x354653);
        private static readonly Color32 Brass = Hex(0xc58e51);
        private static readonly Color32 Gold = Hex(0xf1c985);
        private static readonly Color32 Glint = Hex(0xffe8ae);
        private static readonly Color32 Copper = Hex(0xab6142);

        private static Sprite Save(string name, int width, int height, float pixelsPerUnit, Action<Pixels> render,
            bool smooth = false, int samples = 1)
        {
            return SaveTexture(name, width, height, pixelsPerUnit, () =>
            {
                var pixels = new Pixels(width, height, samples);
                render(pixels);
                return pixels.Resolve();
            }, smooth);
        }

        private static Sprite SaveTexture(string name, int width, int height, float pixelsPerUnit,
            Func<Color32[]> render, bool smooth)
        {
            var path = $"{Root}/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;

            Directory.CreateDirectory(Root);
            if (!File.Exists(path))
            {
                var colors = render();
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                try
                {
                    texture.SetPixels32(colors);
                    texture.Apply();
                    File.WriteAllBytes(path, texture.EncodeToPNG());
                }
                finally { UnityEngine.Object.DestroyImmediate(texture); }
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
            public int Samples => samples;
            private readonly int samples;
            private readonly int stride;
            private readonly Color32[] data;

            public Pixels(int width, int height, int samples)
            {
                Width = width;
                Height = height;
                this.samples = samples;
                stride = width * samples;
                data = new Color32[stride * height * samples];
            }

            public Color32[] Resolve()
            {
                if (samples == 1) return data;
                // 투명 경계에 어두운 테두리가 남지 않게 알파를 곱한 색으로 축소한다.
                var result = new Color32[Width * Height];
                for (var y = 0; y < Height; y++)
                for (var x = 0; x < Width; x++)
                {
                    int red = 0, green = 0, blue = 0, alpha = 0;
                    for (var dy = 0; dy < samples; dy++)
                    for (var dx = 0; dx < samples; dx++)
                    {
                        var c = data[(y*samples+dy)*stride + x*samples+dx];
                        red += c.r*c.a;
                        green += c.g*c.a;
                        blue += c.b*c.a;
                        alpha += c.a;
                    }
                    if (alpha != 0)
                        result[y*Width+x] = new Color32((byte)(red/alpha), (byte)(green/alpha),
                            (byte)(blue/alpha), (byte)(alpha/(samples*samples)));
                }
                return result;
            }

            public void Mirror()
            {
                for (var offset = 0; offset < data.Length; offset += stride)
                    Array.Reverse(data, offset, stride);
            }

            public void Wash(Vector2 center, Vector2 xAxis, Vector2 yAxis, Color32 tint, float strength)
            {
                center *= samples;
                xAxis *= samples;
                yAxis *= samples;
                var determinant = xAxis.x * yAxis.y - xAxis.y * yAxis.x;
                if (Mathf.Abs(determinant) < 0.001f) return;
                var extentX = Mathf.Abs(xAxis.x) + Mathf.Abs(yAxis.x);
                var extentY = Mathf.Abs(xAxis.y) + Mathf.Abs(yAxis.y);
                var right = Mathf.Min(stride, Mathf.CeilToInt(center.x + extentX));
                var top = Mathf.Min(Height * samples, Mathf.CeilToInt(center.y + extentY));
                for (var y = Mathf.Max(0, Mathf.FloorToInt(center.y - extentY)); y < top; y++)
                for (var x = Mathf.Max(0, Mathf.FloorToInt(center.x - extentX)); x < right; x++)
                {
                    var dx = x + .5f - center.x;
                    var dy = y + .5f - center.y;
                    var u = (dx * yAxis.y - dy * yAxis.x) / determinant;
                    var v = (xAxis.x * dy - xAxis.y * dx) / determinant;
                    var falloff = 1f - u*u - v*v;
                    var offset = y * stride + x;
                    if (falloff <= 0f || data[offset].a != 255) continue;
                    data[offset] = Color32.Lerp(data[offset], tint, strength * falloff * falloff);
                }
            }

            public void Rect(int x, int y, int width, int height, Color32 color)
            {
                Fill(x*samples, y*samples, width*samples, height*samples, color);
            }

            private void Fill(int x, int y, int width, int height, Color32 color)
            {
                var left = Mathf.Max(0, x);
                var right = Mathf.Min(stride, x + width);
                for (var row = Mathf.Max(0, y); row < Mathf.Min(Height*samples, y + height); row++)
                    for (var col = left; col < right; col++) data[row * stride + col] = color;
            }

            public void Disc(int x, int y, int radius, Color32 color)
            {
                x *= samples;
                y *= samples;
                radius *= samples;
                for (var row = -radius; row <= radius; row++)
                {
                    var span = Mathf.FloorToInt(Mathf.Sqrt(radius * radius - row * row));
                    Fill(x - span, y + row, span * 2 + 1, 1, color);
                }
            }

            public void Oval(int x, int y, int rx, int ry, Color32 color)
            {
                x *= samples;
                y *= samples;
                rx *= samples;
                ry *= samples;
                for (var row = -ry; row <= ry; row++)
                {
                    var fraction = row / (float)ry;
                    var span = Mathf.RoundToInt(rx * Mathf.Sqrt(Mathf.Max(0f, 1f - fraction * fraction)));
                    Fill(x - span, y + row, span * 2 + 1, 1, color);
                }
            }

            public void Line(int x0, int y0, int x1, int y1, Color32 color, int width = 1)
            {
                Stroke(x0*samples, y0*samples, x1*samples, y1*samples, color, width*samples);
            }

            private void Stroke(int x0, int y0, int x1, int y1, Color32 color, int width)
            {
                var steps = Mathf.Max(1, Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)));
                for (var i = 0; i <= steps; i++)
                    Fill(Mathf.RoundToInt(Mathf.Lerp(x0, x1, i / (float)steps)) - width / 2,
                        Mathf.RoundToInt(Mathf.Lerp(y0, y1, i / (float)steps)) - width / 2, width, width, color);
            }

            public void Arc(int x, int y, int rx, int ry, float start, float end, Color32 color, int width = 1)
            {
                x *= samples;
                y *= samples;
                rx *= samples;
                ry *= samples;
                var steps = Mathf.Max(8, Mathf.CeilToInt(Mathf.Max(rx, ry) * (end - start) * Mathf.Deg2Rad));
                var lastX = x + Mathf.RoundToInt(rx * Mathf.Cos(start * Mathf.Deg2Rad));
                var lastY = y + Mathf.RoundToInt(ry * Mathf.Sin(start * Mathf.Deg2Rad));
                for (var i = 1; i <= steps; i++)
                {
                    var angle = Mathf.Lerp(start, end, i / (float)steps) * Mathf.Deg2Rad;
                    var nextX = x + Mathf.RoundToInt(rx * Mathf.Cos(angle));
                    var nextY = y + Mathf.RoundToInt(ry * Mathf.Sin(angle));
                    Stroke(lastX, lastY, nextX, nextY, color, width*samples);
                    lastX = nextX;
                    lastY = nextY;
                }
            }

            public void Wheel(int x, int y, int radius, Color32 rim, Color32 hub, float phase = 0f)
            {
                Disc(x, y, radius, Dark);
                Arc(x, y, radius - 2, radius - 2, 0, 360, rim, 2);
                var inside = Mathf.Max(2, radius - 4);
                for (var spoke = 0; spoke < 6; spoke++)
                {
                    var angle = (spoke * 60 + 15 + phase) * Mathf.Deg2Rad;
                    Line(x, y, x + Mathf.RoundToInt(inside * Mathf.Cos(angle)),
                        y + Mathf.RoundToInt(inside * Mathf.Sin(angle)), rim, radius > 15 ? 3 : 1);
                }
                Disc(x, y, Mathf.Max(2, radius / 4), hub);
            }

            public void Poly(Color32 color, params int[] points)
            {
                if (samples != 1) points = Array.ConvertAll(points, value => value*samples);
                FillSamplePolygon(points, color);
            }

            // 선화는 최종 픽셀보다 촘촘한 좌표를 유지해야 가는 속눈썹과 옷의 바느질이 매끄럽다.
            public void DrawSamplePath(int[] points, int fill, int outline, int width)
            {
                if (fill >= 0) FillSamplePolygon(points, Hex(fill));
                if (outline < 0) return;
                var color = Hex(outline);
                for (var i = 2; i < points.Length; i += 2)
                    Stroke(points[i-2], points[i-1], points[i], points[i+1], color, width);
            }

            private void FillSamplePolygon(int[] points, Color32 color)
            {
                var intersections = new int[points.Length / 2];
                var minY = Height * samples;
                var maxY = 0;
                for (var i = 1; i < points.Length; i += 2)
                {
                    minY = Mathf.Min(minY, points[i]);
                    maxY = Mathf.Max(maxY, points[i]);
                }
                for (var y = Mathf.Max(0, minY); y < Mathf.Min(Height * samples, maxY); y++)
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
                        Fill(intersections[i], y, intersections[i + 1] - intersections[i] + 1, 1, color);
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
