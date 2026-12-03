namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static UnityEngine.Sprite PilotFigure(int pilot, int damage, int frame = 0)
        {
            var name = $"pilot_{pilot}_flight_{damage}" + (frame == 0 ? "" : $"_pose_{frame}");
            if (PaintedPilotArt.HasSource(pilot, false))
                return SaveTexture(name, PaintedPilotArt.FlightWidth, PaintedPilotArt.FlightHeight,
                    PaintedPilotArt.FlightPixelsPerUnit, () => PaintedPilotArt.Flight(pilot, damage, frame), true);
            return Save(name, 400, 312, 168f, pixels =>
            {
                var p = new PilotInk(pixels, 2f);
                var wind = frame == 1 ? 1f : frame == 2 ? -1f : 0f;
                if (pilot == 0) YunInFlight(p, damage, wind);
                else SeoInFlight(p, damage, wind);
            }, smooth: true, samples: 3);
        }

        private static void YunInFlight(PilotInk p, int damage, float wind)
        {
            const int edge = 0x192b3c, jacket = 0x318c90, piping = 0x81d8bc;
            var tails = p.At(77, 75, 1f, 1f, wind * 5f);
            // 저고리의 뒤자락, 바람을 받는 고름, 보조 추진구를 서로 다른 깊이에 둔다.
            tails.Shape(0x2b5d69, "M 15 -5 C -5 2 -19 15 -36 15 Q -52 17 -66 8 Q -52 30 -24 23 Q -43 35 -57 32 Q -43 44 -17 32 L 21 10 Z", edge, 1.8f);
            tails.Shape(piping, "M 0 4 Q -26 26 -55 17 Q -42 27 -24 23 Q -9 20 11 7 Z");
            tails.Line(0xb9d7ba, 1f, "M -46 28 Q -32 31 -16 21");
            var farLeg = p.At(88, 84, 1f, 1f, wind * 3f);
            farLeg.Shape(0x2a4355, "M -4 -7 Q 4 -10 11 -3 Q 12 4 1 13 L -18 25 Q -24 29 -30 26 L -53 19 L -58 13 L -53 7 L -29 13 L -14 1 Z", edge, 2f);
            farLeg.Shape(0x536c79, "M -20 16 L -31 19 L -50 13 L -52 15 L -29 23 L -20 23 Z");
            farLeg.Shape(0x253848, "M -51 7 L -59 5 L -65 10 L -73 7 L -81 3 Q -85 4 -82 9 L -73 18 L -60 23 L -51 18 Z", edge, 1.6f);
            farLeg.Line(0xa2ccbf, 1.5f, "M -79 10 L -71 16 L -60 19");
            var nearLeg = p.At(88, 84, 1f, 1f, -wind * 3.5f);
            nearLeg.Shape(0x344c60, "M 0 -7 Q 9 -12 17 -3 L 28 8 Q 33 15 28 20 L 9 34 L -4 43 L -15 40 L -14 33 L 10 13 L -2 7 Z", edge, 2.3f);
            nearLeg.Shape(0x546a78, "M 8 -4 Q 18 -4 25 9 L 20 14 L 10 9 L -1 4 Z");
            nearLeg.Shape(0x6d868c, "M 23 12 Q 29 10 29 17 L 24 22 L 17 22 L 17 18 Z", edge, 1f);
            nearLeg.Line(0xa6beba, 1f, "M 22 15 L 26 14");
            nearLeg.Shape(0x253c4e, "M -12 31 L -3 36 L 3 35 L -3 45 L -19 53 L -31 53 L -39 50 Q -42 47 -36 44 L -26 44 L -21 39 Z", edge, 1.7f);
            nearLeg.Shape(0x4e6c77, "M -11 34 L -6 37 L -21 47 L -33 48 L -26 45 Z");
            nearLeg.Line(piping, 1.7f, "M -37 49 L -28 51 L -18 50 L -7 44");

            // 배기구가 달린 등짐을 조준선 뒤에 둔다.
            p.Shape(0x36515c, "M 84 48 L 99 52 L 98 68 L 80 83 L 54 87 L 47 79 L 54 70 L 71 65 Z", edge, 2f);
            p.Shape(0x97a89c, "M 83 52 L 92 53 L 86 61 L 70 69 L 60 71 L 64 66 Z");
            p.Shape(0x527579, "M 55 69 L 71 65 L 69 77 L 57 83 L 47 81 L 45 76 Z", edge, 1.4f);
            p.Shape(0x60bcb3, "M 49 74 L 42 74 L 33 79 L 40 79 L 25 85 L 45 82 L 52 78 Z");
            p.Shape(0xc3f1d3, "M 49 75 L 38 79 L 43 79 L 38 81 L 50 78 Z");
            p.Oval(75, 69, 7, 7, 0x263b46, 0xc5a46e, 1.5f);
            p.Oval(75, 69, 3.5f, 3.5f, piping);
            var hair = p.At(96, 23, .267f, .267f, 5f);
            HairBack(hair, true);
            var ribbon = p.At(101, 31, 1f, 1f, wind * 6f);
            ribbon.Shape(0x323a57, "M 3 -2 C -7 -13 -16 -12 -27 -7 Q -39 -1 -49 -9 Q -41 4 -27 1 Q -33 8 -46 5 Q -38 16 -23 8 C -11 1 -5 4 1 5 Z", edge, 1.2f);
            ribbon.Line(0x8293a8, .76f, "M -39 5 Q -28 8 -20 1");
            ribbon.Shape(0x79c7c8, "M -4 -5 Q -14 -11 -25 -5 L -22 -5 L -28 -1 Q -15 -7 -6 -2 Z");
            ribbon.Shape(0x8bcdbc, "M -1 -1 L -12 -6 L -24 -4 L -17 -2 L -9 -2 L -19 3 L -9 2 Z");
            p.Shape(0x416572, "M 99 48 Q 110 44 116 53 L 119 59 L 139 46 L 145 48 L 145 54 L 122 71 L 113 72 L 101 65 Z", edge, 1.65f);
            p.Shape(0xadb9a7, "M 132 52 L 139 47 L 145 47 L 147 50 L 141 56 L 136 58 Z", edge, 1f);
            p.Shape(0x547279, "M 141 49 L 144 45 L 145 41 Q 146 39 147 41 L 147 45 L 152 43 Q 154 43 153 45 L 150 48 L 153 48 Q 154 49 152 50 L 146 54 L 141 54 Z", edge, 1.1f);
            p.Line(0xcde2c9, 1f, "M 144 48 L 147 46 L 150 45");
            p.Shape(jacket, "M 99 47 Q 108 47 113 54 L 117 68 L 106 81 L 94 92 Q 82 93 72 88 L 78 80 L 81 67 L 86 54 Z", edge, 2.2f);
            p.Shape(0x367485, "M 84 63 L 92 69 L 88 79 L 97 86 L 90 89 L 76 87 L 82 78 Z");
            p.Shape(0xe1ebe0, "M 90 53 Q 101 47 109 53 L 111 62 L 99 80 L 86 86 L 82 83 L 88 70 Z", 0x587b84, .8f);
            p.Shape(0xaecbc8, "M 87 75 L 94 71 L 91 80 L 99 75 L 94 82 L 84 85 Z");
            p.Shape(piping, "M 87 55 L 98 50 L 100 53 L 91 59 L 87 68 L 83 68 Z");
            p.Shape(0x609d9b, "M 97 52 L 103 47 L 112 53 L 109 58 L 99 73 L 88 82 L 89 78 L 102 59 Z", edge, .9f);
            p.Line(0xf8f1d8, 1.25f, "M 108 54 L 104 59 L 96 71");
            p.Shape(0x354a58, "M 75 81 L 86 84 L 100 78 L 106 79 L 103 85 L 90 92 L 73 88 Z", edge, 1.2f);
            p.Line(0xb4c7b3, 1.25f, "M 78 84 L 87 87 L 98 82");
            Face(hair, true, damage);
            p.Shape(0x568e87, "M 102 55 L 107 52 L 111 57 L 104 67 L 99 70 L 100 65 Z", edge, 1f);
            // 장갑 발사구는 모든 비행 프레임에서 피벗 오른쪽 0.84 월드 단위에 머문다.
            p.Shape(jacket, "M 105 58 Q 111 53 117 58 L 123 67 L 135 72 L 138 78 L 132 83 L 115 77 L 106 71 Z", edge, 1.8f);
            p.Shape(0xe7eadb, "M 109 58 Q 116 57 121 65 L 119 68 L 114 68 L 107 64 Z");
            p.Line(0x88d8c1, 1.2f, "M 108 64 L 114 68 L 118 69");
            p.Shape(0x495c67, "M 126 68 L 136 70 L 142 75 L 139 83 L 128 81 L 124 76 Z", edge, 1.4f);
            p.Shape(0xc8b98f, "M 138 70 L 147 73 L 149 77 L 145 81 L 137 81 L 133 77 Z", edge, 1.2f);
            p.Shape(0x497a80, "M 144 71 L 151 70 L 157 74 L 166 74 L 171 77 L 170 80 L 154 80 L 151 83 L 143 80 Z", edge, 1.5f);
            p.Shape(0xc8e7d3, "M 150 72 L 155 75 L 168 76 L 170 78 L 154 77 L 148 75 Z");
            p.Shape(0x334a57, "M 142 78 L 148 77 L 151 80 L 149 84 L 143 84 L 139 81 Z", edge, .9f);
            p.Line(0xa6bdb0, .95f, "M 142 80 L 146 82 L 149 81");
            p.Line(0x73968f, .8f, "M 128 73 L 131 75 L 130 77");
            p.Line(0xb0986f, 1.1f, "M 89 89 Q 86 99 78 104");
            p.Shape(0x85c8b3, "M 77 102 L 80 104 L 77 109 L 74 106 Z", edge, .8f);
            p.Line(0xc3aa81, .8f, "M 76 108 L 70 114");
            p.Oval(170.5f, 78, 2.4f, 2.2f, 0xd8ffe6, 0x406e74, .8f);
            CoreAndWear(p, damage, true);
        }

        private static void SeoInFlight(PilotInk p, int damage, float wind)
        {
            const int edge = 0x322e3d, copper = 0xe88a54, shade = 0xac5149, cream = 0xf1d6ac;
            var far = p.At(89, 89, 1f, 1f, wind * 3f);
            far.Shape(0x354653, "M -5 -7 Q 7 -10 13 0 L 15 13 Q 15 18 9 22 L -16 28 L -36 31 L -43 25 L -38 20 L -15 15 L -4 10 L -8 1 Z", edge, 2f);
            far.Shape(0x536571, "M -3 -2 Q 9 1 9 11 L 3 14 L -2 7 Z");
            far.Shape(0x343e4b, "M -35 18 L -45 19 L -54 14 L -61 13 Q -66 16 -61 21 L -50 31 L -37 32 L -31 26 Z", edge, 1.6f);
            far.Line(0xbba087, 1.4f, "M -59 19 L -49 28 L -40 29");
            var near = p.At(86, 88, 1f, 1f, -wind * 3.5f);
            near.Shape(0x404e5d, "M 1 -6 Q 20 -10 32 0 L 43 13 Q 46 20 38 25 L 10 45 L 0 45 L -7 39 L -4 34 L 20 17 L 4 10 Z", edge, 2.1f);
            near.Shape(0x657480, "M 8 -2 Q 23 -3 32 5 L 38 13 L 32 16 L 16 9 L 8 9 Z");
            near.Shape(0x829095, "M 33 10 L 40 14 L 40 20 L 34 25 L 26 21 L 25 17 Z", edge, 1f);
            near.Line(cream, 1.4f, "M 32 14 L 37 16");
            near.Shape(0x34404e, "M -4 30 L 8 38 L 11 38 L 5 48 L -10 57 L -26 59 Q -31 57 -26 52 L -17 48 L -11 39 Z", edge, 1.8f);
            near.Shape(0x697074, "M -2 35 L 4 38 L -7 47 L -16 51 L -10 44 Z");
            near.Line(0xe8ac77, 1.6f, "M -26 56 L -11 54 L 2 46");

            var flap = p.At(83, 79, 1f, 1f, wind * 4f);
            flap.Shape(shade, "M 11 -5 Q -5 0 -22 10 Q -36 16 -46 12 Q -38 29 -17 24 L 8 16 L 20 5 Z", edge, 1.6f);
            flap.Shape(copper, "M -35 17 Q -20 16 -4 7 L 5 8 Q -5 17 -20 20 Z");
            p.Shape(0x4d515c, "M 69 52 Q 77 43 88 49 L 99 59 L 89 78 L 73 88 L 54 88 L 45 79 L 46 65 L 56 59 Z", edge, 2f);
            p.Shape(0xbb8158, "M 50 65 Q 62 56 74 59 L 84 67 L 79 80 L 60 83 L 49 77 Z", edge, 1.4f);
            p.Oval(63, 71, 13, 12, 0x414754, 0xc9905f, 2.1f);
            p.Oval(63, 71, 8, 7.5f, 0x293e4b, 0xe9ba77, 1.1f);
            p.Oval(63, 71, 3, 3, 0xe8ac65);
            for (var i = 0; i < 4; i++)
                p.At(63, 71, 1f, 1f, i * 90).Line(0xe3aa71, 1f, "M 4 -3 L 8 -4");
            p.Shape(0xe1a26c, "M 54 79 Q 40 80 23 92 L 39 87 L 30 95 L 53 85 Z");
            p.Shape(0xffdaa0, "M 52 80 L 36 88 L 51 83 Z");

            // 뒷팔과 앞팔이 제각기 위·아래 발사구를 받친다.
            p.Shape(shade, "M 101 55 Q 111 48 119 52 L 130 58 L 146 53 L 150 57 L 145 62 L 128 69 L 111 66 L 103 64 Z", edge, 1.8f);
            p.Shape(0x5d666d, "M 137 54 L 148 50 L 155 53 L 155 59 L 146 63 L 140 62 Z", edge, 1.2f);
            p.Shape(copper, "M 92 46 Q 102 44 111 53 Q 119 67 114 82 L 107 93 L 87 99 L 76 92 L 80 80 L 78 65 Q 81 53 92 46 Z", edge, 2.2f);
            p.Shape(shade, "M 82 61 L 93 66 L 88 77 L 95 86 L 87 95 L 78 91 L 82 81 Z");
            p.Shape(0xfb9c7b, "M 87 54 Q 97 47 106 51 L 108 57 L 96 69 L 87 71 L 84 62 Z");
            p.Shape(cream, "M 86 53 Q 93 46 99 46 L 103 50 L 101 54 L 93 54 L 84 62 L 81 61 Z");
            p.Shape(0x636171, "M 89 58 L 93 55 L 103 78 L 102 84 L 98 84 Z", edge, .7f);
            p.Line(0xffc8a0, .75f, "M 91 58 L 98 75");
            p.Shape(0x53616a, "M 82 84 L 91 87 L 104 81 L 112 80 L 110 87 L 94 96 L 79 94 Z", edge, 1.25f);
            p.Line(cream, 1f, "M 81 87 L 92 90 L 105 84");

            var head = p.At(92, 21, .29f, .29f, 1f);
            HairBack(head, false);
            Face(head, false, damage);
            p.Shape(0x776f78, "M 92 53 L 97 49 L 108 54 L 114 51 L 113 57 L 105 64 L 96 61 Z", edge, 1f);
            p.Shape(0xffe3bf, "M 89 52 L 96 48 L 102 53 L 108 55 L 103 59 L 97 57 Z");
            p.Shape(copper, "M 106 57 Q 115 53 121 63 L 128 77 L 144 88 L 142 94 L 135 96 L 116 85 L 107 72 Z", edge, 2f);
            p.Shape(0xffb091, "M 108 59 Q 116 55 122 65 L 122 69 L 116 69 L 110 65 Z");
            p.Shape(0xf6dec3, "M 112 65 L 119 66 L 123 70 L 120 73 L 115 70 Z");
            p.Shape(0x4f5963, "M 130 79 L 142 85 L 151 91 L 148 98 L 140 99 L 129 92 L 125 85 Z", edge, 1.4f);
            p.Line(cream, 1.4f, "M 132 83 L 143 90");
            p.Line(0x9a9e91, .8f, "M 135 85 L 136 89 L 140 92");
            p.Shape(0xb68e6d, "M 145 90 L 155 90 L 161 94 L 160 100 L 150 102 L 144 97 Z", edge, 1.3f);
            p.Shape(0xa77556, "M 150 52 L 157 49 L 165 52 L 172 56 L 172 60 L 164 61 L 157 58 L 149 60 Z", edge, 1.5f);
            p.Shape(0xb98257, "M 151 91 L 160 89 L 165 93 L 172 95 L 173 100 L 163 101 L 158 99 L 151 101 Z", edge, 1.6f);
            // 두 주먹의 손가락과 장갑 등판 바깥쪽에 공명 레일을 분리해 배치한다.
            p.Shape(0x485362, "M 151 54 Q 152 51 156 52 L 161 55 L 162 58 L 158 60 L 150 58 Z", edge, .9f);
            p.Line(0xd0b795, 1f, "M 153 55 L 157 57 L 160 56");
            p.Shape(0x4d5763, "M 151 95 L 156 93 L 163 96 L 164 99 L 160 102 L 153 101 Z", edge, .9f);
            p.Line(0xd9ba91, 1f, "M 154 97 L 158 99 L 162 98");
            p.Shape(0xaf7d57, "M 161 52 L 165 49 L 174 51 L 178 55 L 175 59 L 169 60 L 170 57 L 174 55 L 169 53 L 164 55 Z", edge, 1.05f);
            p.Shape(0xb88660, "M 160 96 L 165 92 L 173 93 L 178 97 L 175 101 L 166 103 L 163 101 L 172 99 L 174 97 L 169 95 L 164 98 Z", edge, 1.05f);
            p.Line(0xf2d19c, 1f, "M 166 50 L 172 52 L 175 54");
            p.Line(0xf6d09a, 1f, "M 165 94 L 170 93 L 175 96");
            p.Line(0xf6c98d, 1.1f, "M 87 67 L 91 64 L 94 66");
            p.Line(0xeac396, 1.1f, "M 94 87 L 93 91 L 89 92");
            p.Oval(170.5f, 58, 2.5f, 2.4f, 0xffedbd, 0x835c52, .8f);
            p.Oval(170.5f, 98, 2.5f, 2.4f, 0xffedbd, 0x835c52, .8f);
            CoreAndWear(p, damage, false);
        }

        private static void CoreAndWear(PilotInk p, int damage, bool yun)
        {
            // 허리 장비의 발광 중심은 비행 이미지의 피벗이자 실제 피격 중심이다.
            p.Oval(100, 78, 5.2f, 5.2f, 0x263643, 0xc09869, 1f);
            p.Oval(100, 78, 3.4f, 3.4f, yun ? 0x70cdbd : 0xe9a965);
            p.Oval(100, 78, 1.55f, 1.55f, 0xffefd3);
            if (damage > 0)
            {
                p.Shape(0x443b46, "M 61 66 L 70 63 L 68 69 L 73 68 L 64 76 L 60 73 Z");
                p.Line(0xf3be77, 1.4f, "M 62 71 L 67 67 L 66 71");
            }
            if (damage > 1)
            {
                p.Shape(0x4b3a40, "M 81 81 L 92 78 L 88 84 L 92 83 L 85 91 L 76 90 Z");
                p.Line(0xfa9d5b, 1.6f, "M 79 87 L 86 82 L 85 86");
                p.Oval(72, 67, 2.3f, 1.7f, 0xffbd71);
            }
        }
    }
}
