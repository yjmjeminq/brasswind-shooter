using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        // 원화 좌표는 좌상단 원점이다. 작은 비행 인물과 큰 초상화가 같은 얼굴 선화를 쓴다.
        private sealed class PilotInk
        {
            private readonly Pixels pixels;
            private readonly Matrix4x4 matrix;
            private readonly float strokeScale;
            public const int Edge = 0x192735;

            public PilotInk(Pixels pixels, float scale)
                : this(pixels, Matrix4x4.Scale(new Vector3(scale, scale, 1)), scale) { }

            private PilotInk(Pixels pixels, Matrix4x4 matrix, float strokeScale)
            {
                this.pixels = pixels;
                this.matrix = matrix;
                this.strokeScale = strokeScale;
            }

            public PilotInk At(float x, float y, float sx = 1f, float sy = 1f, float angle = 0f)
            {
                var local = Matrix4x4.TRS(new Vector3(x, y), Quaternion.Euler(0, 0, angle), new Vector3(sx, sy, 1));
                return new PilotInk(pixels, matrix * local, strokeScale * Mathf.Sqrt(Mathf.Abs(sx * sy)));
            }

            public void Shape(int fill, string path, int outline = -1, float weight = 1.2f)
                => Paint(ReadPath(path), fill, outline, weight);

            public void Line(int color, float weight, string path)
                => Paint(ReadPath(path), -1, color, weight);

            public void Wash(float x, float y, float rx, float ry, int color, float strength)
            {
                var center = matrix.MultiplyPoint3x4(new Vector3(x, y));
                var axisX = matrix.MultiplyVector(Vector3.right * rx);
                var axisY = matrix.MultiplyVector(Vector3.up * ry);
                pixels.Wash(new Vector2(center.x, pixels.Height - 1 - center.y),
                    new Vector2(axisX.x, -axisX.y), new Vector2(axisY.x, -axisY.y), Hex(color), strength);
            }

            public void Oval(float x, float y, float rx, float ry, int fill, int outline = -1, float weight = 1.2f)
            {
                var points = new List<Vector2>(41);
                for (var i = 0; i <= 40; i++)
                {
                    var angle = i * (Mathf.PI / 20f);
                    points.Add(new Vector2(x + rx * Mathf.Cos(angle), y + ry * Mathf.Sin(angle)));
                }
                Paint(points, fill, outline, weight);
            }

            private List<Vector2> ReadPath(string path)
            {
                var words = path.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                var at = 0;
                Vector2 Next() => new(float.Parse(words[at++], CultureInfo.InvariantCulture),
                    float.Parse(words[at++], CultureInfo.InvariantCulture));
                var points = new List<Vector2>();
                var last = Vector2.zero;
                while (at < words.Length)
                {
                    var command = words[at++];
                    if (command == "M" || command == "L") points.Add(last = Next());
                    else if (command == "Z") points.Add(last = points[0]);
                    else
                    {
                        if (command != "Q" && command != "C") throw new FormatException("원화 곡선 명령 오류 " + command);
                        var a = Next();
                        var b = Next();
                        var end = command == "C" ? Next() : b;
                        var distance = Vector2.Distance(last, a) + Vector2.Distance(a, b) + Vector2.Distance(b, end);
                        var count = Mathf.Clamp(Mathf.CeilToInt(distance * strokeScale / 4f), 3, 70);
                        for (var i = 1; i <= count; i++)
                        {
                            var t = i / (float)count;
                            var u = 1f - t;
                            points.Add(command == "C" ? u*u*u*last + 3f*u*u*t*a + 3f*u*t*t*b + t*t*t*end
                                : u*u*last + 2f*u*t*a + t*t*b);
                        }
                        last = end;
                    }
                }
                return points;
            }

            private void Paint(List<Vector2> points, int fill, int outline, float weight)
            {
                var xy = new int[points.Count * 2];
                for (var i = 0; i < points.Count; i++)
                {
                    var position = matrix.MultiplyPoint3x4(points[i]);
                    xy[i*2] = Mathf.RoundToInt(position.x);
                    xy[i*2+1] = pixels.Height - 1 - Mathf.RoundToInt(position.y);
                }
                if (fill >= 0) pixels.Poly(Hex(fill), xy);
                if (outline < 0) return;
                var width = Mathf.Max(1, Mathf.RoundToInt(weight * strokeScale));
                var color = Hex(outline);
                for (var i = 2; i < xy.Length; i += 2)
                    pixels.Line(xy[i-2], xy[i-1], xy[i], xy[i+1], color, width);
            }
        }
    }
}
