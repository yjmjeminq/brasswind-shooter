using UnityEngine;

namespace Brasswind
{
    internal enum Mark { Power, Bomb, Spark, Lance, Petal, Ring }

    internal static class ArcadeArt
    {
        private static readonly Sprite[] sprites = new Sprite[6];
        private static readonly string[] powerGlyph = { "11110", "11001", "11001", "11110", "11000", "11000", "11000" };
        private static readonly string[] bombGlyph = { "11110", "11001", "11001", "11110", "11001", "11001", "11110" };

        public static Sprite Get(Mark mark)
        {
            var index = (int)mark;
            if (sprites[index] != null) return sprites[index];
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
                pixels[y * size + x] = Pixel(mark, (x + .5f - 32) / 32, (y + .5f - 32) / 32);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            sprites[index] = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f, 64, 0, SpriteMeshType.FullRect);
            sprites[index].name = "Brasswind " + mark;
            return sprites[index];
        }

        private static Color Pixel(Mark mark, float x, float y)
        {
            var ax = Mathf.Abs(x);
            var ay = Mathf.Abs(y);
            if (mark == Mark.Power || mark == Mark.Bomb)
            {
                // 팔각 동판에 법랑 테두리와 글자를 새겨 적탄과 구별한다.
                var edge = Mathf.Max(Mathf.Max(ax, ay), (ax + ay) * .72f);
                if (edge > .94f) return Color.clear;
                var rim = mark == Mark.Power ? new Color(.40f, 1f, .82f) : new Color(1f, .71f, .24f);
                if (edge > .86f) return new Color(.07f, .10f, .14f);
                if (edge > .72f) return Color.Lerp(rim, Color.white, Mathf.Clamp01((y-x)*.42f));
                var col = Mathf.FloorToInt((x+.40f)/.16f);
                var row = Mathf.FloorToInt((.56f-y)/.16f);
                var glyph = mark == Mark.Power ? powerGlyph : bombGlyph;
                if (col >= 0 && col < 5 && row >= 0 && row < 7 && glyph[row][col]=='1') return Color.white;
                return Color.Lerp(new Color(.035f,.065f,.10f), rim, .15f + .07f*y);
            }

            var radius = Mathf.Sqrt(x*x+y*y);
            float light;
            switch (mark)
            {
                case Mark.Spark:
                    var angle = Mathf.Atan2(y,x);
                    var ray = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle*3f)), 16f);
                    light = Mathf.Clamp01(1f-radius/(.13f+.83f*ray));
                    break;
                case Mark.Ring:
                    light = Mathf.Clamp01(1f - Mathf.Abs(radius-.77f)/.075f);
                    break;
                case Mark.Lance:
                    light = Mathf.Clamp01(1f-ay/Mathf.Max(.001f, (1f-ax)*(.47f+.22f*x)));
                    break;
                default:
                    light = Mathf.Clamp01(1f-radius/.85f);
                    break;
            }
            return new Color(1f, .75f+.25f*light, .52f+.48f*light, Mathf.Min(1f,light*2.3f));
        }
    }
}
