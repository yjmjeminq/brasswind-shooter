#if !UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class HudSpritePlayTests
    {
        [UnityTest]
        public IEnumerator PilotCardsMatchTheSpriteRendererForBothPortraitsAndCraft()
        {
            yield return ReviewWindow.Fit();
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            yield return new WaitForEndOfFrame();
            var session = Object.FindFirstObjectByType<ShooterSession>();
            Assert.That(session.State, Is.EqualTo(RunState.Selection));
            var previous = RenderTexture.active;
            var cameraObject = new GameObject("Sprite reference camera");
            var actor = new GameObject("Sprite reference");
            var screen = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            try
            {
                RenderTexture.active = null;
                screen.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
                screen.Apply();
                var shown = screen.GetPixels32();
                var camera = cameraObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.clear;
                camera.allowHDR = camera.allowMSAA = false;
                var renderer = actor.AddComponent<SpriteRenderer>();
                var viewport = ScreenFrame.Fit(Screen.width, Screen.height);
                var scale = viewport.width / ScreenFrame.Width;
                for (var pilot = 0; pilot < session.PilotCount; pilot++)
                {
                    var data = session.PilotAt(pilot);
                    var step = 565f * pilot;
                    var x = Mathf.FloorToInt(viewport.x + (103f + step) * scale);
                    var y = Mathf.FloorToInt(Screen.height - viewport.y - 231f * scale);
                    var panel = shown[Screen.width * y + x];
                    Compare(new Rect(114 + step, 244, 180, 218), data.Portrait(0), camera, renderer, shown, panel);
                    Compare(new Rect(158 + step, 459, 92, 49), data.FlightSprite(0), camera, renderer, shown, panel);
                }
            }
            finally
            {
                RenderTexture.active = previous;
                Object.Destroy(screen);
                Object.Destroy(actor);
                Object.Destroy(cameraObject);
            }
        }

        private static void Compare(Rect box, Sprite sprite, Camera camera, SpriteRenderer renderer,
            Color32[] shown, Color32 panel)
        {
            var viewport = ScreenFrame.Fit(Screen.width, Screen.height);
            var scale = viewport.width / ScreenFrame.Width;
            var center = new Vector2(viewport.x + box.center.x * scale, Screen.height - viewport.y - box.center.y * scale);
            var left = Mathf.RoundToInt(center.x - box.width * scale * .5f);
            var bottom = Mathf.RoundToInt(center.y - box.height * scale * .5f);
            var width = Mathf.RoundToInt(center.x + box.width * scale * .5f) - left;
            var height = Mathf.RoundToInt(center.y + box.height * scale * .5f) - bottom;
            var pixelsPerUnit = Mathf.Min(box.width / sprite.rect.width, box.height / sprite.rect.height) * scale * sprite.pixelsPerUnit;

            // 본 게임에서 떨어진 곳에 같은 에셋을 Unity의 표준 스프라이트 렌더러로 그린다.
            var origin = new Vector2(600, 600);
            renderer.sprite = sprite;
            renderer.transform.position = origin + (sprite.pivot - sprite.rect.size * .5f) / sprite.pixelsPerUnit;
            var shift = (new Vector2(left + width * .5f, bottom + height * .5f) - center) / pixelsPerUnit;
            camera.transform.position = new Vector3(origin.x + shift.x, origin.y + shift.y, -10);
            camera.orthographicSize = height / (2f * pixelsPerUnit);
            camera.aspect = width / (float)height;
            var target = RenderTexture.GetTemporary(width, height, 16, RenderTextureFormat.ARGB32);
            var reference = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var previous = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                reference.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                reference.Apply();
                var expected = reference.GetPixels32();
                var samples = 0;
                var totalError = 0L;
                for (var i = 0; i < expected.Length; i++)
                {
                    var color = expected[i];
                    // 반투명 가장자리의 합성 오차는 빼고, 외곽 여백에 다른 그림이 샌 경우를 포함한다.
                    if (color.a > 4 && color.a < 250) continue;
                    if (color.a <= 4) color = panel;
                    var actual = shown[(bottom + i / width) * Screen.width + left + i % width];
                    totalError += Mathf.Abs(actual.r - color.r) + Mathf.Abs(actual.g - color.g) + Mathf.Abs(actual.b - color.b);
                    samples++;
                }
                Assert.That(samples, Is.Positive);
                var error = totalError / (3f * samples);
                Debug.Log($"Rendered card {sprite.name} at {Screen.width}x{Screen.height}: mean RGB error {error:F2}");
                Assert.That(error, Is.LessThan(5f), $"SpriteRenderer and HUD disagree on {sprite.name}");
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(reference);
            }
        }
    }
}
#endif
