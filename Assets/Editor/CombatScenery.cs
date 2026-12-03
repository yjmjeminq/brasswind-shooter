using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private static Sprite AtmosphericBand(int stage, string name)
        {
            const int width = 896, height = 504;
            return SaveTexture(name, width, height, 100f, () =>
            {
                var result = new Color32[width * height];
                var tint = Hex(stage == 0 ? 0xbbd9d6 : stage == 1 ? 0x82c7cb : 0xe4aa81);
                for (var x = 0; x < width; x++)
                {
                    var angle = 2f * Mathf.PI * x / (width - 1f);
                    var wave = Mathf.Sin(angle * 2f + stage);
                    var bend = Mathf.Cos(angle * 3f - stage);
                    for (var y = 0; y < height; y++)
                    {
                        // 주기적인 노이즈 좌표라서 안개가 두 타일의 접점에서도 이어진다.
                        var level = y / (height - 1f);
                        var low = (level - .185f - .028f * wave) / .15f;
                        var high = (level - .69f - .055f * bend) / .09f;
                        var ribbon = Mathf.Exp(-low * low * 1.8f) + .35f * Mathf.Exp(-high * high * 2.1f);
                        var noise = Mathf.PerlinNoise(11f + Mathf.Cos(angle) * 2.3f + level * 3.8f,
                            23f + Mathf.Sin(angle) * 2.3f + level * 8.5f + stage * 4.7f);
                        var puff = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.27f, .80f, noise));
                        var color = tint;
                        color.a = (byte)Mathf.Clamp(Mathf.RoundToInt((stage == 2 ? 68 : 51) * ribbon * puff), 0, 80);
                        result[y * width + x] = color;
                    }
                }
                return result;
            }, true);
        }

        private static Sprite CloseScenery(int stage, string name)
        {
            return Save(name, 1024, 576, 100f, p =>
            {
                var dark = Hex(stage == 0 ? 0x192d3a : stage == 1 ? 0x152b38 : 0x271e29);
                var body = Hex(stage == 0 ? 0x334a50 : stage == 1 ? 0x29444d : 0x503939);
                var edge = Hex(stage == 0 ? 0x698282 : stage == 1 ? 0x607f80 : 0x956c58);
                var lit = Hex(stage == 2 ? 0xe9a168 : 0xc79d72);
                // 가까운 구조물은 화면 아래에 모아 항로와 적탄의 실루엣을 확보한다.
                if (stage == 0)
                {
                    p.Rect(0, 0, 1024, 24, dark);
                    p.Rect(0, 22, 1024, 5, body);
                    p.Rect(0, 56, 1024, 7, dark);
                    p.Rect(0, 62, 1024, 2, edge);
                    for (var x = 0; x < 1024; x += 64)
                    {
                        p.Line(x-2, 24, x+32, 58, body, 5);
                        p.Line(x+32, 58, x+66, 23, body, 5);
                        p.Line(x, 26, x+31, 57, edge);
                        p.Disc(x+32, 59, 2, lit);
                        p.Rect(x+3, 65, 15, 2, body);
                    }
                    for (var x = 160; x < 1024; x += 512)
                    {
                        p.Rect(x, 62, 4, 41, dark);
                        p.Rect(x-3, 92, 10, 20, body);
                        p.Rect(x-2, 108, 8, 2, edge);
                        p.Disc(x+2, 102, 2, lit);
                    }
                }
                else if (stage == 1)
                {
                    p.Rect(0, 0, 1024, 24, dark);
                    p.Rect(0, 22, 1024, 5, body);
                    p.Rect(0, 27, 1024, 2, edge);
                    for (var x = 0; x < 1024; x += 128)
                    {
                        p.Rect(x + 12, 14, 4, 8, body);
                        p.Rect(x + 15, 27, 3, 5, lit);
                    }
                    for (var x = 66; x < 1024; x += 512)
                    {
                        p.Poly(body, x,28, x+13,57, x+30,59, x+40,28);
                        p.Oval(x+20, 58, 12, 5, edge);
                        p.Line(x+15, 57, x+86, 37, body, 3);
                        p.Line(x+86, 37, x+142, 49, body, 3);
                        p.Rect(x+139, 27, 7, 23, dark);
                        for (var link = 0; link < 6; link++)
                            p.Line(x+27+link*9, 52-link*2, x+29+link*9, 53-link*2, edge);
                    }
                }
                else
                {
                    p.Rect(0, 0, 1024, 36, dark);
                    p.Rect(0, 31, 1024, 14, body);
                    p.Rect(0, 41, 1024, 3, edge);
                    p.Rect(0, 46, 1024, 7, dark);
                    p.Rect(0, 52, 1024, 1, lit);
                    for (var x = 0; x < 1024; x += 128)
                    {
                        p.Rect(x+42, 29, 7, 26, dark);
                        p.Rect(x+43, 52, 4, 2, edge);
                        p.Rect(x+51, 21, 52, 4, body);
                    }
                    for (var x = 151; x < 1024; x += 512)
                    {
                        p.Rect(x-3, 48, 6, 22, body);
                        p.Arc(x, 74, 15, 10, 0, 360, dark, 3);
                        p.Arc(x, 74, 14, 9, 22, 154, edge, 2);
                        p.Line(x-13, 74, x+13, 74, body, 2);
                        p.Disc(x, 74, 3, lit);
                    }
                }
            }, smooth: true, samples: 2);
        }
    }
}
