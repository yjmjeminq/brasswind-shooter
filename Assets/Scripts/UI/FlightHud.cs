using System;
using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    public sealed partial class FlightHud : MonoBehaviour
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

            var frame = ScreenFrame.Current;
            frame.y = Screen.height - frame.yMax;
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

        private void Result()
        {
            Fill(new Rect(0, 55, 1280, 635), new Color(0.015f, 0.025f, 0.037f, 0.70f));
            Card(new Rect(367, 210, 546, 298), Panel, Frame);
            var won = session.State == RunState.Clear;
            var heading = session.Paused ? "PAUSED" : won ? "PATROL COMPLETE" : "GAME OVER";
            var accent = session.Paused || won ? Brass : Red;
            Label(new Rect(383, 231, 514, 65), heading, 42, accent, TextAnchor.MiddleCenter, true);
            Label(new Rect(383, 299, 514, 42), $"SCORE   {session.Score:0000000}", 24, Text, TextAnchor.MiddleCenter);
            var phone = ScreenFrame.Phone;
            var primary = session.Paused ? "RESUME" : "RESTART";
            if (!phone) primary += session.Paused ? "   [ ESC ]" : "   [ ENTER / R ]";
            var first = phone ? new Rect(404, 348, 230, 98) : new Rect(418, 364, 444, 49);
            var second = phone ? new Rect(646, 348, 230, 98) : new Rect(418, 426, 444, 42);
            if (Action(first, primary, accent))
            {
                if (session.Paused) session.TogglePause();
                else session.BeginRun();
            }
            if (Action(second, phone ? "PILOT SELECT" : "PILOT SELECT   [ TAB ]", Muted)) session.OpenSelection();
        }

        private bool Action(Rect rect, string value, Color accent)
        {
            Card(rect, rect.Contains(Event.current.mousePosition) ? new Color(0.12f, 0.20f, 0.24f) : Ink, accent);
            button.normal.textColor = accent;
            button.hover.textColor = button.active.textColor = Text;
            if (ScreenFrame.Phone)
            {
                Label(rect, value, 22, accent, TextAnchor.MiddleCenter, true);
                return session.TouchControls.ConsumeTap(rect);
            }
            return GUI.Button(rect, value, button);
        }

        private bool MenuButton(Rect rect)
        {
            return ScreenFrame.Phone ? session.TouchControls.ConsumeTap(rect) : GUI.Button(rect, GUIContent.none, GUIStyle.none);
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
            if (selectionShade != null) Destroy(selectionShade);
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
