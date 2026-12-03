using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        // 두 사람의 머리 뒤 윤곽과 매듭은 몸 뒤에, 얼굴과 앞머리는 옷깃 앞에 그린다.
        private static void HairBack(PilotInk p, bool yun)
        {
            var deep = yun ? 0x182535 : 0x38272f;
            var mid = yun ? 0x344654 : 0x65404a;
            if (yun)
            {
                p.Shape(deep, "M 24 49 C 14 43 4 46 1 61 C -2 84 4 113 -11 134 Q -1 133 5 124 Q 1 142 -12 153 C 10 147 21 127 23 107 Q 22 126 16 134 C 36 119 38 78 32 57 Z", PilotInk.Edge, 1.8f);
                p.Shape(mid, "M 17 54 C 1 72 15 99 2 125 C 16 114 19 84 25 73 Q 25 62 17 54 Z");
                p.Line(0x637282, 1.1f, "M 13 64 C 4 86 13 104 2 126");
                p.Shape(0x74c7b8, "M 14 49 Q 21 43 31 48 L 32 55 Q 20 51 14 57 Z", 0x203c46);
            }
            else
            {
                p.Shape(deep, "M 38 30 C 20 24 1 28 -1 44 Q -9 53 -4 65 Q -9 76 1 87 Q 11 103 27 96 C 35 94 37 77 44 66 Z", 0x2b2833, 1.9f);
                p.Shape(mid, "M 27 33 C 12 31 0 40 1 50 Q 11 39 23 43 C 12 46 4 56 7 65 Q 18 51 34 51 Z");
                p.Line(0x986453, 1.35f, "M 1 70 C -2 60 5 47 17 44");
                p.Line(0x976653, 1.15f, "M 8 84 Q 8 72 16 65");
                p.Shape(0xd09b63, "M -6 57 L 28 42 L 31 44 L -4 62 Z", 0x46363d, .7f);
                p.Oval(-4, 60, 3.2f, 3.2f, 0xf2c998, 0x4a3941, .9f);
            }
            p.Shape(deep, "M 13 62 C 4 34 15 12 37 4 C 62 -8 90 0 101 18 C 116 34 113 59 103 77 Q 100 93 103 103 Q 95 97 93 91 Q 91 105 84 109 L 43 121 C 33 120 15 105 12 89 Q 12 99 7 100 Q 10 82 13 62 Z", 0x202431, 1.7f);
        }

        private static void Face(PilotInk p, bool yun, int damage)
        {
            var skin = yun ? 0xe9b293 : 0xd9a080;
            var light = yun ? 0xf6cfb5 : 0xf1c1a1;
            var warm = yun ? 0xd49581 : 0xbf826d;
            var shade = yun ? 0xaf756c : 0x9e655d;
            var line = yun ? 0x624b50 : 0x64474a;
            var deep = yun ? 0x1e2938 : 0x3b2932;
            p.Shape(skin, "M 37 90 Q 45 106 41 122 L 30 135 Q 53 153 75 131 L 77 125 Q 67 116 69 100 Z", line, 1.55f);
            p.Shape(shade, "M 40 101 Q 55 119 67 118 L 71 124 Q 58 120 49 129 L 39 134 Q 45 119 40 101 Z");
            p.Shape(light, "M 65 117 Q 66 133 57 137 Q 69 132 73 127 Z");
            p.Shape(skin, yun
                ? "M 29 37 C 40 19 73 10 92 26 Q 101 38 99 54 Q 97 61 99 68 C 101 78 95 87 91 92 Q 86 102 74 110 Q 70 114 66 111 C 52 105 37 94 31 82 Q 22 78 22 69 Q 20 56 28 53 Z"
                : "M 26 37 C 39 20 75 13 92 28 Q 101 40 98 55 Q 97 63 99 70 C 99 80 95 89 89 96 Q 84 105 73 111 Q 68 114 62 111 Q 42 103 30 86 Q 20 81 21 69 Q 19 59 27 55 Z", line, 1.18f);
            p.Wash(69, 59, 30, 34, light, .82f);
            p.Wash(69, 84, 15, 21, light, .70f);
            p.Shape(warm, "M 28 56 C 32 55 33 68 36 78 Q 41 92 58 101 Q 66 106 73 107 L 81 103 Q 74 111 70 112 Q 57 108 47 99 Q 34 89 30 81 L 26 75 Z");
            p.Shape(warm, "M 39 40 Q 47 31 64 28 Q 60 38 50 45 Q 59 42 65 37 L 64 44 Q 47 46 39 54 L 35 59 Z");
            p.Wash(74, 62, 6, 11, warm, .55f);
            p.Shape(warm, "M 78 62 Q 78 68 83 74 L 87 77 Q 86 79 83 79 L 80 80 Q 85 81 89 78 Q 90 77 88 76 Q 82 70 78 62 Z");
            p.Line(shade, .8f, "M 77 79 Q 79 78 81 79");
            p.Line(0xf9d6b7, 1.05f, "M 84 75 L 87 77");
            p.Wash(55, 76, 24, 12, yun ? 0xe09987 : 0xc78978, .59f);
            p.Wash(62, 72, 15, 6, 0xf8d2b2, .46f);
            p.Wash(75, 38, 20, 13, 0xffdcc4, .50f);
            p.Wash(76, 101, 19, 10, 0xf7c0a4, .39f);
            p.Wash(39, 92, 13, 17, yun ? 0x9b8188 : 0x986a73, .41f);
            p.Shape(warm, "M 32 57 C 22 49 17 58 20 70 Q 23 81 31 82 Q 35 79 34 74 Z", line, 1.3f);
            p.Shape(shade, "M 23 64 Q 22 57 27 60 Q 32 62 31 69 Q 26 66 27 72 Q 24 74 24 69 Q 27 66 23 64 Z");
            p.Line(light, 1f, "M 22 59 Q 26 56 29 61");
            EyeInk(p.At(41, 57, 1f, yun ? .83f : .78f, yun ? -2f : 3f), yun);
            EyeInk(p.At(78, 55.2f, .67f, .75f, -3f), yun);
            p.Shape(deep, yun
                ? "M 38 52 Q 48 43 62 46 L 69 50 Q 58 48 51 48 L 40 53 Z"
                : "M 39 51 Q 48 46 57 44 L 68 47 L 66 50 Q 54 48 45 52 Z");
            p.Shape(deep, "M 79 48 Q 86 43 96 44 L 97 46 Q 86 46 80 50 Z");
            p.Line(shade, .7f, "M 43 55 Q 54 49 63 52");
            p.Shape(yun ? 0xb97676 : 0xaa6a69, yun
                ? "M 65 91 Q 71 89 75 88 Q 77 89 79 88 L 85 87 Q 82 92 76 93 Q 70 94 65 91 Z"
                : "M 64 90 Q 71 90 75 88 Q 77 89 80 88 L 87 86 Q 82 92 75 93 Q 70 94 64 90 Z");
            p.Line(line, .8f, yun ? "M 65 91 Q 72 92 77 90 Q 82 90 85 88"
                : "M 65 90 Q 71 92 77 90 Q 83 89 87 86");
            p.Line(light, .9f, "M 71 94 Q 77 95 81 92");
            p.Line(0xe8a7a0, .8f, "M 72 92 Q 76 93 79 91");
            if (!yun)
            {
                p.Oval(60, 75, .9f, .7f, line);
                p.Oval(63, 73.2f, .7f, .6f, shade);
                p.Oval(67, 75, .7f, .65f, shade);
            }
            if (yun) YunFringe(p);
            else SeoFringe(p, damage);

            if (yun)
            {
                p.Oval(27.5f, 79, 2.7f, 3.6f, 0xedbc73, 0x39434a, .9f);
                p.Line(0xc99359, 1.6f, "M 28 82 Q 27 90 29 93");
                p.Shape(0x8ee1d2, "M 29 91 L 32 96 L 29 101 L 26 96 Z", 0x355759, .9f);
            }
            else
            {
                p.Oval(26, 73, 7.2f, 9, 0x283441, 0x201f2b, 1.3f);
                p.Oval(26, 72, 4.8f, 6.3f, 0x778084);
                p.Line(0xf0b473, 1.4f, "M 23 70 Q 26 66 29 70");
                p.Line(0x342f3d, 2f, "M 28 80 Q 35 92 55 91");
                p.Oval(56, 91, 3.3f, 1.6f, 0x414353);
            }
        }

        private static void EyeInk(PilotInk p, bool yun)
        {
            p.Shape(0xf7e5d2, "M -1 3 Q 8 -5 16 -3 Q 22 -2 26 1 Q 16 8 7 7 Q 2 6 -1 3 Z");
            p.Shape(yun ? 0x4b655e : 0x79513e, "M 11 -2 Q 16 -4 20 -1 Q 22 3 19 5 Q 16 8 12 6 Q 9 4 11 -2 Z");
            p.Oval(15.6f, 1.4f, 2.5f, 3.4f, 0x292b32);
            p.Shape(yun ? 0x91aa85 : 0xc49668, "M 12 4 Q 16 7 20 3 Q 18 7 14 6 Z");
            p.Shape(0x302c38, "M -4 0 L -1 1 Q 6 -6 15 -5 Q 23 -4 27 1 Q 20 -2 15 -2 Q 7 -2 1 4 Z");
            p.Line(0x8b625c, .9f, "M 4 6 Q 8 8 12 7");
            p.Oval(15, -.5f, 1.25f, 1.05f, 0xfff3dc);
            p.Oval(19, 3, .55f, .55f, 0xf8dbc3);
            p.Line(0x54434b, .7f, "M 1 1 L -1 -1");
            p.Line(0x54434b, .65f, "M 3 0 L 2 -2");
        }

        private static void YunFringe(PilotInk p)
        {
            const int ink = 0x202c3c, mid = 0x344959, blue = 0x536879;
            p.Shape(ink, "M 8 64 C 0 38 12 12 35 3 Q 64 -8 83 6 Q 106 9 109 31 Q 112 47 105 58 Q 106 40 95 30 Q 92 40 80 46 Q 86 37 84 28 Q 77 43 56 49 Q 63 42 65 35 Q 53 49 38 54 Q 34 65 34 77 Q 30 73 28 66 Q 27 82 34 94 Q 21 87 19 69 Q 15 83 16 89 Q 6 79 8 64 Z", 0x182331, 1.55f);
            p.Shape(mid, "M 11 48 C 13 24 30 10 48 8 Q 72 3 83 15 Q 71 11 57 19 Q 36 24 23 46 Q 31 34 44 30 Q 25 43 19 65 L 15 73 Q 13 63 14 54 Z");
            p.Shape(mid, "M 37 45 C 51 33 63 15 81 14 Q 70 17 64 29 Q 54 43 37 50 Z");
            p.Shape(blue, "M 20 29 Q 33 12 56 11 Q 43 14 34 22 Q 27 23 20 29 Z");
            p.Shape(blue, "M 49 28 Q 64 13 80 15 Q 66 16 58 24 Z");
            p.Line(0x7b949c, .9f, "M 22 25 Q 38 10 53 11");
            p.Line(0x445969, 1.4f, "M 72 38 Q 83 26 85 17 Q 101 19 106 38");
            p.Line(0x587182, .9f, "M 15 57 Q 18 40 29 32");
            p.Line(0x172b38, 1.05f, "M 30 15 Q 46 3 59 5");
            p.Shape(0xbda278, "M 13 41 L 31 27 L 33 28 L 16 45 Z", 0x213d46, .75f);
            p.Line(0xf4d9a7, .85f, "M 16 41 L 30 29");
            p.Shape(0x73b9b0, "M 13 45 L 21 37 L 22 39 L 15 47 Z");
            p.Line(0x687c89, .85f, "M 34 18 C 43 12 53 9 63 10");
            p.Line(0x415868, .9f, "M 26 55 Q 28 38 43 28");
            p.Line(0x607483, .75f, "M 61 37 C 70 28 72 21 80 19");
            p.Shape(0x2c3c4c, "M 75 21 C 72 38 64 48 59 53 Q 72 47 78 30 Z");
            p.Line(0x677786, .7f, "M 76 24 Q 72 40 63 48");
            p.Wash(45, 17, 30, 10, 0x7a8891, .20f);
        }

        private static void SeoFringe(PilotInk p, int damage)
        {
            const int dark = 0x3b2b36, mid = 0x6c4750, warm = 0x996858;
            p.Shape(dark, "M 11 66 C 6 47 11 27 25 16 Q 28 5 48 3 C 69 -5 86 5 98 17 Q 110 27 106 47 Q 105 36 97 31 Q 93 43 78 49 Q 84 40 82 35 Q 73 44 59 46 Q 68 38 69 33 Q 60 41 43 47 Q 34 54 32 69 L 27 63 L 25 75 Q 16 70 15 61 L 13 72 Z", 0x2f2730, 1.55f);
            p.Shape(mid, "M 20 41 Q 24 20 42 16 Q 34 18 30 27 Q 47 15 62 14 Q 51 17 42 26 Q 67 13 80 22 Q 58 21 44 37 Q 32 42 25 54 Q 26 45 31 38 Z");
            p.Shape(mid, "M 57 11 Q 75 4 87 14 Q 99 23 97 34 Q 89 21 77 19 Q 64 16 57 11 Z");
            p.Line(warm, 1.3f, "M 19 42 Q 25 25 38 21");
            p.Line(0xa47a63, 1f, "M 47 23 Q 64 14 75 18");
            p.Line(0x82585b, 1.2f, "M 31 50 Q 36 40 49 34");
            p.Line(0x78505a, 1f, "M 87 16 Q 102 26 101 38");
            // 머리 위로 올린 두 개의 독립된 구조용 고글 렌즈.
            p.Line(0x302e3a, 6f, "M 12 57 Q 28 24 50 15 Q 76 4 99 18");
            p.Line(0xc38452, 1.6f, "M 13 54 Q 30 23 48 18");
            p.Shape(0x9fa8a1, "M 32 21 Q 36 13 57 10 L 64 14 Q 63 22 51 28 Q 39 32 34 29 Z", 0x3c3638, 1.7f);
            p.Shape(0x476478, "M 36 21 Q 43 14 56 13 L 60 15 Q 57 22 47 25 Q 40 28 36 26 Z");
            p.Shape(0xa4d1cc, "M 38 20 Q 47 15 54 15 L 45 21 L 38 23 Z");
            p.Shape(0x9fa8a1, "M 66 12 Q 78 8 87 13 L 91 17 L 88 22 Q 77 22 68 18 Z", 0x3c3638, 1.5f);
            p.Shape(0x536b7c, "M 70 13 Q 80 11 86 15 L 88 17 L 86 19 L 72 17 Z");
            p.Line(0xb38269, .85f, "M 33 36 Q 39 29 50 24");
            p.Line(0x875b61, .9f, "M 50 41 Q 64 31 69 26");
            p.Shape(0x493441, "M 84 28 Q 88 36 75 50 Q 91 45 91 31 Z");
            p.Line(0x98655f, .75f, "M 87 31 Q 87 40 80 45");
            p.Wash(44, 23, 27, 9, 0xbd886f, .21f);
            if (damage > 0) p.Line(0xffe0af, 1.4f, "M 42 19 L 47 21 L 45 24 L 50 23");
        }
    }
}
