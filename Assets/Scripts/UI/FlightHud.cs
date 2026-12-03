using System;
using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed class FlightHud : MonoBehaviour
    {
        [SerializeField] private ShooterSession session;
        [SerializeField] private Font interfaceFont;

        private static readonly Color Ink = new(0.032f, 0.062f, 0.09f, 0.97f);
        private static readonly Color Panel = new(0.063f, 0.112f, 0.15f, 0.97f);
        private static readonly Color Frame = new(0.26f, 0.36f, 0.40f);
        private static readonly Color Text = new(0.94f, 0.96f, 0.91f);
        private static readonly Color Muted = new(0.65f, 0.73f, 0.74f);
        private static readonly Color Brass = new(0.98f, 0.75f, 0.42f);
        private static readonly Color Red = new(1f, 0.42f, 0.36f);
        private GUIStyle label;
        private GUIStyle button;
        private readonly Dictionary<Sprite, Mesh> spriteMeshes = new();
        private Material spriteMaterial;
        private Font characterFont;
        private Font systemCharacterFont;

        public void Render()
        {
            if (label == null)
            {
                characterFont = ResolveCharacterFont();
                label = new GUIStyle(GUI.skin.label) { font = interfaceFont, padding = new RectOffset() };
                button = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 17 };
            }

            var frame = ScreenFrame.Fit(Screen.width, Screen.height);
            Fill(new Rect(0f, 0f, Screen.width, frame.y), Color.black);
            Fill(new Rect(0f, frame.yMax, Screen.width, Screen.height - frame.yMax), Color.black);
            Fill(new Rect(0f, frame.y, frame.x, frame.height), Color.black);
            Fill(new Rect(frame.xMax, frame.y, Screen.width - frame.xMax, frame.height), Color.black);

            var old = GUI.matrix;
            var scale = frame.width / ScreenFrame.Width;
            GUI.matrix = Matrix4x4.TRS(frame.position, Quaternion.identity, new Vector3(scale, scale, 1f));
            if (session.State == RunState.Selection) Selection();
            else
            {
                if (session.BombFlash > 0f && session.State == RunState.Playing)
                {
                    var tint = session.BombTint;
                    tint.a = session.BombFlash * 0.44f;
                    Fill(new Rect(0, 0, 1280, 720), tint);
                }

                CombatHud();
                if (session.State == RunState.GameOver || session.State == RunState.Clear || session.Paused) Result();
            }
            GUI.matrix = old;
        }

        private void OnGUI()
        {
            if (session != null) Render();
        }

        private void Selection()
        {
            Fill(new Rect(0, 0, 1280, 720), new Color(0.016f, 0.028f, 0.045f, 0.60f));
            Fill(new Rect(84, 62, 61, 4), Brass);
            Label(new Rect(84, 75, 650, 76), "BRASSWIND", 68, Text, bold: true);
            Label(new Rect(88, 152, 600, 32), "YARD PATROL", 22, Brass, bold: true);
            Label(new Rect(890, 99, 300, 31), "SELECT PILOT", 23, Text, TextAnchor.MiddleRight, true);
            Label(new Rect(740, 137, 450, 26), "1 / 2 or  ← / →", 17, Muted, TextAnchor.MiddleRight);

            for (var index = 0; index < session.PilotCount; index++)
                PilotCard(index, new Rect(88 + index * 565, 214, 536, 322));

            Label(new Rect(89, 577, 770, 31), "WASD / Arrows  Move      Z  Fire      Hold / release X  Charge      C  Bomb", 17, Muted);
            if (Action(new Rect(916, 564, 275, 58), "LAUNCH   [ ENTER ]", Brass)) session.BeginRun();
        }

        private void PilotCard(int index, Rect rect)
        {
            var data = session.PilotAt(index);
            var selected = index == session.SelectedIndex;
            var accent = selected ? data.accent : Frame;
            Card(rect, selected ? Panel : Ink, accent);
            Fill(new Rect(rect.x, rect.y, rect.width, 4), accent);

            var portraitBox = new Rect(rect.x + 12, rect.y + 14, 208, rect.height - 28);
            Fill(portraitBox, new Color(0.036f, 0.072f, 0.10f));
            SpriteIn(new Rect(portraitBox.x + 14, portraitBox.y + 16, portraitBox.width - 28, 218), data.Portrait(0));
            SpriteIn(new Rect(portraitBox.x + 58, portraitBox.y + 231, 92, 49), data.FlightSprite(0));

            var x = rect.x + 241;
            var native = characterFont != null && !string.IsNullOrEmpty(data.nativeName);
            Label(new Rect(x, rect.y + 16, 275, 45), native ? data.nativeName : data.displayName, 34, Text,
                bold: true, font: native ? characterFont : null);
            var identity = native ? $"{data.displayName}   ·   {data.age}세" : $"Age {data.age}";
            Label(new Rect(x, rect.y + 63, 270, 25), identity, 16, Muted, font: native ? characterFont : null);
            Label(new Rect(x, rect.y + 92, 275, 26), data.craftName, 19, data.accent, bold: true);
            var localBio = native && !string.IsNullOrEmpty(data.nativeDescription);
            Label(new Rect(x, rect.y + 121, 269, 53), localBio ? data.nativeDescription : data.description,
                16, Text, TextAnchor.UpperLeft, wrap: true, font: localBio ? characterFont : null);
            Fill(new Rect(x, rect.y + 177, 261, 1), Frame);
            var kit = data.weapons;
            Label(new Rect(x, rect.y + 186, 261, 25), kit.shotLanes == 1 ? "Jade gauntlet  +  narrow spread" : "Twin resonators  +  wide spread", 15, Text);
            Label(new Rect(x, rect.y + 215, 261, 25), kit.chargePierces ? "Charge  •  Piercing lance" : "Charge  •  Scatter burst", 15, Text);
            Label(new Rect(x, rect.y + 244, 261, 25), kit.bombDamage > 60 ? "Bomb  •  High damage" : "Bomb  •  Extended shield", 15, Text);
            if (GUI.Button(rect, GUIContent.none, GUIStyle.none)) session.Select(index);
        }

        private void CombatHud()
        {
            var stage = session.Director;
            var pilot = session.Pilot;
            var accent = session.SelectedPilot.accent;
            Fill(new Rect(0, 0, 1280, 55), Ink);
            Fill(new Rect(0, 54, 1280, 1), Frame);
            Label(new Rect(21, 8, 352, 38), $"STAGE {stage.Number:00} / {stage.Count:00}   {stage.Current.displayName}", 18, Brass, bold: true);
            SpriteIn(new Rect(344, 3, 47, 49), session.SelectedPilot.Portrait(pilot.HitsTaken));
            Label(new Rect(398, 8, 124, 38), $"LIVES  {pilot.Lives:00}", 17, Text, bold: true);
            Label(new Rect(519, 8, 132, 38), $"BOMBS  {pilot.Bombs:00}", 17, Text, bold: true);
            var ready = pilot.ChargeFraction >= 1f;
            Label(new Rect(661, 8, 88, 38), ready ? "READY" : "CHARGE", 15, ready ? accent : Muted,
                bold: ready);
            Meter(new Rect(749, 21, 138, 13), pilot.ChargeFraction, accent);
            Label(new Rect(923, 8, 334, 38), $"SCORE   {session.Score:0000000}", 22, Text, TextAnchor.MiddleRight, true);

            if (session.State == RunState.Playing && stage.Phase == StagePhase.Boss && stage.Boss != null)
            {
                var boss = stage.Boss;
                Fill(new Rect(0, 55, 1280, 30), Ink);
                Label(new Rect(21, 55, 277, 29), boss.DisplayName, 15, Red, bold: true);
                Meter(new Rect(295, 65, 816, 10), (float)boss.Health / boss.MaxHealth, Red);
                Fill(new Rect(566, 65, 2, 10), Ink);
                Fill(new Rect(838, 65, 2, 10), Ink);
                Label(new Rect(1124, 55, 132, 29), $"PHASE  {boss.Phase} / 3", 14, Text, TextAnchor.MiddleRight, true);
            }

            var footer = new Rect(0, 690, 1280, 30);
            Fill(footer, Ink);
            Fill(new Rect(0, 690, 1280, 1), Frame);
            var data = session.SelectedPilot;
            var native = characterFont != null && !string.IsNullOrEmpty(data.nativeName);
            Label(new Rect(20, 690, 475, 29), $"{(native ? data.nativeName : data.displayName)}  /  {data.craftName}",
                14, accent, bold: true, font: native ? characterFont : null);
            if (session.State != RunState.Playing || session.Paused) return;

            var footerRight = 1258f;
            if (Debug.isDebugBuild && !Application.isEditor)
            {
                // 개발 빌드 표식은 창 픽셀 크기가 일정하므로 가상 좌표로 환산한다.
                var viewport = ScreenFrame.Fit(Screen.width, Screen.height);
                footerRight = ScreenFrame.Width - 142f * ScreenFrame.Width / Mathf.Max(1f, viewport.width);
            }
            Label(new Rect(480, 690, footerRight - 480, 29), "Z  FIRE     X  CHARGE     C  BOMB     ESC  PAUSE", 14, Muted, TextAnchor.MiddleRight);

            if (stage.Phase == StagePhase.Intro) Banner($"STAGE {stage.Number:00}", stage.Current.displayName, Brass);
            if (stage.Phase == StagePhase.Transfer) Banner("SECTOR SECURED", "Proceeding to the next stage", accent);
        }

        private void Result()
        {
            Fill(new Rect(0, 55, 1280, 635), new Color(0.015f, 0.025f, 0.037f, 0.70f));
            Card(new Rect(367, 210, 546, 298), Panel, Frame);
            var won = session.State == RunState.Clear;
            var heading = session.Paused ? "PAUSED" : won ? "PATROL COMPLETE" : "GAME OVER";
            var accent = session.Paused || won ? Brass : Red;
            Label(new Rect(383, 231, 514, 65), heading, 42, accent, TextAnchor.MiddleCenter, true);
            Label(new Rect(383, 299, 514, 42), $"SCORE   {session.Score:0000000}", 24, Text, TextAnchor.MiddleCenter);
            if (Action(new Rect(418, 364, 444, 49), session.Paused ? "RESUME   [ ESC ]" : "RESTART   [ ENTER / R ]", accent))
            {
                if (session.Paused) session.TogglePause();
                else session.BeginRun();
            }
            if (Action(new Rect(418, 426, 444, 42), "PILOT SELECT   [ TAB ]", Muted)) session.OpenSelection();
        }

        private void Banner(string heading, string subtitle, Color accent)
        {
            var box = new Rect(348, 279, 584, 130);
            Card(box, Ink, accent);
            Label(new Rect(360, 290, 560, 50), heading, 34, accent, TextAnchor.MiddleCenter, true);
            Label(new Rect(360, 342, 560, 47), subtitle, 28, Text, TextAnchor.MiddleCenter);
        }

        private bool Action(Rect rect, string value, Color accent)
        {
            Card(rect, rect.Contains(Event.current.mousePosition) ? new Color(0.12f, 0.20f, 0.24f) : Ink, accent);
            button.normal.textColor = accent;
            button.hover.textColor = button.active.textColor = Text;
            return GUI.Button(rect, value, button);
        }

        private static void Card(Rect rect, Color background, Color border)
        {
            Fill(rect, border);
            Fill(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), background);
        }

        private static void Meter(Rect rect, float fraction, Color color)
        {
            Fill(rect, Frame);
            if (fraction > 0f)
                Fill(new Rect(rect.x + 1, rect.y + 1, (rect.width - 2) * Mathf.Clamp01(fraction), rect.height - 2), color);
        }

        private void SpriteIn(Rect box, Sprite sprite)
        {
            if (sprite == null || Event.current.type != EventType.Repaint) return;
            var size = sprite.rect.size;
            var scale = Mathf.Min(box.width / size.x, box.height / size.y);
            var destination = new Rect(box.center - size * (scale * .5f), size * scale);
            // 원본 메시와 UV를 그대로 그려 창 배율과 아틀라스 패킹에 관계없이 같은 실루엣을 유지한다.
            if (!spriteMeshes.TryGetValue(sprite, out var mesh))
            {
                var vertices = sprite.vertices;
                mesh = new Mesh
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    vertices = Array.ConvertAll(vertices, point => (Vector3)point),
                    uv = sprite.uv,
                    colors32 = Array.ConvertAll(vertices, _ => (Color32)Color.white),
                    triangles = Array.ConvertAll(sprite.triangles, index => (int)index)
                };
                spriteMeshes.Add(sprite, mesh);
            }
            if (spriteMaterial == null)
                spriteMaterial = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.HideAndDontSave };
            spriteMaterial.mainTexture = sprite.texture;
            var origin = new Vector3(destination.x + sprite.pivot.x * scale, destination.yMax - sprite.pivot.y * scale);
            var pixels = sprite.pixelsPerUnit * scale;
            var matrix = GUI.matrix * Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(pixels, -pixels, 1f));
            GL.PushMatrix();
            try
            {
                GL.LoadPixelMatrix(0, Screen.width, Screen.height, 0);
                if (spriteMaterial.SetPass(0)) Graphics.DrawMeshNow(mesh, matrix);
            }
            finally
            {
                GL.PopMatrix();
            }
        }

        private void OnDestroy()
        {
            foreach (var mesh in spriteMeshes.Values) Destroy(mesh);
            if (spriteMaterial != null) Destroy(spriteMaterial);
            if (systemCharacterFont != null) Destroy(systemCharacterFont);
        }

        private Font ResolveCharacterFont()
        {
            if (interfaceFont != null && interfaceFont.HasCharacter('윤')) return interfaceFont;
            // Windows에 설치된 한글 글꼴을 사용하고 한글 글꼴이 없는 환경에서는 영문 이름을 쓴다.
            var candidates = new[] { "Malgun Gothic", "맑은 고딕", "Noto Sans CJK KR", "Noto Sans KR", "Apple SD Gothic Neo" };
            var available = Font.GetOSInstalledFontNames();
            foreach (var name in candidates)
            {
                if (!Array.Exists(available, font => string.Equals(font, name, StringComparison.OrdinalIgnoreCase))) continue;
                systemCharacterFont = Font.CreateDynamicFontFromOSFont(name, 32);
                if (systemCharacterFont != null && systemCharacterFont.HasCharacter('윤')) return systemCharacterFont;
                if (systemCharacterFont != null) Destroy(systemCharacterFont);
            }
            return null;
        }

        private void Label(Rect rect, string value, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft,
            bool bold = false, bool wrap = false, Font font = null)
        {
            label.font = font != null ? font : interfaceFont;
            label.fontSize = size;
            label.normal.textColor = color;
            label.alignment = anchor;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.wordWrap = wrap;
            GUI.Label(rect, value, label);
        }

        private static void Fill(Rect rect, Color color)
        {
            var old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
