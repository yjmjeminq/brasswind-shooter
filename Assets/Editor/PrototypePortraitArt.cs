using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        public static Sprite Portrait(int pilot, int damage)
        {
            var name = $"pilot_{pilot}_portrait_{damage}";
            if (PaintedPilotArt.HasSource(pilot, true))
                return SaveTexture(name, PaintedPilotArt.PortraitWidth, PaintedPilotArt.PortraitHeight,
                    200f, () => PaintedPilotArt.Portrait(pilot, damage), true);
            // 원화가 없는 코드 전용 사본에서도 기본 씬을 열 수 있다.
            return Save(name, 432, 520, 200f, pixels =>
            {
                var plate = new PilotInk(pixels, 2f);
                var yun = pilot == 0;
                var head = yun ? plate.At(61, 15, 1.05f, 1.03f, -3f) : plate.At(161, 17, -1.065f, 1.03f, 3f);
                HairBack(head, yun);
                if (yun) YunJacket(plate, damage);
                else SeoJacket(plate, damage);
                Face(head, yun, damage);
                if (yun) YunCollar(plate, damage);
                else SeoCollar(plate, damage);
            }, smooth: true, samples: 3);
        }

private static void YunJacket(PilotInk p, int damage)
        {
            const int ink = 0x344955, pearl = 0xdce8df, jade = 0x4ba39d, dark = 0x30475b;
            // 짧은 펄색 플라이트 셸. 팔은 비취색 방풍 패널, 몸판은 가벼운 원단으로 구분한다.
            p.Shape(pearl, "M 94 131 Q 84 133 75 140 L 47 150 Q 32 154 26 165 L 13 196 L 2 239 L -3 262 L 202 262 L 203 236 L 194 187 Q 193 162 177 153 L 145 139 L 135 131 Z", ink, 1.8f);
            p.Shape(0xa1bcc1, "M 35 160 Q 42 151 59 148 L 79 141 Q 70 149 61 159 L 50 178 L 39 204 L 29 207 Z");
            p.Shape(0xf6f4e9, "M 61 154 L 83 140 L 95 138 Q 93 149 103 158 L 114 165 L 96 185 L 71 202 Q 63 195 62 184 Q 65 200 74 208 L 56 223 L 51 211 L 53 174 Z");
            p.Shape(0xb5ccca, "M 79 181 Q 77 197 91 204 L 79 201 Q 87 212 105 215 L 88 216 L 102 226 L 88 221 L 74 210 L 66 210 L 65 202 Z");
            p.Shape(0xc8d9d7, "M 149 143 Q 171 147 183 163 L 177 183 L 165 200 L 166 226 L 173 242 L 145 243 L 139 220 L 147 188 L 137 170 Z");
            p.Shape(0xf3f2e6, "M 148 146 Q 167 150 176 159 L 172 166 L 154 175 L 143 169 Z");
            p.Shape(0x738f9f, "M 181 162 Q 191 168 193 190 L 202 231 L 199 256 L 187 258 L 178 229 L 178 202 L 170 190 Z", ink, 1.05f);
            p.Shape(0xaec4c8, "M 184 168 Q 189 174 190 189 L 193 198 L 186 196 L 181 179 Z");
            p.Shape(jade, "M 24 170 Q 32 153 48 151 L 62 156 L 51 172 L 43 191 L 36 199 L 30 220 L 12 238 L 5 240 L 10 211 Z", ink, 1.28f);
            p.Shape(0x7dd4be, "M 31 166 Q 40 156 48 155 L 56 158 L 47 166 L 39 170 L 28 189 L 25 189 Z");
            p.Shape(0x347f88, "M 49 176 Q 48 188 39 201 L 33 222 L 19 232 L 27 211 L 30 202 Z");
            p.Shape(dark, "M 13 216 L 29 207 L 27 216 L 20 225 L 16 240 L 31 227 L 36 215 L 48 207 Q 45 222 40 235 L 36 260 L 0 261 L 3 245 Z", ink, 1f);
            p.Shape(0xf5f5d8, "M 12 208 L 35 189 L 32 197 L 11 216 Z");
            p.Shape(0x86d7cd, "M 10 217 L 30 201 L 29 204 L 9 222 Z");
            p.Line(0xeef2de, .8f, "M 55 160 Q 43 176 40 186");
            p.Line(0x8daeb2, .8f, "M 161 179 L 150 199 L 149 213");
            p.Line(0xf7f9e8, 1.1f, "M 164 179 L 153 200");
            p.Shape(0x385461, "M 142 184 L 164 176 L 165 180 L 145 188 Z");
            p.Line(0xf5d5a2, 1.05f, "M 145 184 L 161 178.5");
            p.Shape(0xb6ac9e, "M 158 180 L 162 179 L 161 186 L 158 187 Z", ink, .55f);
            p.Shape(0x3c5464, "M 44 242 L 61 235 Q 112 245 167 225 L 174 236 L 173 251 L 163 260 L 41 260 Z", ink, 1.2f);
            p.Shape(0x71868d, "M 51 242 Q 112 252 169 233 L 170 237 Q 109 255 49 247 Z");
            p.Shape(0x72d6b6, "M 45 247 L 60 249 L 55 253 L 44 252 Z");
            p.Shape(0x27394c, "M 74 250 L 90 251 L 88 260 L 70 260 Z");
            p.Shape(0x4a5969, "M 133 247 L 149 243 L 153 260 L 133 260 Z");
            p.Shape(0xd3b58b, "M 100 244 L 118 243 L 120 251 L 102 253 Z", 0x526370, .85f);
            p.Shape(0x627177, "M 103 246 L 115 245 L 116 249 L 104 250 Z");
            p.Wash(88, 169, 25, 24, 0xfffaeb, .52f);
            p.Wash(143, 206, 24, 28, 0x92b9c6, .51f);
            p.Line(0x798f9f, .72f, "M 6 243 L 16 228 L 24 222");
            p.Line(0x798f9f, .62f, "M 177 202 Q 183 219 181 233");
            p.Line(0x87adaf, .62f, "M 63 165 Q 67 153 80 147");
            p.Line(0xa7bab9, .75f, "M 91 224 Q 104 229 116 224");
            p.Line(0xf5f4dd, .8f, "M 96 222 Q 106 224 115 220");
            p.Shape(0x50697b, "M 57 226 L 75 218 L 76.5 221.5 L 58.5 230 Z");
            p.Line(0xedcca5, .72f, "M 59 226.5 L 74 220");
            p.Shape(0xc4bd9d, "M 58 227 L 61 226 L 60 232 L 58 233 Z", 0x687c83, .55f);
            var patch = p.At(72, 175, .9f, .9f, -8);
            patch.Shape(0x466775, "M -3.5 -5 L 25 -5 L 27 -2 L 26 12 L -3.5 12 Z", 0x9cb2b1, .7f);
            HangangPatch(patch, 0xedf1d7);
            var badge = p.At(40, 172, .64f, .64f, 14);
            badge.Line(0xf7dfad, 1.5f, "M -8 3 L -1 -4 L 3 0 L 10 -6");
            badge.Line(0xe4f0d6, .85f, "M -8 7 L -1 0 L 3 4 L 10 -2");
            // 매듭 아래 옥패가 허리까지 오도록 짧은 현대식 고름을 단다.
            p.Line(0xab9073, 1.9f, "M 126 190 Q 136 209 132 221");
            p.Line(0xffdc9f, .66f, "M 127 192 Q 134 209 132 220");
            p.Shape(0x61b3a6, "M 132 217 L 137 223 L 134 230 L 129 229 L 127 223 Z", 0x4b737b, .8f);
            p.Shape(0xbbf0d0, "M 132 219 L 135 222 L 130 226 L 129 223 Z");
            p.Shape(0x67ab9f, "M 132 230 L 135 231 L 136 243 L 133 241 L 131 246 L 129 242 L 126 244 L 129 232 Z");
            if (damage > 0)
            {
                p.Shape(0x536571, "M 25 178 L 36 168 L 33 175 L 41 170 L 32 182 L 24 186 Z");
                p.Line(0xf6ca86, 1.5f, "M 24 185 L 31 181 L 36 175");
            }
            if (damage > 1)
            {
                p.Shape(0x63737a, "M 143 195 L 160 188 L 157 197 L 163 194 L 154 205 L 143 209 L 149 200 L 141 203 Z");
                p.Line(0xdfa267, 1.6f, "M 144 196 L 155 191 L 151 198");
            }
        }

        private static void YunCollar(PilotInk p, int damage)
        {
            p.Shape(0x293e52, "M 89 129 L 102 123 Q 110 134 123 139 L 137 127 L 145 132 L 146 144 L 129 164 L 114 168 L 88 149 Z", 0x4a5966, 1f);
            p.Shape(0x587380, "M 101 127 Q 107 135 123 142 L 119 146 Q 108 143 101 135 Z");
            p.Shape(0x81c8bb, "M 76 141 L 90 126 L 99 126 Q 99 137 112 147 L 119 151 L 113 163 L 92 154 Z", 0x546d78, 1f);
            p.Shape(0xedf0df, "M 85 137 L 94 128 L 97 128 Q 99 140 115 150 L 112 155 Q 98 148 90 139 Z");
            p.Shape(0x488f91, "M 138 132 L 149 136 L 154 143 L 137 158 L 119 177 L 103 197 L 96 201 L 99 190 L 115 166 Z", 0x45626b, .9f);
            p.Shape(0xe6eddb, "M 140 133 L 146 135 L 130 154 L 115 174 L 104 184 L 110 173 L 128 149 Z");
            p.Line(0xa9dec8, 1.2f, "M 149 140 L 130 160 L 113 181 L 102 194");
            Knot(p.At(124, 186, .85f, .85f), damage == 0 ? 0xcaa477 : 0xb68768, 0x8ad8c7);
            if (damage > 1) p.Shape(0xdeb787, "M 99 145 L 109 151 L 107 155 L 97 150 Z", 0x7b7067, .7f);
        }

        private static void SeoJacket(PilotInk p, int damage)
        {
            const int ink = 0x494452, orange = 0xf58a66, shadow = 0xbf6261, cream = 0xf4dfc3;
            p.Shape(orange, "M 76 134 Q 89 129 104 132 L 139 134 L 154 142 L 177 150 Q 191 158 197 177 L 208 223 L 216 259 L 3 261 L 7 218 Q 9 188 19 168 Q 29 155 48 149 Z", ink, 1.9f);
            p.Shape(0xffac85, "M 36 157 Q 48 148 66 146 L 80 140 L 93 145 L 100 162 L 81 182 L 57 188 L 44 206 L 30 203 Z");
            p.Shape(0xf99b76, "M 96 148 Q 114 150 135 142 L 152 146 L 163 157 Q 149 175 152 198 L 157 227 L 80 241 L 70 220 L 66 204 L 75 175 Z");
            p.Shape(shadow, "M 50 175 Q 49 199 65 211 L 54 208 Q 62 222 76 225 L 58 225 L 73 237 L 54 231 L 50 240 L 33 247 L 40 212 Z");
            p.Shape(0xffc093, "M 130 148 L 147 145 L 160 152 L 151 166 L 134 179 L 139 165 L 126 169 Z");
            p.Shape(0xcb6e68, "M 165 154 Q 183 163 191 187 L 203 230 L 200 251 L 183 255 L 169 226 L 158 193 Z", ink, .95f);
            p.Shape(0xedccaf, "M 167 156 Q 184 163 190 179 L 196 193 L 190 198 L 178 193 L 172 181 L 158 169 Z", ink, 1.05f);
            p.Shape(0xffe7c8, "M 170 159 Q 183 165 186 174 L 176 174 L 165 167 Z");
            p.Shape(0x465361, "M 181 193 L 197 198 L 202 215 L 200 223 L 190 215 Z");
            p.Shape(cream, "M 186 203 L 199 208 L 200 211 L 189 208 Z");
            p.Shape(0x46505d, "M 17 176 Q 26 158 43 155 L 52 163 L 41 181 L 29 193 L 17 212 L 9 209 Z", ink, 1.12f);
            p.Shape(0xdbbba7, "M 22 174 Q 32 160 42 159 L 46 163 L 38 169 L 30 172 L 21 184 Z");
            p.Shape(cream, "M 10 210 L 32 191 L 30 199 L 9 218 Z");
            p.Shape(0xf0bda2, "M 9 220 L 28 204 L 27 208 L 9 224 Z");
            p.Shape(0x494a5b, "M 6 237 L 28 220 L 24 232 L 34 226 L 33 240 L 25 259 L 1 260 Z");
            p.Shape(0x3d485a, "M 38 239 Q 78 246 112 239 L 158 225 L 170 234 L 172 252 L 162 260 L 33 260 Z", ink, 1.1f);
            p.Shape(0x74838b, "M 41 240 Q 93 251 159 229 L 165 233 Q 101 255 37 247 Z");
            p.Shape(0xe6aa8d, "M 105 239 L 122 236 L 126 244 L 109 249 Z", ink, .8f);
            p.Shape(0x57636e, "M 109 241 L 120 239 L 122 243 L 111 246 Z");
            p.Line(0xf8d7ae, 1.05f, "M 39 170 Q 30 177 25 189");
            p.Line(0xffbb8c, .85f, "M 58 211 Q 64 219 72 221");
            p.Line(0xbc7774, .78f, "M 118 212 Q 111 219 98 224");
            p.Wash(91, 177, 26, 27, 0xffcb9f, .55f);
            p.Wash(145, 213, 23, 28, 0xc57785, .44f);
            p.Line(0xf9c5a3, .7f, "M 52 162 Q 59 155 68 153");
            p.Line(0xd3807b, .68f, "M 65 184 Q 72 175 80 173");
            p.Line(0xfbb991, .7f, "M 62 198 Q 72 192 82 192");
            p.Line(0xca8387, .75f, "M 148 215 Q 142 225 131 228");
            p.Line(0xa3787d, .72f, "M 192 219 L 199 239 L 198 249");
            p.Shape(0xeaac8e, "M 140 218 L 158 205 L 159 208 L 142 222 Z", 0xb17879, .58f);
            p.Line(0xffdab3, .8f, "M 142 218 L 156.5 207.5");
            var patch = p.At(56, 209, .96f, .96f, -6);
            patch.Shape(0x504b5b, "M -4 -4 L 24 -4 L 27 -1 L 25 12 L -4 12 Z", 0xf4ceb1, .85f);
            RescuePatch(patch, 0xffe5c6);
            // 따로 채워 넣은 사선 웨빙과 작은 디지털 구조 무전기.
            p.Shape(0x606172, "M 144 146 L 151 149 L 121 190 L 94 231 L 87 233 L 88 224 L 112 185 Z", 0x57515e, .8f);
            p.Line(0xd4b099, .77f, "M 146 149 Q 124 178 106 207 L 91 228");
            p.Shape(0xe1b68d, "M 115 183 L 122 173 L 129 177 L 121 188 Z", ink, .66f);
            p.Shape(0x6d6570, "M 118 183 L 123 176 L 125 178 L 121 185 Z");
            p.Shape(0x43525d, "M 143 161 L 146 160 L 145 176 L 142 178 Z");
            p.Shape(0x3e515c, "M 132 177 L 148 172 L 154 183 L 149 202 L 134 206 L 129 195 Z", ink, 1.2f);
            p.Shape(damage > 0 ? 0xffad78 : 0xabded2, "M 133 181 L 146 177 L 148 181 L 135 185 Z");
            for (var i = 0; i < 3; i++) p.Line(0x95aaa8, .85f, $"M 136 {189 + i*3} L 146 {186 + i*3}");
            if (damage > 0)
            {
                p.Shape(0x765863, "M 178 169 L 188 173 L 193 183 L 187 180 L 183 185 L 179 179 Z");
                p.Line(0xffd2a0, 1.3f, "M 181 171 L 185 176 L 189 177");
            }
            if (damage > 1)
            {
                p.Shape(0x715361, "M 46 196 L 59 189 L 57 197 L 65 195 L 50 210 L 45 208 Z");
                p.Line(0xffcbab, 1.6f, "M 47 199 L 55 194 L 52 200");
            }
        }

        private static void SeoCollar(PilotInk p, int damage)
        {
            // 밝은 후드를 젖힌 짧은 바람막이. 접힌 안감이 턱선을 따라가되 얼굴을 덮지 않는다.
            p.Shape(0x424c5e, "M 75 128 L 89 123 Q 94 136 108 142 L 126 127 L 138 131 L 150 146 L 136 162 L 111 173 L 92 160 L 73 151 Z", 0x47404f, 1.15f);
            p.Shape(0x6a7483, "M 88 127 Q 94 139 107 145 L 103 151 Q 93 145 87 136 Z");
            p.Shape(0xe6c7af, "M 48 148 Q 55 133 72 127 L 85 125 L 92 138 L 108 151 L 102 160 Q 86 162 69 157 L 56 160 Z", 0x796b71, 1.14f);
            p.Shape(0xffebcf, "M 51 147 Q 64 133 79 130 L 84 130 L 89 140 L 100 150 Q 78 142 65 147 L 58 151 Z");
            p.Shape(0xf4aa81, "M 60 154 Q 77 147 98 155 L 99 158 Q 82 159 70 155 Z");
            p.Shape(0xf2d7b8, "M 127 130 L 138 132 L 151 142 L 160 149 Q 151 155 136 160 L 119 165 L 114 160 Z", 0x7a6b70, 1.1f);
            p.Shape(0xffebce, "M 130 133 L 139 135 L 153 146 L 143 146 L 129 153 L 120 158 Z");
            p.Line(0xf9ae80, 1.4f, "M 131 157 L 144 153 L 153 149");
            p.Line(0x8a6671, 2f, "M 102 158 L 94 177 L 85 212");
            p.Line(0xffce9b, .82f, "M 102 160 L 95 178 L 88 205");
            p.Shape(0xdaaa86, "M 94 173 L 98 174 L 96 181 L 93 182 Z", 0x685c65, .72f);
            Knot(p.At(68, 174, .62f, .62f), 0xc9977c, damage > 1 ? 0xbd7369 : 0xffc29d);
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
