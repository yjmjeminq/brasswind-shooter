using System.IO;
using UnityEngine;

namespace Brasswind.Editor
{
    internal sealed class CombatPainting
    {
        public const string Folder = "Assets/Editor/CombatMasters/";
        public readonly int Width;
        public readonly int Height;
        private readonly Color32[] pixels;

        public CombatPainting(string path)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            try
            {
                if (!texture.LoadImage(File.ReadAllBytes(path))) throw new InvalidDataException(path);
                Width = texture.width;
                Height = texture.height;
                pixels = texture.GetPixels32();
            }
            finally { Object.DestroyImmediate(texture); }
        }

        private Color32 Pixel(int x, int y) => pixels[(Height - 1 - y) * Width + x];

        public RectInt VisibleRegion(RectInt cell)
        {
            var left = cell.xMax;
            var top = cell.yMax;
            var right = cell.xMin;
            var bottom = cell.yMin;
            for (var y = cell.yMin; y < cell.yMax; y++)
            for (var x = cell.xMin; x < cell.xMax; x++)
            {
                if (Pixel(x, y).a < 85) continue;
                left = Mathf.Min(left, x); top = Mathf.Min(top, y);
                right = Mathf.Max(right, x); bottom = Mathf.Max(bottom, y);
            }
            if (right <= left || bottom <= top) throw new InvalidDataException("기계 원화 칸에 그림이 없습니다.");
            left = Mathf.Max(cell.xMin, left - 2); top = Mathf.Max(cell.yMin, top - 2);
            right = Mathf.Min(cell.xMax, right + 3); bottom = Mathf.Min(cell.yMax, bottom + 3);
            return new RectInt(left, top, right - left, bottom - top);
        }

        public Color32 Sample(float x, float y, bool cutout = false)
        {
            x = Mathf.Clamp(x, 0, Width - 1);
            y = Mathf.Clamp(y, 0, Height - 1);
            var x0 = (int)x;
            var y0 = (int)y;
            var x1 = Mathf.Min(x0 + 1, Width - 1);
            var y1 = Mathf.Min(y0 + 1, Height - 1);
            var a = Pixel(x0, y0); var b = Pixel(x1, y0);
            var c = Pixel(x0, y1); var d = Pixel(x1, y1);
            var fx = x - x0; var fy = y - y0;
            if (!cutout)
                return Color32.Lerp(Color32.Lerp(a, b, fx), Color32.Lerp(c, d, fx), fy);

            // 투명 픽셀의 배경색이 작은 스프라이트의 외곽에 묻어나지 않게 알파 가중치로 축소한다.
            var wa = a.a * (1f - fx) * (1f - fy); var wb = b.a * fx * (1f - fy);
            var wc = c.a * (1f - fx) * fy; var wd = d.a * fx * fy;
            var alpha = wa + wb + wc + wd;
            if (alpha < 6f) return default;
            return new Color32(
                (byte)Mathf.RoundToInt((a.r * wa + b.r * wb + c.r * wc + d.r * wd) / alpha),
                (byte)Mathf.RoundToInt((a.g * wa + b.g * wb + c.g * wc + d.g * wd) / alpha),
                (byte)Mathf.RoundToInt((a.b * wa + b.b * wb + c.b * wc + d.b * wd) / alpha),
                (byte)Mathf.Clamp(Mathf.RoundToInt((alpha - 3f) * 255f / 249f), 0, 255));
        }
    }
}
