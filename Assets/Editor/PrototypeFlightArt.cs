using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Projectile(string name)
        {
            return Save("projectile_" + name, 56, 36, 104f, p =>
            {
                var white = Hex(0xffffff);
                if (name == "hostile")
                {
                    // 유색 고리, 불투명한 어두운 테두리, 밝은 심을 겹쳐 복잡한 배경에서도 궤적을 읽게 한다.
                    p.Disc(28, 18, 15, new Color32(255, 255, 255, 20));
                    p.Disc(28, 18, 13, new Color32(255, 255, 255, 46));
                    p.Disc(28, 18, 11, Hex(0x172433));
                    p.Disc(28, 18, 9, white);
                    p.Disc(28, 18, 6, Hex(0x756b76));
                    p.Poly(white, 24,18, 28,22, 32,18, 28,14);
                    p.Line(24, 24, 26, 25, white);
                }
                else
                {
                    p.Poly(new Color32(255, 255, 255, 38), 0,18, 25,13, 43,9, 55,18, 43,26, 24,21);
                    p.Poly(Hex(0x263e4a), 14,18, 37,13, 46,12, 55,18, 46,24, 37,23);
                    p.Poly(white, 13,18, 37,16, 46,13, 54,18, 46,22, 37,20);
                    p.Line(4, 18, 30, 18, new Color32(244, 255, 255, 150));
                }
            }, smooth: true, samples: 3);
        }

        public static Sprite VolleySignal()
        {
            return Save("boss_volley_signal", 96, 96, 96f, p =>
            {
                var white = Hex(0xffffff);
                for (var i = 0; i < 3; i++)
                {
                    var a = 120f * i;
                    p.Arc(48, 48, 36, 36, a + 15, a + 93, Hex(0x364653), 5);
                    p.Arc(48, 48, 36, 36, a + 16, a + 92, white, 3);
                }
                p.Disc(48, 48, 6, Hex(0x263440));
                p.Disc(48, 48, 3, white);
            }, smooth: true, samples: 2);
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
