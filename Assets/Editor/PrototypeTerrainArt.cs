using System;
using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Terrain(int stage, int depth)
        {
            return Save($"sector_{stage + 1}_band_{depth + 1}", depth == 0 ? 1536 : 768, 432, 100f, p =>
            {
                var random = new System.Random(811 + stage * 103 + depth * 19);
                if (depth == 0) Horizon(p, stage, random);
                else if (stage == 0) SignalYard(p, depth);
                else if (stage == 1) FurnacePort(p, depth);
                else Foundry(p, depth);
            }, smooth: true);
        }

        private static void Horizon(Pixels p, int stage, System.Random random)
        {
            var skyTop = Hex(stage == 0 ? 0x12243b : stage == 1 ? 0x292d47 : 0x24243a);
            var skyLow = Hex(stage == 0 ? 0x698394 : stage == 1 ? 0xbe8075 : 0xa56866);
            var haze = Hex(stage == 0 ? 0x778d91 : stage == 1 ? 0xc68a76 : 0xb07970);
            for (var y = 0; y < p.Height; y++)
            {
                var t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(62, 425, y));
                p.Rect(0,y,p.Width,1,Color32.Lerp(skyLow,skyTop,t));
            }
            for (var i = 0; i < 156; i++)
            {
                var x = random.Next(2, p.Width - 2);
                var y = random.Next(205, 427);
                var c = Color32.Lerp(skyTop, Hex(0xf4dfb8), (float)random.NextDouble() * .36f + .12f);
                p.Rect(x,y,1,1,c);
                if (i % 17 == 0)
                {
                    p.Line(x-2,y,x+2,y,c);
                    p.Line(x,y-2,x,y+2,c);
                }
            }
            var moonX = stage == 0 ? 569 : stage == 1 ? 242 : 419;
            var moonY = stage == 0 ? 322 : stage == 1 ? 278 : 307;
            var radius = stage == 0 ? 25 : stage == 1 ? 33 : 35;
            var light = Hex(stage == 0 ? 0xcbc8ad : stage == 1 ? 0xe7af81 : 0xe9a47c);
            if (stage == 2)
            {
                p.Disc(moonX,moonY,radius+2,light);
                p.Disc(moonX+1,moonY+1,radius-1,Hex(0x473548));
                p.Arc(moonX,moonY,43,42,182,283,Hex(0x916563));
                p.Arc(moonX,moonY,49,48,20,100,Hex(0x775761));
            }
            else
            {
                p.Disc(moonX,moonY,radius,light);
                if (stage == 0)
                {
                    p.Oval(moonX-6,moonY+7,7,4,Hex(0xb8bbaa));
                    p.Oval(moonX+8,moonY-9,5,3,Hex(0xb8bbaa));
                }
            }
            // 구름층도 타일 좌우에서 이어지도록 주기 함수만 사용한다.
            for (var band = 0; band < 3; band++)
            {
                for (var x = 0; x < p.Width; x++)
                {
                    var a = Mathf.PI * 2f * x / p.Width;
                    var y = 162 + band * 45 + Mathf.RoundToInt(5*Mathf.Sin(4*a+band) + 6*Mathf.Sin(6*a+stage));
                    var density = Mathf.Sin(4*a + band * 2 + stage) + .35f * Mathf.Sin(13*a);
                    var thickness = Mathf.Max(0,Mathf.RoundToInt((density - .3f) * (4+band)));
                    if (thickness == 0) continue;
                    var blend = Mathf.SmoothStep(0,1,Mathf.InverseLerp(62,425,y));
                    var sky = Color32.Lerp(skyLow,skyTop,blend);
                    p.Rect(x,y,1,thickness,Color32.Lerp(sky,haze,.20f));
                }
            }
            var far = Hex(stage == 0 ? 0x455f73 : stage == 1 ? 0x816672 : 0x795b68);
            var near = Hex(stage == 0 ? 0x304d60 : stage == 1 ? 0x5a4d61 : 0x594756);
            p.Ridge(stage == 2 ? 166 : 124, stage == 2 ? 65f : 30f, far, stage+3);
            p.Ridge(stage == 2 ? 125 : 93, stage == 2 ? 56f : 24f, near, stage+1);
        }

        private static void TiledRoof(Pixels p, int x, int y, int span, Color32 body, Color32 edge)
        {
            p.Poly(body, x-span,y+8, x-span+8,y+5, x-11,y+10, x,y+19, x+8,y+12,
                x+span-8,y+5, x+span,y+8, x+span-4,y, x+8,y+3, x-9,y+3, x-span+4,y);
            p.Line(x-span+2,y+6,x-span+7,y+3,edge);
            p.Line(x-span+7,y+3,x-8,y+8,edge);
            p.Line(x+8,y+8,x+span-6,y+3,edge);
        }

        private static void SignalYard(Pixels p, int depth)
        {
            var masonry = Hex(0x253e4e);
            var roof = Hex(0x182f40);
            var edge = Hex(0x486374);
            var lamp = Hex(0xb89b75);
            if (depth == 1)
            {
                p.Ridge(53,12,masonry,8);
                for (var i = 0; i < 10; i++)
                {
                    var x = i*76 + 8;
                    var h = 61 + (i*29)%58;
                    p.Rect(x,12,46,h,masonry);
                    p.Rect(x-3,h+10,51,3,roof);
                    p.Rect(x+6,h+14,9,8,masonry);
                    for (var row = 37; row < h + 4; row += 13)
                        for (var column = 6; column < 41; column += 10)
                            p.Rect(x+column,row,3,4,(row+column+i)%3 == 0 ? lamp : edge);
                }
                for (var i = 0; i < 2; i++)
                {
                    var x = 142 + i*419;
                    p.Rect(x-22,19,44,76,masonry);
                    for (var level = 0; level < 3; level++)
                    {
                        var y = 88 + level * 19;
                        var span = 37-level*7;
                        p.Rect(x-span+12,y+1,span*2-24,19,masonry);
                        p.Rect(x-5,y+4,3,7,lamp);
                        p.Rect(x+4,y+4,3,7,lamp);
                        TiledRoof(p,x,y,span,roof,edge);
                    }
                    p.Line(x,143,x,154,roof,2);
                }
                // 중앙역의 시계와 길게 이어진 승강장 지붕을 서로 다른 높이에 둔다.
                p.Rect(288,30,134,53,masonry);
                p.Poly(roof,280,79,304,92,408,92,431,79);
                p.Line(283,80,428,80,edge,2);
                for (var x = 299; x <= 408; x += 14)
                {
                    p.Rect(x,57,5,13,edge);
                    p.Rect(x+1,58,2,7,lamp);
                }
                p.Rect(341,80,27,35,masonry);
                TiledRoof(p,354,111,24,roof,edge);
                p.Disc(354,98,9,roof);
                p.Arc(354,98,7,7,0,360,edge);
                p.Line(354,98,354,103,lamp);
                p.Line(354,98,358,96,lamp);
                // 급수탑의 네 기둥 사이로 원경이 보인다.
                p.Line(648,63,655,111,roof,4);
                p.Line(680,63,674,111,roof,4);
                p.Line(651,76,677,98,edge,2);
                p.Line(677,76,652,98,edge,2);
                p.Rect(645,102,39,24,masonry);
                p.Oval(664,126,19,6,roof);
                p.Line(645,109,683,109,edge,2);
                return;
            }
            // 24칸, 8경간으로 끊어져도 연속되는 철교와 전차선.
            var iron = Hex(0x172b38);
            var lip = Hex(0x355160);
            p.Rect(0,0,768,32,iron);
            p.Rect(0,30,768,3,lip);
            p.Rect(0,51,768,5,iron);
            p.Rect(0,55,768,2,lip);
            for (var x = 0; x <= 768; x += 32)
            {
                p.Line(x,33,x+16,51,iron,3);
                p.Line(x+16,51,x+32,33,iron,3);
            }
            for (var x = 28; x < 768; x += 96)
            {
                p.Rect(x,53,3,35,iron);
                p.Line(x-7,82,x+16,88,iron,2);
                p.Line(x+3,70,x+12,85,iron);
                p.Line(x+9,85,x+47,79,lip);
                p.Line(x+47,79,x+105,85,lip);
            }
            p.Line(0,82,37,85,lip);
            for (var i = 0; i < 2; i++)
            {
                var x = 116 + i*389;
                p.Rect(x,56,5,44,iron);
                p.Rect(x-4,88,12,20,iron);
                p.Disc(x+2,101,2,lamp);
                p.Disc(x+2,94,2,lip);
            }
            for (var car = 0; car < 3; car++)
            {
                var x = 354 + car * 40;
                p.Poly(iron,x,57,x,65,x+4,70,x+33,70,x+38,65,x+38,57);
                p.Line(x+3,68,x+33,68,lip);
                for (var window = 0; window < 4; window++)
                    p.Rect(x+5+window*7,62,4,3,window == car ? lamp : lip);
            }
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

        private static void FurnacePort(Pixels p, int depth)
        {
            var steel = Hex(0x3c3c50);
            var rim = Hex(0x726172);
            var lamp = Hex(0xc29374);
            if (depth == 1)
            {
                p.Rect(0,0,768,67,Hex(0x474759));
                for (var i = 0; i < 7; i++)
                {
                    var x = 13 + i * 108;
                    var y = 65 + i%2*5;
                    p.Rect(x,y,66,21,steel);
                    p.Poly(steel,x-3,y+20,x+15,y+32,x+51,y+32,x+68,y+20);
                    p.Rect(x+8,y+9,25,3,rim);
                    p.Rect(x+42,y+10,9,3,lamp);
                    if (i%2 == 0)
                    {
                        var reach = i == 2 ? -48 : i == 6 ? -39 : 51;
                        Crane(p,x+25,y+18+i%3*8,reach,steel,rim,lamp);
                    }
                    else
                    {
                        p.Rect(x+44,y+24,8,44,steel);
                        p.Rect(x+43,y+64,10,4,rim);
                    }
                }
                // 항구 수리 도크의 리벳 탱크, 연결관, 점검용 난간.
                p.Rect(414,64,56,25,steel);
                p.Oval(440,103,19,26,steel);
                p.Rect(422,83,37,20,steel);
                p.Arc(440,102,16,22,10,170,rim,2);
                p.Rect(422,93,37,3,rim);
                p.Rect(426,109,28,2,rim);
                p.Rect(437,128,7,9,steel);
                p.Line(441,134,460,134,steel,3);
                p.Line(460,134,465,125,steel,3);
                p.Line(465,125,465,87,steel,3);
                for (var x = 416; x < 470; x += 9) p.Rect(x,81,1,8,rim);
                p.Rect(414,88,56,1,rim);
                return;
            }
            var hull = Hex(0x242d40);
            var edge = Hex(0x4e4b58);
            var sea = Hex(0x354151);
            p.Rect(0,0,768,49,sea);
            for (var i = 0; i < 37; i++)
            {
                var x = (i*79 + 9)%743;
                var y = 12 + i*17%32;
                p.Rect(x,y,4+i%14,1,edge);
            }
            for (var i = 0; i < 3; i++)
            {
                var x = 60 + i*237;
                var y = 30 + i%2*4;
                p.Poly(hull,x,y+16,x+9,y+11,x+74,y+11,x+92,y+20,x+86,y+7,x+73,y,x+19,y,x+6,y+5);
                p.Line(x+7,y+12,x+74,y+11,rim);
                if (i == 1)
                {
                    p.Rect(x+25,y+12,38,15,hull);
                    p.Rect(x+23,y+27,42,3,edge);
                    p.Rect(x+29,y+17,8,5,lamp);
                    p.Rect(x+40,y+17,8,5,edge);
                    p.Rect(x+54,y+30,6,12,hull);
                    p.Rect(x+53,y+40,8,3,edge);
                }
                else
                {
                    var height = i == 0 ? 71 : 59;
                    p.Line(x+46,y+12,x+46,y+height,hull,3);
                    p.Poly(edge,x+43,y+height-6,x+41,y+25,x+18,y+25,x+21,y+39,x+30,y+height-14);
                    for (var n = 0; n < 3; n++) p.Line(x+22+n*4,y+28+n*9,x+41,y+28+n*9,hull);
                    p.Line(x+47,y+height-10,x+77,y+13,hull);
                    p.Poly(hull,x+47,y+height,x+59,y+height-3,x+47,y+height-5);
                }
            }
        }

        private static void Foundry(Pixels p, int depth)
        {
            var stone = Hex(0x493b4c);
            var ridge = Hex(0x695966);
            var iron = Hex(0x2e2c3d);
            var hot = Hex(0xb87a65);
            if (depth == 1)
            {
                p.Ridge(67,16,stone,4);
                for (var i = 0; i < 6; i++)
                {
                    var x = 20 + i * 132;
                    var h = 83 + i*27%28;
                    p.Poly(stone,x,23,x+5,h,x+15,h+20,x+23,h,x+28,23);
                    p.Rect(x+6,h-10,17,4,ridge);
                    p.Rect(x+12,h-24,3,8,hot);
                    if (i%2 == 1) continue;
                    var center = x+53;
                    p.Rect(center-6,55,12,65,stone);
                    p.Arc(center,132,29,30,0,360,stone,5);
                    p.Arc(center,132,22,23,30,315,ridge,2);
                    p.Line(center-28,131,center+28,135,stone,4);
                    p.Poly(stone,center-7,130,center,149,center+7,133,center,116);
                }
                // 중앙 용광로의 노구와 배기덕트는 전투 높이 아래에 둔다.
                p.Poly(stone,300,48,308,89,325,110,326,128,345,128,345,110,365,100,373,52);
                p.Rect(323,126,25,7,stone);
                p.Poly(ridge,309,83,319,96,353,96,361,85,351,88,318,88);
                p.Arc(335,72,17,18,0,180,ridge,3);
                for (var vent = 0; vent < 5; vent++) p.Rect(322+vent*6,58,3,14,hot);
                p.Line(355,98,373,111,stone,9);
                p.Line(373,111,391,111,stone,9);
                p.Line(391,111,391,135,stone,9);
                p.Rect(384,133,14,4,ridge);
                p.Line(357,99,373,111,ridge,2);
                return;
            }
            p.Rect(0,0,768,41,iron);
            p.Rect(0,40,768,2,stone);
            for (var i = 0; i < 12; i++)
            {
                var x = i * 64;
                var h = 49+i*11%18;
                p.Poly(iron,x+5,35,x+12,h,x+22,h+8,x+37,h+8,x+47,h,x+55,35);
                p.Arc(x+30,40,15,18,0,180,stone,3);
                for (var vent = 0; vent < 3; vent++) p.Rect(x+22+vent*6,39,3,11,hot);
                p.Line(x+26,h+7,x+38,h+7,ridge);
            }
        }
    }
}
