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
                var cloth = yun ? Hex(0x38535f) : Hex(0xd86637);
                var trim = yun ? Hex(0x64c6ba) : Hex(0xe9efba);
                var hair = yun ? Hex(0x2a3640) : Hex(0x45323d);
                var hairLight = yun ? Hex(0x4b5960) : Hex(0x714c54);

                IdentityFrame(p, trim, damage);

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
                    p.Poly(ink, 58,173, 70,178, 79,185, 83,181, 72,171, 59,168);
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
                if (yun) FlightSuit(p, trim);
                else RescueJacket(p, trim);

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
                    FlightHelmet(p, damage);
                }
                else
                {
                    p.Poly(hair, 57,152, 61,178, 78,193, 100,201, 124,197, 140,181, 142,164, 136,152, 135,170, 124,183, 111,186, 100,179, 82,169, 75,155, 73,133, 65,125);
                    p.Poly(hairLight, 66,168, 80,188, 100,196, 116,196, 102,191, 83,181);
                    RescueHeadset(p, damage);
                }
                if (damage > 0)
                {
                    // 손상 1단계에서는 기름 얼룩과 어깨의 황색 장비 경고등이 보인다.
                    p.Poly(shadow, 83,137, 94,133, 91,130, 82,134);
                    p.Line(89,128,93,126,shadow,2);
                    p.Poly(ink, 30,50, 45,63, 53,61, 51,53, 37,43, 30,44);
                    p.Poly(Hex(0xf0ad58), 33,49, 45,59, 49,58, 47,54, 35,46);
                    p.Line(53,49,61,48,Hex(0xb9adb0),2);
                }
                if (damage > 1)
                {
                    p.Poly(Light, 113,130, 124,135, 128,130, 117,124);
                    p.Line(118,129,122,131,Brass);
                    // 찢어진 소매의 보수 테이프는 작은 HUD에서도 색과 면적으로 구분한다.
                    p.Poly(ink, 22,36, 38,46, 55,37, 52,23, 35,14, 22,20);
                    p.Poly(Hex(0x83949a), 25,32, 43,42, 48,39, 31,26);
                    p.Poly(Hex(0xc3cec9), 27,24, 33,20, 51,31, 48,35);
                }
                if (!yun) p.Mirror();
            }, smooth: true, samples: 3);
        }

        private static void IdentityFrame(Pixels p, Color32 accent, int damage)
        {
            // 항공 승무원 신분증의 모서리와 짧은 상태 표시등을 형상화했다.
            var rim = Hex(0x38515e);
            p.Poly(Hex(0x1c303d), 10,25, 10,164, 34,192, 154,192, 181,166, 181,39, 163,20, 26,20);
            p.Line(10,106,10,164,rim,2);
            p.Line(10,164,34,192,rim,2);
            p.Line(34,192,64,192,rim,2);
            p.Line(159,185,180,164,rim,2);
            p.Line(180,163,180,78,rim,2);
            for (var i = 0; i < 3; i++)
            {
                var lamp = i == 0 ? accent : i <= damage ? Hex(0xf79064) : rim;
                p.Rect(18,148-i*8,9,3,lamp);
            }
            p.Rect(162,51,9,2,rim);
            p.Rect(165,45,6,2,rim);
        }

        private static void FlightSuit(Pixels p, Color32 accent)
        {
            var graphite = Hex(0x202f3b);
            var webbing = Hex(0x566a73);
            var metal = Hex(0xa6babd);
            // 방염 비행복의 세운 옷깃, 넓은 안전 하네스와 평평한 신분 패치.
            p.Poly(graphite, 63,78, 77,91, 82,83, 95,69, 103,66, 112,79, 120,88, 127,79, 118,65, 103,54, 88,62);
            p.Line(76,84,91,67,webbing,3);
            p.Line(104,60,102,12,graphite,3);
            p.Line(106,59,104,13,metal);
            p.Poly(graphite, 40,64, 51,71, 66,42, 78,12, 66,12, 55,37);
            p.Poly(webbing, 44,64, 50,67, 61,43, 70,17, 64,23, 55,43);
            p.Poly(graphite, 133,75, 145,69, 137,45, 129,12, 118,12, 126,46);
            p.Poly(webbing, 135,70, 141,67, 134,44, 127,22, 124,25, 131,50);
            p.Poly(metal, 53,47, 63,50, 66,43, 56,40);
            p.Poly(graphite, 56,46, 62,47, 63,44, 57,43);
            p.Poly(metal, 127,48, 137,47, 136,39, 125,40);
            p.Rect(129,43,5,2,graphite);
            p.Rect(75,40,22,9,graphite);
            p.Rect(79,44,12,2,accent);
            p.Rect(79,41,7,1,metal);
            p.Poly(accent, 23,47, 38,61, 43,62, 39,55, 27,45);
            p.Line(27,41,40,52,metal,2);
        }

        private static void RescueJacket(Pixels p, Color32 reflective)
        {
            var navy = Hex(0x263944);
            var silver = Hex(0xcfdbd6);
            // 연안 구조대의 고시인성 셸, 반사띠와 액정 무전기.
            p.Poly(navy, 63,83, 77,89, 77,79, 95,69, 105,66, 121,86, 130,83, 136,71, 116,55, 86,57, 61,69);
            p.Poly(Hex(0xb64b2c), 65,78, 76,84, 80,72, 94,64, 86,62, 68,70);
            p.Poly(Hex(0xe77c45), 113,66, 124,83, 130,79, 125,69, 111,59);
            p.Line(102,62,101,12,navy,4);
            p.Line(104,57,103,12,silver);
            p.Poly(reflective, 23,44, 29,53, 51,63, 56,59, 48,54, 30,46);
            p.Poly(reflective, 140,63, 158,58, 172,45, 174,37, 156,50, 138,56);
            p.Poly(navy, 39,21, 72,31, 94,30, 94,23, 73,24, 38,15);
            p.Poly(silver, 40,23, 72,33, 94,32, 94,28, 72,28, 39,19);
            p.Poly(navy, 111,30, 138,32, 161,25, 164,18, 137,25, 111,23);
            p.Poly(silver, 111,32, 138,34, 160,28, 161,24, 137,29, 111,28);
            p.Line(140,35,145,62,navy,3);
            p.Poly(navy, 122,50, 142,51, 147,46, 144,22, 122,24, 119,43);
            p.Rect(124,39,14,6,Hex(0x87c6c6));
            p.Rect(125,36,11,1,Hex(0x687e86));
            p.Rect(125,33,13,1,Hex(0x687e86));
            p.Disc(140,46,2,Hex(0xf2b061));
            p.Poly(navy, 52,51, 72,57, 77,52, 74,42, 60,40, 52,44);
            p.Line(58,46,64,51,silver,2);
            p.Line(64,51,69,46,silver,2);
        }

        private static void FlightHelmet(Pixels p, int damage)
        {
            var graphite = Hex(0x233542);
            var shell = Hex(0xaebec3);
            var light = Hex(0xe0e8e5);
            var visor = Hex(0x354e5f);
            // 하나로 이어진 올려 쓴 차광 바이저와 무광 합성소재 헬멧.
            p.Poly(graphite, 45,146, 44,163, 51,185, 67,200, 88,210, 109,210, 129,203, 141,191, 146,176, 142,162, 134,163, 125,175, 82,172, 72,154, 67,133, 57,125, 47,132);
            p.Poly(shell, 47,160, 53,182, 70,197, 89,206, 109,206, 127,199, 139,187, 143,175, 135,170, 120,178, 81,176, 69,158, 62,137, 51,137);
            p.Poly(light, 55,182, 72,198, 91,205, 108,205, 119,201, 91,198, 68,188);
            p.Poly(Hex(0x65838c), 52,168, 70,185, 75,186, 62,169, 54,152, 50,150);
            p.Poly(graphite, 65,172, 77,186, 105,193, 123,192, 138,185, 147,175, 143,163, 136,160, 121,168, 100,171, 76,164);
            p.Poly(visor, 70,172, 79,184, 106,190, 123,189, 137,182, 144,175, 141,166, 137,164, 122,171, 99,175, 78,168);
            p.Poly(Hex(0x6e969f), 78,181, 106,188, 125,185, 131,181, 107,184, 81,178);
            p.Line(76,170,97,175,Hex(0x81d8cb),2);
            p.Poly(graphite, 48,148, 54,158, 65,159, 72,150, 70,132, 62,125, 51,130);
            p.Poly(Hex(0x536671), 51,146, 56,153, 64,152, 68,147, 65,132, 57,130, 51,135);
            p.Rect(54,141,10,3,Hex(0x77d3c2));
            p.Line(59,128,72,117,graphite,3);
            p.Line(71,117,87,118,graphite,3);
            p.Oval(89,119,5,3,graphite);
            if (damage > 0) p.Line(92,201,103,199,Hex(0x749097),2);
            if (damage > 1) p.Line(119,186,126,179,light);
        }

        private static void RescueHeadset(Pixels p, int damage)
        {
            var baseColor = Hex(0x273742);
            var rim = Hex(0x72848b);
            // 앞머리 위의 얇은 헤드밴드와 길게 뻗은 붐 마이크.
            p.Arc(100,157,39,43,45,173,baseColor,5);
            p.Arc(100,157,39,43,68,168,rim,2);
            p.Line(63,166,61,149,baseColor,5);
            p.Poly(baseColor, 55,146, 60,152, 69,151, 75,146, 74,132, 69,126, 59,126, 54,131);
            p.Poly(Hex(0x566873), 57,143, 61,148, 68,147, 71,144, 70,133, 66,130, 59,132);
            p.Rect(59,140,9,3,Hex(0xed9b60));
            p.Line(67,128,80,117,baseColor,3);
            p.Line(80,117,98,120,baseColor,3);
            p.Oval(100,120,5,3,baseColor);
            p.Line(97,121,101,121,rim);
            if (damage > 0) p.Line(57,135,61,138,rim,2);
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
