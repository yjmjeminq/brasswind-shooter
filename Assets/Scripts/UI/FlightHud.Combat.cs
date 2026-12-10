using UnityEngine;

namespace Brasswind
{
    public sealed partial class FlightHud
    {
        private static readonly Color ConsoleInk = new(.035f, .064f, .085f, .97f);
        private static readonly Color BossInk = new(.14f, .073f, .085f, .96f);
        private static readonly Color InstrumentLine = new(.24f, .33f, .35f);

        private void CombatHud()
        {
            var stage = session.Director;
            var pilot = session.Pilot;
            var data = session.SelectedPilot;
            var native = characterFont != null;
            var font = native ? characterFont : null;
            var stageName = native && !string.IsNullOrEmpty(stage.Current.nativeName)
                ? stage.Current.nativeName : stage.Current.displayName;
            var accent = data.accent;
            Fill(new Rect(0, 0, 1280, 55), ConsoleInk);
            Fill(new Rect(0, 54, 1280, 1), InstrumentLine);
            Fill(new Rect(0, 0, 6, 54), Brass);
            Fill(new Rect(91, 8, 1, 38), InstrumentLine);
            Fill(new Rect(329, 8, 1, 38), InstrumentLine);
            Fill(new Rect(642, 8, 1, 38), InstrumentLine);
            Fill(new Rect(930, 8, 1, 38), InstrumentLine);
            Label(new Rect(18, 1, 66, 18), native ? "구역" : "SECTOR", 12, Muted, bold: true, font: font);
            Label(new Rect(17, 16, 70, 34), $"{stage.Number:00} / {stage.Count:00}", 19, Brass, bold: true);
            Label(new Rect(108, 5, 216, 43), stageName, native ? 24 : 20, Text, bold: true, font: font);
            SpriteIn(new Rect(344, 3, 47, 49), data.Portrait(pilot.HitsTaken));
            LoadoutCounter(404, native ? "목숨" : "LIVES", pilot.Lives, 3, pilot.Lives == 1 ? Red : accent, font);
            LoadoutCounter(526, native ? "폭탄" : "BOMBS", pilot.Bombs, data.weapons.startingBombs, Brass, font);
            var ready = pilot.ChargeFraction >= 1f;
            Label(new Rect(658, 8, 85, 38), ready ? (native ? "충전 완료" : "READY") : (native ? "충전" : "CHARGE"),
                14, ready ? accent : Muted, bold: ready, font: font);
            Meter(new Rect(749, 22, 155, 10), pilot.ChargeFraction, accent);
            for (var i = 1; i < 5; i++) Fill(new Rect(749 + 31 * i, 22, 1, 10), ConsoleInk);
            Label(new Rect(949, 7, 69, 39), native ? "점수" : "SCORE", 14, Muted, font: font);
            var phone = ScreenFrame.Phone;
            Label(new Rect(1020, 3, phone ? 152 : 232, 47), $"{session.Score:0000000}", 29, Text, TextAnchor.MiddleRight, true);

            if (session.State == RunState.Playing && stage.Phase == StagePhase.Boss && stage.Boss != null)
            {
                var boss = stage.Boss;
                var name = native && !string.IsNullOrEmpty(boss.NativeName) ? boss.NativeName : boss.DisplayName;
                Fill(new Rect(0, 55, 1280, 30), BossInk);
                Fill(new Rect(0, 55, 6, 30), Red);
                Label(new Rect(18, 55, 50, 29), "BOSS", 13, Red, bold: true);
                Label(new Rect(68, 55, 224, 29), name, 15, Text, bold: true, font: font);
                Meter(new Rect(295, 65, 816, 10), (float)boss.Health / boss.MaxHealth, Red);
                Fill(new Rect(566, 64, 2, 12), BossInk);
                Fill(new Rect(838, 64, 2, 12), BossInk);
                var status = boss.Entering ? (native ? "보스 접근" : "INBOUND")
                    : boss.Regrouping ? (native ? "재정비" : "REARMING")
                    : native ? $"단계  {boss.Phase} / 3" : $"PHASE  {boss.Phase} / 3";
                Label(new Rect(1118, 55, 135, 29), status,
                    14, Text, TextAnchor.MiddleRight, true, font: font);
            }

            Fill(new Rect(0, 690, 1280, 30), ConsoleInk);
            Fill(new Rect(0, 690, 1280, 1), InstrumentLine);
            Fill(new Rect(0, 691, 6, 29), accent);
            var callsign = native && !string.IsNullOrEmpty(data.nativeName) ? data.nativeName : data.displayName;
            var power = native ? "화력" : "PWR";
            Label(new Rect(20, 690, 475, 29), $"{callsign}   /   {data.craftName}      {power}  {pilot.PowerLevel}", 14, accent, bold: true, font: font);
            if (session.SupplyCue > 0f)
            {
                var message = session.StockWasFull ? "+750" : session.LastSupply == SupplyKind.Power
                    ? $"{power}  {pilot.PowerLevel}   +250" : native ? "폭탄 +1   +250" : "BOMB +1   +250";
                Fill(new Rect(30,95,189,36), ConsoleInk);
                Label(new Rect(36,95,176,36),message,20,Brass,TextAnchor.MiddleCenter,true,font:font);
            }
            if (session.DamageCue > 0f)
            {
                var warning = new Color(1f,.16f,.08f,Mathf.Clamp01(session.DamageCue/.38f)*.84f);
                Fill(new Rect(0,55,9,635), warning);
                Fill(new Rect(1271,55,9,635), warning);
                Fill(new Rect(0,682,1280,8), warning);
            }
            if (session.State != RunState.Playing || session.Paused) return;
            var edge = 1258f;
            if (Debug.isDebugBuild && !Application.isEditor)
                edge = ScreenFrame.Width - 142f * ScreenFrame.Width / Mathf.Max(1f, ScreenFrame.Fit(Screen.width, Screen.height).width);
            if (phone) DrawTouchControls(accent, native, font);
            else Label(new Rect(480, 690, edge - 480, 29),
                    native ? "Z 사격      X 차지      C 폭탄      Esc 일시정지" : "Z  FIRE     X  CHARGE     C  BOMB     ESC  PAUSE",
                    14, Muted, TextAnchor.MiddleRight, font: font);

            if (stage.Phase == StagePhase.Intro || stage.Phase == StagePhase.Transfer)
            {
                var entering = stage.Phase == StagePhase.Intro;
                var status = entering ? (native ? "작전 구역 진입" : "ENTERING SECTOR") : (native ? "작전 구역 확보" : "SECTOR SECURED");
                // 조우·전환 안내는 전장 중심과 발사선을 가리지 않는 하단에 둔다.
                Fill(new Rect(34, 481, 332, 94), ConsoleInk);
                Fill(new Rect(34, 481, 4, 94), entering ? Brass : accent);
                Label(new Rect(54, 489, 290, 28), $"{stage.Number:00}   /   {status}", 14, entering ? Brass : accent,
                    bold: true, font: font);
                Label(new Rect(52, 513, 305, 50), stageName, 29, Text, bold: true, font: font);
            }
        }

        private void DrawTouchControls(Color accent, bool native, Font font)
        {
            var controls = session.TouchControls;
            var ink = new Color(.035f, .07f, .09f, .72f);
            var pause = TouchFlightControls.PauseButton;
            Card(new Rect(pause.x + 12, 5, pause.width - 24, 43), ink, Frame);
            Fill(new Rect(pause.center.x - 10, 13, 6, 26), Text);
            Fill(new Rect(pause.center.x + 4, 13, 6, 26), Text);

            var charge = TouchFlightControls.ChargeButton;
            var bomb = TouchFlightControls.BombButton;
            Card(charge, ink, controls.Charging ? accent : Frame);
            Card(bomb, ink, session.Pilot.Bombs > 0 ? Brass : Frame);
            var chargeLabel = session.Pilot.ChargeFraction >= 1f ? (native ? "발사" : "RELEASE") : (native ? "차지" : "CHARGE");
            Label(charge, chargeLabel, 24, accent, TextAnchor.MiddleCenter, true, font: font);
            Label(bomb, native ? "폭탄" : "BOMB", 24, session.Pilot.Bombs > 0 ? Brass : Muted, TextAnchor.MiddleCenter, true, font: font);
            Meter(new Rect(charge.x + 15, charge.yMax - 16, charge.width - 30, 5), session.Pilot.ChargeFraction, accent);

            var origin = controls.Moving ? controls.StickOrigin : new Vector2(116, 603);
            var stick = origin + controls.StickOffset;
            Fill(new Rect(origin.x - 32, origin.y - 1, 64, 2), Muted);
            Fill(new Rect(origin.x - 1, origin.y - 32, 2, 64), Muted);
            Card(new Rect(stick.x - 10, stick.y - 10, 20, 20), ink, accent);
            Label(new Rect(540, 690, 708, 29), native ? "좌측 드래그 이동     자동 사격" : "DRAG TO MOVE     AUTO FIRE",
                17, Muted, TextAnchor.MiddleRight, font: font);
        }

        private void LoadoutCounter(float x, string title, int count, int capacity, Color accent, Font font)
        {
            Label(new Rect(x, 5, 96, 18), title, 12, Muted, bold: true, font: font);
            Label(new Rect(x, 20, 42, 30), count.ToString("00"), 23, Text, bold: true);
            var slots = Mathf.Clamp(capacity, 0, 6);
            for (var i = 0; i < slots; i++)
                Fill(new Rect(x + 36 + 8 * i, 33, 5, 7), i < count ? accent : InstrumentLine);
        }
    }
}
