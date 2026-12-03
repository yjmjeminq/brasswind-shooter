using System.IO;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private static readonly string[] LandscapeFiles = { "HanRiver", "Busan", "Foundry" };

        private static Color32[] Landscape(int stage, int width, int height)
        {
            var path = CombatPainting.Folder + LandscapeFiles[stage] + ".png";
            if (!File.Exists(path)) return DrawIndustrialLandscape(stage, width, height);
            var art = new CombatPainting(path);
            // 두 끝을 같은 장면으로 이으면서 원화의 건물과 산이 가로로 늘어나지 않게 한다.
            var span = art.Width * .90f;
            var overlap = art.Width - span;
            var sampleHeight = Mathf.Min(art.Height, span * height / width);
            var top = (art.Height - sampleHeight) * .58f;
            var result = new Color32[width * height];
            var fog = Hex(stage == 0 ? 0x91a9ab : stage == 1 ? 0x466678 : 0x72656b);
            for (var y = 0; y < height; y++)
            {
                var sy = top + (y + .5f) * sampleHeight / height - .5f;
                for (var x = 0; x < width; x++)
                {
                    var sx = overlap + x * span / (width - 1f);
                    var c = art.Sample(sx, sy);
                    if (sx >= span)
                    {
                        var t = Mathf.SmoothStep(0, 1, (sx - span) / overlap);
                        c = Color32.Lerp(c, art.Sample(sx - span, sy), t);
                    }
                    // 밝은 창문을 적탄과 구분하도록 원경의 명암을 살짝 눌러 대기 원근을 만든다.
                    c = Color32.Lerp(c, fog, stage == 0 ? .12f : .10f);
                    c.a = 255;
                    result[(height - 1 - y) * width + x] = c;
                }
            }
            return result;
        }

    }
}
