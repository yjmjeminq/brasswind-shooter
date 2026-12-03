using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Portrait(int pilot, int damage)
        {
            return Save($"pilot_{pilot}_portrait_{damage}", 432, 520, 200f, pixels =>
            {
                var plate = new PilotInk(pixels, 2f);
                var yun = pilot == 0;
                var head = yun ? plate.At(61, 13, 1.02f, 1.02f, -3f) : plate.At(159, 16, -1.05f, 1.02f, 3f);
                HairBack(head, yun);
                if (yun) YunJacket(plate, damage);
                else SeoJacket(plate, damage);
                Face(head, yun, damage);
                if (yun) YunCollar(plate, damage);
                else SeoCollar(plate, damage);
            }, smooth: true, samples: 2);
        }

        private static void YunJacket(PilotInk p, int damage)
        {
            const int ink = 0x1b303e, jade = 0x518f8c, pale = 0xc8e4cf;
            // 짧은 저고리형 항공 재킷, 교차 여밈, 접힌 방수 원단과 분할된 소매.
            p.Shape(0x344c5a, "M 96 134 Q 82 134 72 143 L 43 153 Q 30 156 23 173 L 6 221 L -1 259 L 199 262 Q 201 242 200 218 L 193 176 Q 187 156 169 150 L 145 138 L 135 131 Z", ink, 2.4f);
            p.Shape(0x57747a, "M 36 163 Q 44 151 69 146 L 86 140 L 97 146 L 77 162 Q 59 164 47 180 L 35 204 L 21 198 Z");
            p.Shape(0x273e50, "M 69 153 Q 57 180 61 204 L 66 234 L 61 260 L 26 260 L 40 201 Q 49 172 69 153 Z");
            p.Shape(0x42636a, "M 80 149 Q 97 159 111 163 L 142 145 Q 162 153 176 162 L 159 191 L 163 225 L 177 260 L 63 260 Q 69 232 62 206 Q 59 172 80 149 Z");
            p.Shape(0x2b424e, "M 77 174 Q 83 193 107 201 Q 87 199 77 195 Q 84 209 99 216 L 79 210 L 81 219 Q 97 223 114 239 L 81 228 L 84 257 L 66 260 Q 71 232 65 210 Z");
            p.Shape(0x688981, "M 144 151 Q 162 155 169 163 L 161 175 Q 146 170 132 178 L 118 182 Z");
            p.Shape(0x385863, "M 174 155 Q 190 166 192 187 L 200 248 L 189 256 L 174 245 L 173 209 L 166 190 Z", ink, 1.25f);
            p.Shape(jade, "M 23 174 Q 31 157 46 156 L 55 162 L 43 182 L 34 185 L 30 197 L 19 201 Z", ink, 1.1f);
            p.Shape(0x82b9ac, "M 29 171 Q 36 161 45 159 L 49 162 L 39 168 L 31 180 L 26 182 Z");
            p.Shape(pale, "M 15 213 L 35 201 L 32 208 L 12 222 Z");
            p.Shape(0xa4b4a7, "M 14 222 L 30 212 L 29 215 L 13 226 Z");
            p.Shape(0x243b48, "M 3 251 L 39 230 L 37 239 L 21 251 L 32 249 L 28 258 L 1 260 Z");
            p.Line(0x88a49a, 1f, "M 47 163 Q 38 174 36 185");
            p.Line(0x213948, 1f, "M 36 203 Q 36 214 43 219");
            p.Line(0x98afa0, .8f, "M 48 169 Q 36 189 37 195");
            p.Shape(0x223844, "M 139 187 L 160 182 L 162 189 L 142 196 Z", 0x263947, .85f);
            p.Line(0xb9c5b2, 1f, "M 140 188 L 158 184");
            p.Shape(0xc5af7e, "M 154 186 L 157 185 L 156 192 L 153 193 Z");
            p.Shape(ink, "M 70 247 L 161 238 L 167 252 L 164 259 L 69 259 Z");
            p.Line(0x9ea895, 1f, "M 75 250 L 158 242");
            p.Shape(0xbd9868, "M 109 246 L 126 244 L 128 254 L 111 256 Z", 0x2b3b44, 1.1f);
            p.Shape(0x354955, "M 112 248 L 124 247 L 125 252 L 113 254 Z");
            // 매듭에서 내려오는 비취 노리개.
            p.Line(0xa87952, 2.3f, "M 130 200 Q 138 218 132 232");
            p.Line(0xecd7a4, .8f, "M 130 202 Q 136 216 132 229");
            p.Shape(0x66b6a4, "M 132 224 Q 141 230 134 237 Q 124 233 132 224 Z", 0x224b50, 1f);
            p.Shape(0x6eaca0, "M 132 236 Q 135 238 136 251 L 133 249 L 132 254 L 130 249 L 127 251 Q 128 242 132 236 Z");
            p.Wash(85, 169, 24, 26, 0x7daba1, .36f);
            p.Wash(155, 210, 22, 36, 0x1e394d, .44f);
            p.Line(0x749290, .85f, "M 79 203 Q 84 208 92 211");
            p.Line(0xa0aea0, .75f, "M 43 186 Q 47 173 55 168");
            p.Line(0x283e4d, 1.2f, "M 147 218 Q 141 228 131 232");
            var plate = p.At(78, 181, .93f, .93f, -8);
            plate.Shape(0x2b4852, "M -4 -5 L 25 -5 L 27 -2 L 26 12 L -4 12 Z", 0x90b2a5, .9f);
            HangangPatch(plate, 0xc5d8bb);
            var shoulder = p.At(40, 172, .8f, .8f, 20);
            shoulder.Line(0xccb386, 1.3f, "M -8 3 L -2 -3 L 4 1 L 10 -5");
            shoulder.Line(0xd8d7b1, .75f, "M -8 6 L -2 0 L 4 4 L 10 -2");
            if (damage > 0)
            {
                p.Shape(0x483e42, "M 25 180 L 36 170 L 32 177 L 40 174 L 30 184 L 23 186 Z");
                p.Line(0xf2c388, 1.8f, "M 23 186 L 30 183 L 34 179");
            }
            if (damage > 1)
            {
                p.Shape(0x3d363c, "M 143 193 L 163 186 L 158 201 L 148 206 L 152 198 L 140 202 Z");
                p.Line(0xdd995d, 2f, "M 144 195 L 157 190 L 155 197");
            }
        }

        private static void YunCollar(PilotInk p, int damage)
        {
            p.Shape(0x1b313e, "M 90 129 L 100 124 Q 108 139 126 146 L 144 130 L 151 136 L 137 159 L 117 172 L 86 150 Z", 0x22323c, 1.3f);
            p.Shape(0x73a49b, "M 91 131 L 97 127 Q 106 141 126 149 L 118 158 L 97 146 Z");
            p.Shape(0xd4dfc9, "M 98 127 L 102 126 Q 110 139 129 145 L 125 151 Q 111 147 101 137 Z");
            p.Shape(0x497d79, "M 144 134 L 151 140 Q 137 160 125 178 L 110 203 L 99 212 L 100 202 L 117 170 Z", 0x29434b, 1f);
            p.Shape(0xe5e3c8, "M 145 135 L 149 137 Q 134 157 120 178 L 112 189 L 107 192 Q 118 170 130 154 Z");
            p.Line(0x92baaa, 1f, "M 150 144 Q 135 165 123 183 L 111 202");
            Knot(p.At(128, 193, .87f, .87f), damage == 0 ? 0xc8a377 : 0xb78563, 0x8ad1be);
            if (damage > 1)
                p.Shape(0xe6c38c, "M 103 143 L 113 149 L 111 155 L 101 149 Z", 0x7a5e50, .9f);
        }

        private static void SeoJacket(PilotInk p, int damage)
        {
            const int ink = 0x352f3d, orange = 0xe88a54, shadow = 0x954e48;
            p.Shape(0xaf6250, "M 83 132 Q 97 130 123 135 L 148 137 L 177 150 Q 190 156 195 174 L 210 230 L 216 260 L 0 261 L 6 211 Q 11 174 29 159 L 58 145 Z", ink, 2.5f);
            p.Shape(orange, "M 67 144 L 82 138 Q 101 155 125 153 L 148 142 L 165 148 L 179 163 L 160 197 L 162 230 L 171 260 L 41 260 Q 47 235 38 208 Q 36 177 51 161 Z");
            p.Shape(0xdb7855, "M 38 161 L 59 149 L 66 158 Q 53 170 51 184 L 40 204 L 30 233 L 9 228 Q 13 185 25 173 Z");
            p.Shape(0x884b46, "M 55 180 Q 54 201 68 212 L 56 209 Q 62 221 80 225 L 55 222 L 65 240 L 82 247 L 56 249 L 50 258 L 39 260 L 42 224 L 38 205 Z");
            p.Shape(0x874c47, "M 162 155 Q 175 163 182 179 L 198 228 L 209 256 L 186 260 L 171 239 L 162 202 L 153 185 Z");
            p.Shape(0xca7051, "M 173 154 Q 190 160 194 177 L 204 210 L 195 223 L 181 206 L 170 179 Z", 0x794749, 1.25f);
            p.Shape(0x313f4c, "M 20 179 L 39 160 L 50 160 L 45 174 L 35 182 L 26 199 L 12 207 Z", ink, 1.1f);
            p.Shape(0xced1b8, "M 13 211 L 33 197 L 34 204 L 12 220 Z");
            p.Shape(0x818e90, "M 12 221 L 32 207 L 31 211 L 10 226 Z");
            p.Shape(0x343f4b, "M 170 162 L 184 166 L 194 184 L 193 193 L 183 188 L 174 176 Z", ink, 1.2f);
            p.Shape(0xe2d7b2, "M 179 190 L 197 197 L 200 205 L 182 199 Z");
            p.Shape(0xbebba7, "M 182 202 L 201 209 L 202 213 L 183 206 Z");
            p.Shape(0x2d3a47, "M 72 199 L 101 204 L 119 203 L 116 209 L 72 208 Z", 0x503e40, .9f);
            p.Line(0xeac995, 1.2f, "M 75 201 L 100 206 L 114 205");
            p.Shape(0x384550, "M 44 245 Q 88 253 164 237 L 168 253 Q 111 262 44 258 Z", ink, 1f);
            p.Shape(0xd1a373, "M 101 248 L 117 246 L 120 256 L 102 258 Z", 0x2b3743, 1.2f);
            p.Shape(0x33434b, "M 104 250 L 115 248 L 116 254 L 105 256 Z");
            p.Line(0xf4ae74, 1.4f, "M 39 169 Q 27 183 25 189");
            p.Line(0x9a564c, 1.1f, "M 62 237 Q 77 243 91 240");
            p.Wash(84, 184, 26, 42, 0xffb17c, .41f);
            p.Wash(53, 222, 23, 24, 0x764e59, .37f);
            p.Line(0xce8868, .9f, "M 118 228 Q 103 229 96 236");
            p.Line(0xf1aa7e, .8f, "M 180 184 Q 185 195 185 205");
            var badge = p.At(59, 217, 1f, 1f, -4);
            badge.Shape(0x43525a, "M -4 -4 L 24 -4 L 26 -2 L 25 12 L -4 12 Z", 0xf4ce96, 1f);
            RescuePatch(badge, 0xe8dcb6);
            // 가슴의 휴대 무전기와 음량 노브.
            p.Shape(0x283946, "M 140 167 L 145 166 L 143 185 L 139 187 Z");
            p.Shape(0x334954, "M 128 184 L 149 179 L 156 196 L 149 217 L 126 220 L 122 201 Z", 0x293641, 1.5f);
            p.Shape(damage > 0 ? 0xeb9e62 : 0xa1d9ca, "M 127 190 L 146 186 L 148 191 L 129 195 Z");
            for (var line = 0; line < 4; line++)
                p.Line(0x7a9290, 1f, $"M 129 {200+line*3} L 144 {197+line*3}");
            if (damage > 0)
            {
                p.Shape(0x68484a, "M 182 172 L 190 177 L 194 187 L 187 183 L 183 187 L 180 181 Z");
                p.Line(0xffc58c, 1.4f, "M 182 174 L 187 179 L 190 179");
            }
            if (damage > 1)
            {
                p.Shape(0x654347, "M 50 199 L 62 194 L 59 202 L 66 201 L 52 213 L 48 209 Z");
                p.Line(0xf5bea0, 2f, "M 50 203 L 58 199 L 54 205");
            }
        }

        private static void SeoCollar(PilotInk p, int damage)
        {
            p.Shape(0x303f4b, "M 74 125 L 87 125 Q 91 143 108 149 L 125 130 L 137 131 L 148 144 L 139 162 L 120 171 L 93 166 L 71 150 Z", 0x302e39, 1.8f);
            p.Shape(0xf0a66d, "M 72 127 L 79 125 L 89 142 L 107 153 L 99 161 L 80 149 Z");
            p.Shape(0xcdd1b7, "M 74 129 L 76 128 L 85 141 L 96 149 L 92 152 L 80 142 Z");
            p.Shape(0xc17a56, "M 126 132 L 137 136 L 144 145 L 136 155 L 114 168 L 110 164 Z");
            p.Line(0xffcb8d, 1.2f, "M 130 135 L 137 142 L 133 147");
            p.Line(0x61484a, 3.2f, "M 104 160 L 90 186 L 86 233");
            p.Line(0xe4b184, 1f, "M 105 162 L 92 187 L 88 232");
            p.Shape(0xc4bca6, "M 91 178 L 95 180 L 93 187 L 89 188 Z", 0x3d4147, .8f);
            Knot(p.At(65, 178, .75f, .75f), 0xe7ae66, damage > 1 ? 0xb36a51 : 0xf1cc90);
        }

        private static void Knot(PilotInk p, int brass, int enamel)
        {
            p.Line(0x493e47, 3.8f, "M -7 0 Q -8 -6 -3 -4 L 5 3 Q 9 7 10 2 Q 11 -4 6 -3 L -2 4 Q -7 8 -8 4 Z");
            p.Line(brass, 2f, "M -7 0 Q -8 -6 -3 -4 L 5 3 Q 9 7 10 2 Q 11 -4 6 -3 L -2 4 Q -7 8 -8 4 Z");
            p.Shape(enamel, "M 1 -3 L 4 0 L 1 4 L -2 0 Z", 0x4a4c4a, .9f);
        }

        // 작은 직조 명찰의 '한강'과 '구조'를 글꼴 파일 없이 자수 선으로 그린다.
        private static void HangangPatch(PilotInk p, int thread)
        {
            p.Line(thread, 1f, "M 2 -1 L 5 -1");
            p.Line(thread, 1f, "M 0 1 L 7 1");
            p.Oval(3.5f, 4, 2.2f, 1.65f, -1, thread, 1f);
            p.Line(thread, 1f, "M 9 -1 L 9 6");
            p.Line(thread, 1f, "M 9 2 L 11 2");
            p.Line(thread, 1f, "M 2 7 L 2 9 L 10 9");
            p.Line(thread, 1f, "M 14 0 L 19 0 L 19 5");
            p.Line(thread, 1f, "M 21 -1 L 21 5");
            p.Line(thread, 1f, "M 21 2 L 23 2");
            p.Oval(18.7f, 7.7f, 3f, 1.75f, -1, thread, 1f);
        }

        private static void RescuePatch(PilotInk p, int thread)
        {
            p.Line(thread, 1.2f, "M 0 0 L 8 0 L 8 4");
            p.Line(thread, 1.2f, "M -1 6 L 10 6");
            p.Line(thread, 1.2f, "M 5 6 L 5 10");
            p.Line(thread, 1.2f, "M 13 0 L 22 0");
            p.Line(thread, 1.2f, "M 18 1 L 13 5");
            p.Line(thread, 1.2f, "M 18 1 L 22 5");
            p.Line(thread, 1.2f, "M 18 5 L 18 9");
            p.Line(thread, 1.2f, "M 12 9 L 23 9");
        }
    }
}
