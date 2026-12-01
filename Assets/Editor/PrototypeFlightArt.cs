using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite PilotCraft(int pilot, int damage)
        {
            return Save($"pilot_{pilot}_flight_{damage}", 172, 88, 88f, p =>
            {
                if (pilot == 0) Kestrel(p);
                else Magpie(p);

                // 패널 이음매가 벌어지고 엔진 덮개가 손상되는 두 단계를 겹쳐 그린다.
                if (damage > 0)
                {
                    p.Poly(Dark, 73,53, 82,53, 74,46, 83,43, 67,37, 74,43, 68,47);
                    p.Line(72,47,77,50,Brass);
                    p.Line(80,43,70,38,Copper,2);
                }
                if (damage > 1)
                {
                    p.Poly(Dark, 37,48, 56,46, 63,40, 50,35, 34,39);
                    p.Line(37,42,48,39,Copper,4);
                    p.Line(49,40,56,43,Gold,2);
                    p.Line(36,46,46,44,Iron,2);
                }
                // 발광 리벳을 스프라이트 피벗에 맞춰 실제 피격 중심을 보여 준다.
                p.Disc(86,44,6,Dark);
                p.Disc(86,44,4,Brass);
                p.Disc(86,44,2,Glint);
            });
        }

        private static void Kestrel(Pixels p)
        {
            var teal = Hex(0x318c90);
            var jade = Hex(0x81d8bc);
            // 상하 날개에 깃 사이의 여백을 남겨 멀리서도 매의 실루엣이 보인다.
            for (var side = -1; side <= 1; side += 2)
            {
                int Wing(int d) => 44 + side * d;
                p.Poly(Dark, 44,Wing(5), 19,Wing(36), 26,Wing(39), 84,Wing(26), 106,Wing(11), 89,Wing(6));
                p.Poly(teal, 45,Wing(10), 25,Wing(35), 56,Wing(29), 82,Wing(18), 90,Wing(11));
                p.Poly(jade, 25,Wing(35), 59,Wing(30), 78,Wing(26), 61,Wing(24), 37,Wing(30));
                p.Poly(Hex(0xcadbd8), 47,Wing(23), 73,Wing(19), 93,Wing(11), 76,Wing(13));
                p.Line(48,Wing(22),61,Wing(27),Dark,2);
                p.Line(66,Wing(17),77,Wing(21),Dark,2);
            }
            p.Poly(Dark, 12,40, 31,50, 60,56, 105,59, 134,52, 166,45, 162,40, 126,35, 71,30, 27,36);
            p.Poly(teal, 33,47, 70,52, 109,54, 140,47, 155,43, 119,36, 60,35, 30,40);
            p.Poly(jade, 49,49, 99,56, 130,51, 145,46, 105,47, 66,43, 39,44);
            p.Poly(Glint, 112,49, 135,49, 158,44, 139,43);
            p.Poly(Iron, 48,38, 78,38, 113,41, 125,39, 85,33, 56,34);
            p.Poly(Dark, 72,51, 80,63, 92,69, 105,68, 118,59, 125,51, 101,48);
            p.Poly(Hex(0x3f8898), 78,53, 83,61, 95,65, 103,64, 118,54, 104,52);
            p.Poly(Hex(0xc2ebe0), 83,60, 95,64, 103,62, 96,60, 86,57);
            p.Line(100,65,107,53,Dark,2);
            p.Line(78,51,119,53,Iron,2);
            p.Rect(25,38,14,11,Dark);
            p.Rect(26,40,10,7,Brass);
            p.Rect(27,42,8,4,Glint);
            p.Poly(teal, 6,43, 26,47, 26,40);
            p.Poly(jade, 13,43, 26,45, 26,42);
            p.Line(50,39,65,41,Brass,2);
            p.Disc(68,41,2,Light);
            p.Line(112,36,145,40,Iron,2);
            // 레이돔과 항법등을 분리해 현대 시험기의 기수를 읽을 수 있게 한다.
            p.Poly(Iron, 138,48, 164,45, 162,42, 141,40, 145,44);
            p.Line(143,47,157,45,Hex(0x9aadb5));
            p.Rect(25,77,6,2,Hex(0xe5776d));
            p.Rect(25,10,6,2,Hex(0x9fe8b7));
        }

        private static void Magpie(Pixels p)
        {
            var red = Hex(0xac5149);
            var enamel = Hex(0xe88a54);
            // 구조용 쌍동정의 부력통 두 개와 중앙 조종석을 따로 배치한다.
            p.Poly(Iron, 31,23, 45,60, 91,68, 110,56, 99,23, 59,16);
            p.Poly(Brass, 40,25, 51,60, 60,60, 51,23);
            p.Poly(Brass, 88,24, 99,60, 107,57, 96,24);
            for (var side = -1; side <= 1; side += 2)
            {
                var y = 44 + side * 21;
                p.Poly(Dark, 15,y, 27,y+8, 98,y+10, 129,y+7, 151,y+2, 147,y-3, 110,y-8, 38,y-8, 23,y-5);
                p.Poly(red, 25,y+1, 37,y+6, 107,y+7, 136,y+3, 142,y, 108,y-5, 40,y-5);
                p.Poly(enamel, 43,y+3, 98,y+6, 123,y+4, 108,y+1, 44,y);
                p.Rect(30,y-5,5,11,Brass);
                p.Rect(38,y-5,3,11,Iron);
                p.Poly(Light, 80,y+5, 88,y+5, 77,y-4, 69,y-4);
                p.Rect(95,y-5,3,11,Iron);
                p.Rect(105,y-3,42,4,Dark);
                p.Rect(115,y,38,2,Gold);
                p.Poly(enamel, 6,y, 23,y+3, 23,y-2);
            }
            p.Poly(Dark, 19,43, 44,54, 64,63, 99,62, 121,54, 154,48, 163,43, 139,34, 84,27, 52,29);
            p.Poly(red, 30,41, 59,53, 88,56, 127,50, 155,43, 121,35, 76,31, 51,33);
            p.Poly(enamel, 44,46, 74,55, 111,53, 139,47, 115,45, 78,46, 52,41);
            p.Poly(Dark, 66,52, 70,64, 77,73, 98,72, 112,64, 120,54, 96,50);
            p.Poly(Hex(0x537f8e), 72,54, 76,64, 82,69, 95,68, 108,62, 113,55, 98,53);
            p.Line(80,65,92,67,Hex(0xc7e1d5),3);
            p.Line(94,69,98,53,Dark,3);
            p.Line(70,53,119,55,Gold,2);
            p.Poly(Light, 71,43, 87,44, 77,33, 62,34);
            p.Poly(Dark, 51,37, 61,41, 65,40, 59,35);
            p.Poly(Glint, 131,49, 151,46, 157,43, 139,43);
            // 구조기 동체의 짙은 흡기구와 반사 표지를 구조 재킷에 맞춘다.
            p.Poly(Dark, 39,42, 47,49, 60,50, 56,41, 43,38);
            p.Line(44,42,49,47,Iron,2);
            p.Line(50,43,55,47,Iron,2);
            p.Rect(117,39,9,2,Hex(0xf1edcf));
        }

        public static Sprite Projectile(string name)
        {
            return Save("projectile_" + name, 56, 36, 104f, p =>
            {
                var white = Hex(0xffffff);
                if (name == "hostile")
                {
                    p.Disc(28,18,13,new Color32(255,255,255,62));
                    p.Disc(28,18,10,Dark);
                    p.Disc(28,18,8,white);
                    p.Disc(28,18,4,Hex(0x534b57));
                    p.Disc(27,19,2,white);
                }
                else
                {
                    p.Poly(new Color32(255,255,255,74), 0,18, 32,9, 47,11, 55,18, 47,25, 32,27);
                    p.Poly(white, 10,18, 36,15, 44,12, 53,18, 44,24, 36,21);
                    p.Line(20,18,42,18,Hex(0x7995a0));
                }
            });
        }

        public static Sprite WeaponField(int pilot, bool bomb)
        {
            var name = bomb ? "bomb" : "charge";
            return Save($"pilot_{pilot}_{name}_field", 144, 144, 64f, p =>
            {
                var white = Hex(0xffffff);
                var dim = new Color32(213, 238, 245, 125);
                var count = pilot == 0 ? 3 : 6;
                for (var i = 0; i < count; i++)
                {
                    var angle = i * 360f / count;
                    if (bomb && pilot == 0)
                    {
                        p.Arc(72,72,64,64,angle+4,angle+107,dim,3);
                        p.Arc(72,72,58,58,angle+9,angle+63,white,2);
                        p.Arc(72,72,54,54,angle+65,angle+96,dim);
                    }
                    else if (bomb)
                    {
                        p.Arc(72,72,55,55,angle+2,angle+20,dim,2);
                        Spoke(p,angle,42,65,white,3);
                        Spoke(p,angle+5,49,59,dim);
                    }
                    else
                    {
                        p.Arc(72,72,52,52,angle+3,angle+360f/count-15,white,4);
                        Spoke(p,angle,33,57,dim,4);
                    }
                }
                if (!bomb)
                {
                    p.Disc(72,72,9,white);
                    p.Arc(72,72,23,23,0,360,dim,2);
                }
            }, smooth: true);
        }

        private static void Spoke(Pixels p, float angle, int from, int to, Color32 tint, int width = 1)
        {
            var x = Mathf.Cos(angle * Mathf.Deg2Rad);
            var y = Mathf.Sin(angle * Mathf.Deg2Rad);
            p.Line(72 + Mathf.RoundToInt(x * from), 72 + Mathf.RoundToInt(y * from),
                72 + Mathf.RoundToInt(x * to), 72 + Mathf.RoundToInt(y * to), tint, width);
        }
    }
}
