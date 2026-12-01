using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Portrait(int pilot, int damage)
        {
            return Save($"pilot_{pilot}_portrait_{damage}", 192, 228, 100f, p =>
            {
                var yun = pilot == 0;
                var ink = Hex(0x172631);
                var skin = yun ? Hex(0xdfab87) : Hex(0xc5896d);
                var blush = yun ? Hex(0xc88874) : Hex(0xab6a5e);
                var shadow = yun ? Hex(0xab7167) : Hex(0x89574e);
                var sun = yun ? Hex(0xf0c59b) : Hex(0xdba182);
                var cloth = yun ? Hex(0x37676a) : Hex(0x904d43);
                var trim = yun ? Hex(0x82c6b0) : Hex(0xe6a163);
                var hair = yun ? Hex(0x2a3640) : Hex(0x45323d);
                var hairLight = yun ? Hex(0x4b5960) : Hex(0x714c54);

                // 원형 항공 계기판 안에 얼굴을 배치하고, 바깥 여백은 투명하게 둔다.
                p.Oval(96,115,88,90,Hex(0x243c49));
                p.Arc(96,115,86,88,12,355,Hex(0x466369));
                p.Arc(96,115,79,81,40,160,Hex(0x48636a));
                for (var tick = 0; tick < 36; tick++)
                {
                    var a = tick * 10 * Mathf.Deg2Rad;
                    var length = tick % 3 == 0 ? 7 : 3;
                    p.Line(96 + Mathf.RoundToInt(84 * Mathf.Cos(a)), 115 + Mathf.RoundToInt(86 * Mathf.Sin(a)),
                        96 + Mathf.RoundToInt((84 - length) * Mathf.Cos(a)), 115 + Mathf.RoundToInt((86 - length) * Mathf.Sin(a)), Hex(0x597073));
                }

                if (yun)
                {
                    p.Oval(95,145,47,57,ink);
                    p.Poly(hair, 49,150, 59,181, 76,191, 99,180, 102,110, 88,81, 65,72, 70,89, 47,80, 55,96, 43,92);
                    p.Poly(hairLight, 50,132, 63,157, 63,108, 53,90, 56,106, 48,100);
                }
                else
                {
                    p.Oval(70,172,29,32,ink);
                    p.Oval(68,175,24,27,hair);
                    p.Arc(69,175,20,22,75,254,hairLight,2);
                    p.Poly(Brass, 37,177, 75,189, 84,188, 47,174);
                    p.Disc(39,176,3,Gold);
                    p.Oval(99,151,42,52,hair);
                    p.Poly(hair, 56,172, 86,176, 85,122, 68,99, 57,93, 60,103, 49,100);
                }

                p.Poly(ink, 7,9, 12,43, 32,67, 66,80, 80,99, 110,104, 127,83, 156,70, 178,50, 185,9);
                p.Poly(cloth, 11,12, 19,44, 37,64, 71,78, 91,65, 124,81, 151,68, 172,49, 181,12);
                p.Poly(Iron, 22,13, 28,43, 40,56, 52,58, 45,44, 41,12);
                p.Poly(trim, 19,45, 37,65, 50,70, 46,61, 29,49);
                p.Poly(hair, 146,63, 157,63, 172,49, 181,15, 169,15, 162,42);
                p.Poly(shadow, 78,84, 84,112, 103,118, 116,102, 115,83, 104,69, 89,66);
                p.Poly(skin, 88,88, 95,108, 112,108, 111,88, 101,78);
                if (yun)
                {
                    p.Poly(ink, 40,64, 65,86, 79,92, 76,76, 91,61, 110,63, 128,85, 144,73, 132,55, 103,45, 78,50);
                    p.Poly(Light, 49,65, 73,85, 72,72, 89,59, 103,56, 121,67, 130,79, 137,73, 128,59, 103,49, 79,54);
                    p.Line(92,45,86,11,Brass,3);
                    p.Line(96,46,90,11,ink,2);
                    p.Rect(115,32,20,3,trim);
                    p.Rect(115,27,12,2,Gold);
                    p.Poly(Brass, 46,60, 55,65, 59,64, 53,58, 46,55);
                    p.Line(25,24,32,45,Hex(0x638d86),2);
                    p.Poly(trim, 118,39, 123,45, 135,48, 129,41, 122,39);
                    p.Rect(85,28,8,6,Brass);
                    p.Rect(87,30,4,2,Iron);
                }
                else
                {
                    p.Poly(ink, 61,84, 83,73, 99,70, 120,78, 128,88, 140,75, 133,61, 108,53, 86,55, 57,68);
                    p.Poly(Brass, 64,80, 85,69, 108,67, 132,81, 128,71, 112,58, 89,59, 62,70);
                    p.Poly(Gold, 90,65, 107,61, 121,65, 120,58, 107,36, 102,44, 94,36, 97,52);
                    p.Line(56,53,79,13,ink,8);
                    p.Line(56,54,80,14,Copper,5);
                    p.Rect(65,29,10,8,Brass);
                    p.Rect(67,32,6,2,Dark);
                    p.Poly(Copper, 121,44, 143,49, 152,46, 149,30, 129,26);
                    p.Line(124,42,143,46,Gold,2);
                    p.Oval(134,35,6,5,Gold);
                    p.Oval(134,35,3,2,Copper);
                    p.Line(157,46,163,25,Hex(0xb97961),2);
                }

                var jaw = yun ? 0 : 4;
                var chin = yun ? 0 : 3;
                p.Poly(ink, 66,155, 78,177, 107,190, 131,181, 141,158, 138,145, 142,135, 134+jaw,127,
                    131+jaw,113+chin, 116,100+chin, 102,96+chin, 87-jaw,102+chin, 74-jaw,115, 66,136);
                p.Poly(skin, 69,153, 82,176, 109,187, 130,179, 138,157, 135,145, 139,136, 133+jaw,130,
                    129+jaw,115+chin, 114,103+chin, 102,99+chin, 88-jaw,105+chin, 76-jaw,118, 69,136);
                p.Poly(sun, 97,169, 119,177, 130,169, 135,154, 128,148, 113,151, 103,145, 92,148);
                p.Poly(blush, 70,151, 81,148, 84,137, 94,130, 96,121, 103,113+chin, 116,106+chin,
                    104,101+chin, 89-jaw,107+chin, 76-jaw,120);
                p.Poly(shadow, 110,151, 115,148, 116,137, 121,133, 115,130, 108,132, 115,134);
                p.Line(116,135,119,135,sun,2);
                p.Poly(shadow, yun ? 98 : 101,yun ? 122 : 120, 105,122, 110,121, 114,122, 120,120, 110,118, 103,119);
                p.Line(106,116,114,116,sun,2);
                if (!yun)
                {
                    p.Disc(95,137,1,shadow);
                    p.Disc(98,135,1,shadow);
                    p.Disc(101,138,1,shadow);
                }
                // 속눈썹, 홍채, 눈썹은 HUD 축소 시 한 덩어리로 뭉치지 않게 간격을 둔다.
                Eye(p,96,148,14,yun,ink);
                Eye(p,128,150,10,yun,ink);
                p.Line(85,yun ? 157 : 156,101,158,hair,3);
                p.Line(122,159,132,yun ? 160 : 162,hair,2);
                p.Poly(skin, 72,145, 66,148, 61,144, 63,133, 70,129, 76,134);
                p.Line(65,140,69,137,shadow,2);
                if (yun)
                {
                    p.Poly(hair, 54,151, 61,179, 83,198, 107,202, 126,193, 138,177, 140,161, 132,164, 122,178, 114,164, 105,159, 111,173, 92,163, 80,150, 75,127, 66,114, 68,133);
                    p.Poly(hairLight, 67,175, 83,192, 104,197, 93,190, 81,182, 75,172);
                    p.Line(63,132,59,111,hairLight,2);
                    p.Line(59,108,54,99,hairLight);
                    p.Poly(Copper, 55,168, 65,183, 88,193, 116,192, 133,181, 132,175, 111,184, 87,183, 71,177, 60,162);
                    Lens(p,83,184,13);
                    Lens(p,111,187,12);
                    p.Line(94,185,99,186,Gold,3);
                    p.Oval(64,137,7,10,Dark);
                    p.Oval(64,137,5,8,Brass);
                    p.Arc(64,137,3,5,80,275,Iron,2);
                    p.Line(64,127,69,123,Gold);
                }
                else
                {
                    p.Poly(hair, 57,152, 61,178, 78,193, 100,201, 124,197, 140,181, 142,164, 136,152, 135,170, 124,183, 111,186, 100,179, 82,169, 75,155, 73,133, 65,125);
                    p.Poly(hairLight, 66,168, 80,188, 100,196, 116,196, 102,191, 83,181);
                    p.Line(75,173,99,189,Hex(0xcfb6a4),3);
                    p.Line(78,175,91,185,Light);
                    p.Line(68,148,67,134,Brass,3);
                    p.Oval(68,132,7,9,Dark);
                    p.Oval(68,132,5,7,Gold);
                    p.Line(71,128,79,121,Iron,2);
                    p.Line(79,121,90,121,Iron,2);
                    p.Disc(91,121,2,Dark);
                }
                if (damage > 0)
                {
                    // 기름 얼룩과 닳은 옷깃으로 상태를 표시한다.
                    p.Poly(shadow, 83,137, 94,133, 91,130, 82,134);
                    p.Line(89,128,93,126,shadow,2);
                    p.Line(42,56,50,60,Iron,3);
                    p.Arc(96,115,86,88,28,94,Brass,3);
                }
                if (damage > 1)
                {
                    p.Poly(Light, 113,130, 124,135, 128,130, 117,124);
                    p.Line(118,129,122,131,Brass);
                    p.Poly(Iron, 35,39, 41,42, 48,36, 42,27, 33,29);
                    p.Line(34,34,43,38,Brass,2);
                    p.Arc(96,115,86,88,101,155,Hex(0xde765d),3);
                }
                if (!yun) p.Mirror();
            }, smooth: true, samples: 3);
        }

        private static void Lens(Pixels p, int x, int y, int r)
        {
            p.Oval(x,y,r+2,9,Dark);
            p.Oval(x,y,r,7,Brass);
            p.Oval(x,y,r-3,5,Hex(0x315763));
            p.Line(x-5,y+1,x-1,y+3,Hex(0xb0e4d6),2);
            p.Line(x+1,y+1,x+4,y+3,Hex(0x78b2b0));
        }

        private static void Eye(Pixels p, int x, int y, int width, bool yun, Color32 ink)
        {
            var half = width / 2;
            p.Poly(Hex(0xf2dbc0), x-half,y, x-2,y+3, x+3,y+3, x+half,y+1, x+3,y-2, x-2,y-2);
            p.Disc(x+1,y+1,3,yun ? Hex(0x477274) : Hex(0x74534b));
            p.Disc(x+1,y+1,1,ink);
            p.Line(x-half-1,y+1,x-2,y+4,ink,2);
            p.Line(x-2,y+4,x+half,y+2,ink,2);
            p.Rect(x,y+2,1,1,Light);
        }
    }
}
