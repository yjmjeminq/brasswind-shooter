using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private static void CityHorizon(Pixels p, int stage)
        {
            if (stage == 0)
            {
                var dusk = Hex(0x39586b);
                var glazing = Hex(0x536e7a);
                var lamp = Hex(0x9a9990);
                // 남산 능선을 닮은 전망 송신탑과 한강 연안의 계단식 아파트 군.
                ApartmentGroup(p, 78, 88, dusk, glazing);
                ApartmentGroup(p, 625, 71, dusk, glazing);
                ApartmentGroup(p, 1010, 82, dusk, glazing);
                p.Poly(dusk, 299,95, 305,151, 309,164, 313,164, 317,151, 322,95);
                p.Rect(308,158,6,31,dusk);
                p.Oval(311,190,15,5,dusk);
                p.Oval(311,193,18,5,glazing);
                p.Rect(295,193,33,5,dusk);
                p.Oval(311,199,15,4,dusk);
                p.Line(309,200,311,228,dusk,2);
                p.Line(311,225,311,239,glazing);
                p.Rect(310,234,2,2,lamp);
                for (var x = 299; x < 324; x += 5) p.Rect(x,194,2,2,lamp);
                p.Line(305,164,309,182,glazing);
                p.Line(316,161,313,177,glazing);
            }
            else if (stage == 1)
            {
                var haze = Hex(0x665463);
                var wire = Hex(0x8d747b);
                ApartmentGroup(p, 144, 63, haze, Hex(0x806d78));
                ApartmentGroup(p, 888, 73, haze, Hex(0x806d78));
                // 부산 외항의 교량은 두 주탑과 부채꼴 케이블 사이로 하늘이 보인다.
                for (var span = 0; span < 2; span++)
                {
                    var x = 334 + span * 636;
                    for (var tower = 0; tower < 2; tower++)
                    {
                        var t = x + 162 * tower;
                        p.Poly(haze, t-14,60, t-3,195, t+1,201, t+5,195, t+16,60, t+11,60, t+2,169, t-9,60);
                        p.Line(t-6,131,t+6,131,wire,2);
                        p.Rect(t,200,2,2,Hex(0xb29287));
                        for (var cable = 1; cable <= 6; cable++)
                        {
                            var reach = 12 * cable;
                            p.Line(t,156+6*cable,t-reach,98,wire);
                            p.Line(t+3,156+6*cable,t+reach,98,wire);
                        }
                    }
                    p.Rect(x-107,94,381,4,haze);
                    p.Rect(x-107,98,381,1,wire);
                    for (var post = 0; post < 13; post++)
                        p.Rect(x-94+post*28,99,1,3,haze);
                }
            }
            else
            {
                // 열병합 주조 단지의 냉각 셀, 유리 제어층과 변전소 철탑.
                var body = Hex(0x554856);
                var steel = Hex(0x78606a);
                var window = Hex(0xa27b77);
                for (var block = 0; block < 3; block++)
                {
                    var x = 171+block*455;
                    p.Rect(x,30,137,111,body);
                    for (var cell = 0; cell < 3; cell++)
                    {
                        var u = x+cell*39;
                        p.Poly(body,u,139,u+8,159,u+35,159,u+38,139);
                        p.Line(u+9,156,u+32,156,steel,2);
                        for (var slot = 0; slot < 4; slot++) p.Line(u+8,143+3*slot,u+32,143+3*slot,steel);
                    }
                    p.Rect(x+9,118,116,9,steel);
                    for (var pane = 0; pane < 15; pane++) p.Rect(x+13+pane*7,120,4,4,pane%4==0 ? window : body);
                    var t = x+187;
                    p.Line(t-12,79,t,183,body,3);
                    p.Line(t+13,79,t+1,183,body,3);
                    for (var arm = 0; arm < 3; arm++)
                    {
                        var y = 142+arm*15;
                        p.Line(t-17,y,t+18,y,steel,2);
                        p.Line(t-17,y,t,y+7,body,2);
                        p.Line(t+18,y,t+1,y+7,body,2);
                        p.Line(t-16,y,t-16,y-5,steel);
                        p.Line(t+17,y,t+17,y-5,steel);
                    }
                    p.Line(t,181,t+1,189,steel);
                }
            }
        }

        private static void ApartmentGroup(Pixels p, int x, int baseY, Color32 face, Color32 glass)
        {
            for (var i = 0; i < 5; i++)
            {
                var left = x+i*22;
                var top = baseY+31+(i*19)%35;
                p.Rect(left,baseY,18,top-baseY,face);
                p.Rect(left+3,top,11,3,face);
                p.Rect(left+15,baseY,2,top-baseY,glass);
                for (var y = baseY+6; y < top-3; y += 7)
                    for (var column = 0; column < 3; column++)
                        if ((column+y+i)%4 != 0) p.Rect(left+3+column*4,y,2,2,glass);
            }
        }

        private static void MetroTrain(Pixels p)
        {
            var frame = Hex(0x263d4d);
            var shell = Hex(0x697e83);
            var window = Hex(0x344e5a);
            var light = Hex(0xb2bfaa);
            for (var car = 0; car < 3; car++)
            {
                var x = 333+car*54;
                p.Poly(frame,x,57,x,68,x+5,75,x+48,75,x+52,70,x+52,57);
                p.Poly(shell,x+2,60,x+2,68,x+7,72,x+47,72,x+50,68,x+50,60);
                p.Rect(x+2,59,48,2,Hex(0x447376));
                for (var pane = 0; pane < 5; pane++)
                    p.Rect(x+6+pane*8,65,6,4,pane==2 ? light : window);
                p.Line(x+20,61,x+20,70,frame);
                p.Line(x+27,61,x+27,70,frame);
                p.Rect(x+11,74,18,2,window);
            }
            p.Poly(shell,493,60,493,70,498,70,508,65,514,60);
            p.Poly(window,498,69,502,67,509,64,503,64);
            p.Line(509,61,513,61,light);
        }
    }
}
