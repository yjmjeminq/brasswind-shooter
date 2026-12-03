using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Terrain(int stage, int depth)
        {
            var name = $"sector_{stage + 1}_band_{depth + 1}";
            if (depth == 1) return AtmosphericBand(stage, name);
            if (depth == 2) return CloseScenery(stage, name);
            const int width = 2048, height = 864;
            return SaveTexture(name, width, height, 100f, () => Landscape(stage, width, height), true);
        }

        private static void TiledRoof(Pixels p, int x, int y, int span, Color32 body, Color32 edge)
        {
            p.Poly(body, x-span,y+8, x-span+8,y+5, x-11,y+10, x,y+19, x+8,y+12,
                x+span-8,y+5, x+span,y+8, x+span-4,y, x+8,y+3, x-9,y+3, x-span+4,y);
            p.Line(x-span+2,y+6,x-span+7,y+3,edge);
            p.Line(x-span+7,y+3,x-8,y+8,edge);
            p.Line(x+8,y+8,x+span-6,y+3,edge);
        }

        private static void Crane(Pixels p, int x, int y, int reach, Color32 steel, Color32 edge, Color32 lamp)
        {
            var top = y + 62;
            p.Line(x-11,y,x+1,top,steel,4);
            p.Line(x+14,y,x+4,top,steel,4);
            for (var n = 1; n < 5; n++)
                p.Line(x-9+n,y+n*10,x+10-n,y+n*10+6,edge);
            p.Line(x-19,top-5,x+reach,top+10,steel,5);
            p.Line(x,top+22,x+reach,top+11,edge,2);
            p.Line(x-15,top-4,x,top+22,edge,2);
            p.Rect(x-11,top-8,17,12,steel);
            p.Rect(x-7,top-3,5,3,lamp);
            p.Line(x+reach-3,top+8,x+reach-3,top-24,edge);
            p.Line(x+reach-3,top-24,x+reach-7,top-27,steel,2);
        }

    }
}
