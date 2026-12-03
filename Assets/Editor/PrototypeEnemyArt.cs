using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Enemy(int design, bool boss, int frame = 0)
        {
            var size = boss ? 270 : 120;
            var name = (boss ? "boss_" : "enemy_") + design + (frame == 0 ? "" : $"_frame_{frame}");
            if (CombatMachineAtlas.Available)
                return SaveTexture(name, CombatMachineAtlas.Width(boss), CombatMachineAtlas.Height(boss),
                    CombatMachineAtlas.Scale(boss), () => CombatMachineAtlas.Render(design, boss, frame), true);
            return SaveTexture(name, size, size * 2 / 3, boss ? 74f : 82f, () =>
            {
                var p = new Pixels(size, size * 2 / 3, 3);
                if (!boss) Scout(p, design);
                else if (design == 0) Warden(p, frame);
                else if (design == 1) Leviathan(p, frame);
                else Eclipse(p, frame);
                var colors = p.Resolve();
                var raw = (Color32[])colors.Clone();
                // 비트맵 원화가 없는 사본은 기존 기계 도면의 판금 경계와 상부 반사광을 음영으로 살린다.
                for (var y = 1; y < p.Height - 1; y++)
                for (var x = 1; x < p.Width - 1; x++)
                {
                    var i = y * p.Width + x;
                    var c = raw[i];
                    if (c.a < 32) continue;
                    var top = raw[i + p.Width];
                    var boundary = Mathf.Clamp01((c.r - top.r + c.g - top.g) / 160f);
                    var grain = Mathf.PerlinNoise(x * .16f, y * .22f);
                    var lit = Color32.Lerp(c, new Color32(247, 220, 168, 255),
                        boundary * .37f + Mathf.Max(0, grain - .52f) * .21f);
                    var shade = Mathf.Clamp01(.56f - y / (float)p.Height) * .40f;
                    lit = Color32.Lerp(lit, new Color32(25, 40, 53, 255), shade);
                    lit.a = c.a;
                    colors[i] = lit;
                }
                return colors;
            }, true);
        }

        private static void Scout(Pixels p, int design)
        {
            if (design == 2)
            {
                // 정지 사격 포대의 접힌 받침대와 높게 솟은 압력 탱크.
                p.Poly(Dark, 22,27, 34,38, 35,55, 50,68, 77,70, 92,59, 101,45, 99,22, 84,14, 48,13);
                p.Oval(66,47,27,20,Brass);
                p.Oval(65,49,23,14,Hex(0x98815c));
                p.Poly(Iron, 38,42, 52,58, 58,60, 50,42);
                p.Rect(52,40,37,5,Dark);
                p.Poly(Iron, 29,33, 88,37, 94,27, 82,18, 46,18);
                p.Wheel(64,32,13,Brass,Glint);
                p.Rect(11,33,35,9,Dark);
                p.Rect(12,36,32,4,Brass);
                p.Rect(8,33,8,10,Iron);
                p.Rect(8,35,3,6,Hex(0xffc880));
                p.Line(47,20,37,10,Brass,4);
                p.Line(84,20,96,12,Brass,4);
                p.Rect(31,9,13,3,Iron);
                p.Rect(91,10,12,3,Iron);
                p.Rect(63,64,12,4,Gold);
            }
            else
            {
                var metal = design == 1 ? Hex(0x8f7a92) : Hex(0xc08056);
                p.Poly(Dark, 15,40, 41,50, 53,65, 77,70, 74,55, 97,56, 112,49, 103,40, 113,29, 99,24, 75,27, 78,12, 54,15, 39,32);
                p.Poly(metal, 40,46, 55,62, 71,65, 64,52);
                p.Poly(metal, 41,34, 59,19, 72,17, 65,29);
                p.Poly(Iron, 17,40, 43,49, 76,52, 98,48, 104,41, 96,32, 66,28, 41,32);
                p.Poly(metal, 26,41, 47,48, 74,50, 88,47, 71,43, 47,42);
                p.Arc(67,40,15,11,0,360,Brass,2);
                p.Oval(63,41,7,6,Hex(0xe38c63));
                p.Oval(61,42,3,3,Glint);
                p.Rect(9,38,32,4,Brass);
                p.Rect(91,36,13,8,Dark);
                p.Rect(95,38,10,4,Gold);
            }
        }

        private static void Warden(Pixels p, int frame)
        {
            var red = Hex(0x9c5147);
            var steel = Hex(0x567179);
            var angle = frame * Mathf.PI / 3f;
            var crankX = Mathf.RoundToInt(5 * Mathf.Cos(angle));
            var crankY = Mathf.RoundToInt(5 * Mathf.Sin(angle));
            // 부양 추진기가 차체를 받치고, 연결봉은 차륜의 편심핀을 따라 회전한다.
            foreach (var x in new[] {90,192})
            {
                var jet = 13 + Mathf.RoundToInt(3 * Mathf.Cos(angle + x));
                p.Poly(Hex(0x487c86), x-9,47, x+9,47, x+6,36, x,34-jet, x-7,36);
                p.Poly(Hex(0xa2d8ca), x-5,42, x+5,42, x,33-jet/2);
                p.Rect(x-12,42,24,9,Iron);
                p.Rect(x-10,42,20,3,Brass);
            }
            // 공중 기관차의 앞쪽은 배장기, 중간은 보일러와 연결봉, 뒤쪽은 운전실이다.
            p.Poly(Dark, 15,64, 38,89, 56,98, 111,102, 147,112, 213,116, 242,101, 253,78, 239,58, 203,49, 154,44, 66,43, 32,52);
            p.Poly(Iron, 29,62, 55,82, 97,89, 194,98, 236,91, 244,77, 226,62, 189,54, 80,49, 49,54);
            p.Poly(steel, 43,72, 77,88, 188,100, 227,92, 205,83, 86,69);
            p.Oval(119,94,66,26,Dark);
            p.Rect(80,73,91,43,Dark);
            p.Rect(83,79,84,34,red);
            p.Poly(Hex(0xca8057), 82,100, 91,112, 164,112, 166,104, 144,102);
            for (var x = 92; x < 165; x += 23)
            {
                p.Rect(x,77,5,37,Brass);
                p.Rect(x,103,2,10,Gold);
                p.Disc(x+2,82,2,Copper);
            }
            p.Oval(77,95,19,24,Dark);
            p.Oval(77,95,16,20,Brass);
            p.Oval(74,95,11,16,Iron);
            p.Oval(72,96,6,10,Hex(0xe49b55));
            p.Oval(71,97,3,7,Glint);
            p.Poly(Dark, 62,110, 71,136, 66,142, 67,149, 92,149, 96,143, 87,136, 85,112);
            p.Poly(Copper, 72,113, 77,137, 85,137, 80,113);
            p.Rect(68,141,25,5,Brass);
            p.Rect(73,118,13,3,Gold);
            p.Oval(130,117,12,10,Brass);
            p.Rect(122,116,16,11,Brass);
            p.Rect(121,122,17,3,Gold);
            p.Poly(Dark, 158,82, 166,132, 183,142, 218,138, 231,127, 234,88);
            p.Poly(red, 165,86, 172,128, 188,134, 217,130, 225,121, 227,92);
            p.Poly(Dark, 171,125, 180,130, 190,132, 187,111, 170,109);
            p.Poly(Dark, 194,132, 211,130, 217,126, 218,112, 192,111);
            p.Poly(steel, 175,123, 186,128, 183,115, 173,114);
            p.Poly(steel, 197,128, 211,126, 213,116, 195,115);
            p.Line(159,132,186,144,Brass,5);
            p.Line(186,144,227,138,Brass,5);
            p.Line(168,99,226,100,Brass,2);
            p.Rect(42,67,182,8,Dark);
            p.Line(47,74,221,81,Brass,3);
            for (var i = 0; i < 4; i++) p.Wheel(75 + i*39,58+i,16,Brass,Gold,frame*10f);
            p.Line(75+crankX,58+crankY,192+crankX,61+crankY,Copper,5);
            for (var i = 0; i < 4; i++) p.Disc(75+i*39+crankX,58+i+crankY,3,Light);
            p.Poly(Dark, 12,51, 43,72, 53,72, 44,49, 25,42);
            for (var i = 0; i < 4; i++) p.Line(16+i*7,50,39+i*4,66,Brass,2);
            p.Line(22,47,45,51,Gold,2);
            p.Rect(24,85,33,6,Iron);
            p.Rect(25,89,28,2,Brass);
        }

        private static void Leviathan(Pixels p, int frame)
        {
            var deep = Hex(0x365966);
            var sea = Hex(0x538c91);
            var sway = Mathf.RoundToInt(13 * Mathf.Sin(frame * Mathf.PI / 3f));
            var fin = Mathf.RoundToInt(5 * Mathf.Sin((frame + 1) * Mathf.PI / 3f));
            // 동제 잉어의 꼬리, 등지느러미, 겹비늘을 앞쪽으로 포개어 그린다.
            p.Poly(Dark, 193,91, 212,103, 239,133+sway, 259,139+sway, 251,110+sway, 232,93+sway/2, 253,77+sway, 261,58+sway, 240,60+sway, 205,79);
            p.Poly(Brass, 210,95, 239,123+sway, 253,132+sway, 246,112+sway, 226,92+sway/2, 245,78+sway, 254,62+sway, 236,68+sway);
            p.Line(226,98+sway/2,249,125+sway,Copper,3);
            p.Line(224,89+sway/2,248,69+sway,Copper,3);
            p.Poly(Dark, 65,112, 85,141, 111,156, 110,141, 135,152, 132,137, 154,143, 149,122, 170,123, 166,108);
            p.Poly(sea, 75,114, 94,139, 106,146, 103,132, 129,144, 124,128, 146,136, 140,116);
            p.Poly(Dark, 25,91, 35,108, 64,125, 105,130, 148,125, 188,109, 219,99, 220,82, 182,77, 152,63, 96,50, 62,57, 32,71);
            p.Poly(deep, 31,92, 42,108, 71,120, 104,125, 147,119, 182,105, 213,97, 210,86, 182,83, 150,69, 98,57, 65,62, 39,75);
            for (var i = 4; i >= 0; i--)
            {
                var x = 78 + i * 23;
                var y = 86 + i / 2;
                var h = 36 - i * 5;
                p.Poly(Dark, x-12,y+h-3, x+14,y+h, x+26,y+9, x+24,y-6, x+11,y-h, x-9,y-h+5, x-3,y-2);
                p.Poly(i%2==0 ? Brass : Copper, x-7,y+h-4, x+11,y+h-3, x+22,y+8, x+20,y-4, x+9,y-h+4, x-4,y-h+7, x+2,y);
                p.Poly(sea, x-3,y+h-8, x+9,y+h-7, x+18,y+6, x+11,y+1, x+4,y+5);
                p.Disc(x+11,y-5,2,Glint);
            }
            p.Poly(Dark, 24,89, 31,107, 55,119, 76,121, 94,104, 84,78, 62,60, 37,69, 21,79, 38,81);
            p.Poly(Brass, 29,93, 36,105, 58,115, 74,116, 88,104, 78,88, 59,73, 38,76, 48,83, 33,85);
            p.Poly(sea, 37,99, 51,109, 68,113, 76,109, 64,103);
            p.Oval(47,97,8,7,Dark);
            p.Oval(47,97,5,4,Hex(0xffa45b));
            p.Disc(46,98,2,Glint);
            p.Poly(Dark, 79,77, 112,75, 113,61, 95+fin,41, 67+fin,24-fin, 68+fin,43);
            p.Poly(sea, 82,73, 105,72, 106,62, 92+fin,47, 73+fin,32-fin, 77+fin,48);
            p.Line(81+fin,45,98,66,Gold,2);
            p.Line(34,79,17,68,Gold,2);
            p.Line(17,68,11,77,Brass,2);
            p.Line(39,74,27,57,Brass,2);
        }

        private static void Eclipse(Pixels p, int frame)
        {
            var plum = Hex(0x634e6c);
            var glow = Hex(0xf2ac80);
            var elliptic = 20 + Mathf.RoundToInt(20 * Mathf.Cos(frame * Mathf.PI / 3f));
            // 천문 관측기의 동심 고리와 상하 대칭의 장축을 남긴다.
            p.Arc(145,90,82,64,0,360,Dark,11);
            p.Arc(145,90,82,64,0,360,Brass,3);
            p.Arc(145,90,66,53,0,360,Iron,5);
            p.Arc(145,90,66,53,0,360,Gold);
            p.Arc(145,90,elliptic+2,58,0,360,Brass,3);
            for (var i = 0; i < 24; i++)
            {
                var a = (i * 15 + frame * 7.5f) * Mathf.Deg2Rad;
                var x = 145 + Mathf.RoundToInt(80 * Mathf.Cos(a));
                var y = 90 + Mathf.RoundToInt(62 * Mathf.Sin(a));
                p.Line(x,y,x-Mathf.RoundToInt(7*Mathf.Cos(a)),y-Mathf.RoundToInt(6*Mathf.Sin(a)),Brass,i%3 == 0 ? 3 : 1);
            }
            for (var side = -1; side <= 1; side += 2)
            {
                int Axis(int d) => 90 + side * d;
                p.Poly(Dark, 113,Axis(17), 129,Axis(52), 145,Axis(85), 157,Axis(71), 165,Axis(48), 197,Axis(36), 176,Axis(27), 169,Axis(10));
                p.Poly(plum, 122,Axis(24), 136,Axis(52), 146,Axis(75), 153,Axis(65), 159,Axis(44), 180,Axis(36), 161,Axis(25));
                p.Line(146,Axis(71),146,Axis(40),Gold,3);
                p.Poly(Brass, 126,Axis(46), 149,Axis(52), 169,Axis(47), 163,Axis(42), 143,Axis(46));
            }
            p.Poly(Dark, 19,90, 68,102, 100,112, 172,115, 239,100, 254,90, 235,81, 165,65, 107,67, 67,81);
            p.Poly(plum, 32,90, 86,101, 117,108, 177,108, 237,94, 244,90, 222,85, 165,72, 107,73, 74,83);
            p.Line(34,90,111,98,Gold,3);
            p.Line(46,88,108,84,Copper,3);
            p.Line(178,97,235,92,Brass,4);
            p.Wheel(143,90,35,Brass,Gold,frame*10f);
            p.Oval(143,90,23,23,plum);
            p.Arc(143,90,20,20,0,360,Gold,2);
            p.Poly(glow, 129,90, 143,106, 157,90, 143,75);
            p.Poly(Glint, 136,91, 144,99, 149,90, 142,84);
            p.Disc(69,91,4,Glint);
        }
    }
}
