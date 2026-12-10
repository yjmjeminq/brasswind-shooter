using UnityEngine;

namespace Brasswind
{
    public sealed partial class FlightHud
    {
        private Texture2D selectionShade;
        private static readonly Color Deck = new(.035f, .065f, .085f);
        private static readonly Color ActiveTab = new(.10f, .17f, .19f);
        private static readonly Color IdleTab = new(.065f, .105f, .13f);

        private void Selection()
        {
            if (session.PilotCount == 0) return;
            var pilot = session.SelectedPilot;
            var right = pilot.infoOnRight;
            var canvas = new Rect(0, 0, ScreenFrame.Width, ScreenFrame.Height);
            if (pilot.departureArt != null)
                GUI.DrawTexture(canvas, pilot.departureArt, ScaleMode.ScaleAndCrop, false);
            else
                DrawFormation(pilot, right);

            DrawSelectionShade(right);
            var x = right ? 858f : 58f;
            var native = characterFont != null && !string.IsNullOrEmpty(pilot.nativeName);
            var font = native ? characterFont : null;
            Label(new Rect(x, 34, 370, 33), "BRASSWIND  /  YARD PATROL", 21, Text, bold: true);

            var identity = native ? $"{pilot.displayName}    /    {pilot.age}세" : $"Age {pilot.age}";
            Label(new Rect(x + 2, 164, 362, 32), identity, 20, Text, font: font);
            Label(new Rect(x - 3, 192, 391, 96), native ? pilot.nativeName : pilot.displayName,
                native ? 71 : 54, Text, bold: true, font: font);
            Label(new Rect(x + 3, 288, 365, 37), pilot.craftName, 28, pilot.accent, bold: true);
            Fill(new Rect(x + 3, 346, 42, 3), pilot.accent);
            var localBio = native && !string.IsNullOrEmpty(pilot.nativeDescription);
            Label(new Rect(x + 2, 366, 340, 67), localBio ? pilot.nativeDescription : pilot.description,
                17, Text, TextAnchor.UpperLeft, wrap: true, font: font);

            var kit = pilot.weapons;
            var shot = kit.shotLanes == 1 ? (native ? "집중 사격 / 좁은 부채꼴" : "Narrow spread")
                : (native ? "쌍열 사격 / 넓은 부채꼴" : "Twin wide spread");
            var charge = kit.chargePierces ? (native ? "관통 광창" : "Piercing lance")
                : (native ? "분산 탄막" : "Scatter burst");
            var bomb = kit.bombDamage > 60 ? (native ? "고출력 폭발" : "High damage")
                : (native ? "보호막 연장" : "Extended shield");
            LoadoutLine(x, 452, native ? "기본탄" : "SHOT", shot, pilot.accent, font);
            LoadoutLine(x, 484, native ? "차지" : "CHARGE", charge, pilot.accent, font);
            LoadoutLine(x, 516, native ? "폭탄" : "BOMB", bomb, pilot.accent, font);
            DrawPilotRoster(native);
        }

        private void LoadoutLine(float x, float y, string key, string value, Color accent, Font font)
        {
            Label(new Rect(x + 2, y, 82, 28), key, 15, accent, bold: true, font: font);
            Label(new Rect(x + 94, y, 260, 28), value, 17, Text, font: font);
        }

        private void DrawFormation(PilotData pilot, bool right)
        {
            // 교체용 장면이 비어도 현재 파일럿의 초상과 동료의 비행 자세로 출격 화면을 구성한다.
            Fill(new Rect(0, 0, 1280, 604), new Color(.025f, .055f, .09f, .31f));
            if (session.PilotCount > 1)
            {
                var partner = session.PilotAt((session.SelectedIndex + 1) % session.PilotCount);
                SpriteIn(new Rect(right ? 526 : 602, 132, 146, 105), partner.FlightSprite(0));
            }
            SpriteIn(new Rect(right ? 48 : 737, 26, 485, 574), pilot.Portrait(0));
        }

        private void DrawSelectionShade(bool right)
        {
            if (selectionShade == null)
            {
                // 글이 놓이는 쪽만 어둡게 한다. 반대쪽의 얼굴과 원화 채도는 그대로 둔다.
                const int width = 128;
                selectionShade = new Texture2D(width, 1, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var colors = new Color32[width];
                for (var i = 0; i < width; i++)
                {
                    var t = Mathf.InverseLerp(.22f, 1f, i / (width - 1f));
                    var alpha = Mathf.RoundToInt(235f * (1f - Mathf.SmoothStep(0, 1, t)));
                    colors[i] = new Color32(9, 20, 31, (byte)alpha);
                }
                selectionShade.SetPixels32(colors);
                selectionShade.Apply(false, true);
            }
            var area = new Rect(right ? 680 : 0, 0, 600, 605);
            GUI.DrawTextureWithTexCoords(area, selectionShade, right ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1));
        }

        private void DrawPilotRoster(bool native)
        {
            var font = native ? characterFont : null;
            Fill(new Rect(0, 604, 1280, 116), Deck);
            Fill(new Rect(0, 604, 1280, 1), Frame);
            Label(new Rect(50, 623, 171, 25), native ? "비행사 선택" : "SELECT PILOT", 19, Text, bold: true, font: font);
            var phone = ScreenFrame.Phone;
            if (!phone) Label(new Rect(51, 649, 170, 23), "1 / 2     ←  →", 16, Muted, font: font);

            for (var index = 0; index < session.PilotCount; index++)
            {
                var data = session.PilotAt(index);
                var tab = new Rect(230 + index * 258, 620, 242, 62);
                var active = index == session.SelectedIndex;
                var hover = tab.Contains(Event.current.mousePosition);
                Fill(tab, active || hover ? ActiveTab : IdleTab);
                if (active) Fill(new Rect(tab.x, tab.yMax - 3, tab.width, 3), data.accent);
                SpriteIn(new Rect(tab.x + 9, tab.y + 4, 43, 52), data.Portrait(0));
                SpriteIn(new Rect(tab.x + 151, tab.y + 4, 82, 50), data.FlightSprite(0));
                var name = native && !string.IsNullOrEmpty(data.nativeName) ? data.nativeName : data.displayName;
                Label(new Rect(tab.x + 62, tab.y + 6, 99, 48), name, native ? 20 : 16,
                    active ? Text : Muted, bold: active, font: font);
                if (MenuButton(phone ? new Rect(tab.x, 601, tab.width, 95) : tab)) session.Select(index);
            }

            var launch = new Rect(994, 620, 234, 62);
            Fill(launch, launch.Contains(Event.current.mousePosition) ? Text : Brass);
            var launchText = native ? "출격" : "LAUNCH";
            if (!phone) launchText += native ? "   [ Enter ]" : "   [ ENTER ]";
            Label(launch, launchText, 20, Deck, TextAnchor.MiddleCenter, true, font: font);
            if (MenuButton(phone ? new Rect(launch.x, 601, launch.width, 95) : launch)) session.BeginRun();
            var controls = native ? "이동  WASD / 방향키       사격  Z       X 누른 시간에 따라 차지 발사       C 폭탄       P 화력 · B 폭탄 보급"
                : "WASD / Arrows   Move        Z   Fire        Hold / release X   Charge        C   Bomb        P   Power up     B   Bomb refill";
            if (phone) controls = native ? "왼쪽 드래그 이동     자동 사격     차지는 손을 떼면 발사     P 화력 · B 폭탄 보급"
                : "Drag on the left to move     Auto fire     Hold and release CHARGE";
            Label(new Rect(50, 688, 1178, 27), controls, phone ? 17 : 14, Muted, font: font);
        }
    }
}
