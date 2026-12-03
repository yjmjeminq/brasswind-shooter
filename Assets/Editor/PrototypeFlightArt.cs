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
