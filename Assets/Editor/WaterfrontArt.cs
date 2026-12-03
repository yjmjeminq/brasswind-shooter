using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private static void RailBridge(Pixels p)
        {
            var steel = Hex(0x334f5a);
            var shadow = Hex(0x233e4a);
            var light = Hex(0x81938b);
            var stone = Hex(0x697e7c);
            // 경간 사이로 한강 수면이 보이고, 먼 교량의 상현재가 복선 철도를 받친다.
            p.Rect(0, 52, 1536, 6, shadow);
            p.Rect(0, 57, 1536, 2, light);
            for (var pier = 0; pier <= 1536; pier += 256)
            {
                p.Poly(stone, pier-12,13, pier-8,49, pier+9,49, pier+15,13);
                p.Rect(pier-11, 46, 24, 7, steel);
                p.Line(pier-10, 20, pier-6, 43, light);
                var previousY = 61;
                for (var step = 1; step <= 16; step++)
                {
                    var x = pier + step * 16;
                    var top = 61 + Mathf.RoundToInt(66f * Mathf.Sin(Mathf.PI * step / 16));
                    p.Line(x-16, previousY, x, top, steel, 4);
                    p.Line(x-16, previousY+2, x, top+2, light);
                    if (step < 16)
                    {
                        p.Line(x, 58, x, top-2, steel, 2);
                        p.Line(x-16, 60, x, top-3, steel);
                    }
                    previousY = top;
                }
            }
            MetroTrain(p);
            p.Rect(1134, 58, 90, 27, steel);
            for (var x = 1142; x < 1217; x += 13) p.Rect(x, 68, 6, 10, light);
            TiledRoof(p, 1179, 84, 54, shadow, light);
        }

        private static void CargoHarbor(Pixels p)
        {
            var steel = Hex(0x344957);
            var dark = Hex(0x243947);
            var metal = Hex(0x8e7568);
            var lamp = Hex(0xd3b48a);
            var paints = new[] { Hex(0x53787c), Hex(0x996e5e), Hex(0x697b79), Hex(0x84685f) };
            p.Rect(0, 58, 397, 15, dark);
            p.Rect(0, 71, 396, 3, metal);
            p.Rect(1240, 64, 296, 11, dark);
            p.Rect(1240, 74, 296, 2, metal);
            Crane(p, 85, 74, 88, steel, metal, lamp);
            Crane(p, 255, 74, 71, steel, metal, lamp);
            Crane(p, 1324, 76, -61, steel, metal, lamp);
            // 3/4로 보이는 흘수선·선교·컨테이너를 하나의 긴 선체에 싣는다.
            const int origin = 430, deck = 67;
            p.Poly(dark, origin,72, origin+54,68, origin+410,68, origin+433,79,
                origin+424,57, origin+397,44, origin+57,44, origin+19,54);
            p.Poly(Hex(0x815c53), origin+35,52, origin+419,55, origin+397,44, origin+57,44);
            p.Line(origin+17,69,origin+418,69,metal,2);
            p.Rect(origin+56, deck+1, 41, 34, Hex(0x8c9890));
            p.Rect(origin+50, deck+28, 54, 12, steel);
            p.Rect(origin+53, deck+30, 49, 2, lamp);
            for (var i = 0; i < 7; i++) p.Rect(origin+57+i*6, deck+34, 4, 2, Hex(0x93aca7));
            p.Line(origin+78, deck+40, origin+78, deck+58, steel, 2);
            p.Line(origin+72, deck+47, origin+86, deck+47, metal);
            for (var col = 0; col < 9; col++)
            {
                var tiers = col == 0 || col >= 7 ? 2 : col % 4 == 2 ? 4 : 3;
                for (var tier = 0; tier < tiers; tier++)
                {
                    var x = origin + 112 + col * 31;
                    var y = deck + 4 + tier * 9;
                    var tone = paints[(col*7+tier*5) % paints.Length];
                    p.Rect(x, y, 29, 8, tone);
                    p.Line(x, y+7, x+28, y+7, Color32.Lerp(tone, lamp, .36f));
                    for (var rib = 4; rib <= 25; rib += 5)
                        p.Line(x+rib, y+1, x+rib, y+6, Color32.Lerp(tone, dark, .35f));
                }
            }
            for (var x = 33; x < 350; x += 65) p.Rect(x, 66, 5, 2, lamp);
        }

        private static void FurnaceHall(Pixels p)
        {
            var iron = Hex(0x463b46);
            var steel = Hex(0x64505a);
            var rim = Hex(0x9e776b);
            var glow = Hex(0xf2a363);
            // 높은 아치의 양쪽 끝을 교각과 바닥에 연결해 하나의 긴 주조동으로 읽히게 한다.
            for (var x = -276; x < 1536; x += 512)
            {
                p.Rect(x, 20, 18, 208, iron);
                p.Rect(x+4, 23, 3, 201, steel);
                p.Poly(iron,x-9,21,x-2,52,x+19,52,x+30,21);
                p.Line(x+8,218,x+67,294,iron,11);
                p.Line(x+67,294,x+149,322,iron,10);
                p.Line(x+149,322,x+270,332,steel,7);
                p.Line(x+270,332,x+380,319,steel,7);
                p.Line(x+380,319,x+452,289,iron,10);
                p.Line(x+452,289,x+518,218,iron,10);
                p.Line(x+68,299,x+150,327,rim);
                p.Line(x+151,327,x+268,336,rim);
                for (var y = 73; y < 210; y += 25) p.Rect(x-3,y,24,3,steel);
            }
            for (var unit = 0; unit < 2; unit++)
            {
                var x = unit == 0 ? 500 : 1146;
                var size = unit == 0 ? 1f : .83f;
                var radius = Mathf.RoundToInt(44 * size);
                p.Poly(iron,x-57,44,x-51,115,x-32,158,x+29,158,x+50,116,x+59,44);
                p.Rect(x-30,151,60,15,steel);
                p.Rect(x-23,165,45,15,iron);
                p.Rect(x-15,179,31,27,steel);
                p.Rect(x-17,205,35,6,rim);
                p.Oval(x,83,radius,radius-9,steel);
                p.Oval(x,81,radius-7,radius-13,iron);
                p.Oval(x,80,radius-12,radius-16,Hex(0xbc6746));
                p.Oval(x,81,radius-15,radius-20,glow);
                for (var bar = -2; bar <= 2; bar++)
                    p.Line(x+bar*8,65,x+bar*8,97,iron,2);
                for (var y = 118; y < 148; y += 9) p.Line(x-36,y,x+34,y,steel,2);
                p.Line(x+17,53,x+71,30,Hex(0xcf7d4e),4);
                p.Line(x+71,30,x+148,30,glow,2);
            }
            p.Rect(0, 17, 1536, 4, iron);
            for (var x = 15; x < 1536; x += 61)
            {
                p.Rect(x,21,2,8,steel);
                p.Line(x,28,x+60,28,steel);
            }
        }
    }
}
