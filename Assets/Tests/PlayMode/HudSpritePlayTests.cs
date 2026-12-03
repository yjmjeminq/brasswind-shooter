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
        public IEnumerator SelectionShowsTheActiveSceneAndBothPilotsRenderLikeTheirSprites()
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
                var camera = cameraObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.clear;
                camera.allowHDR = camera.allowMSAA = false;
                var renderer = actor.AddComponent<SpriteRenderer>();
                var viewport = ScreenFrame.Fit(Screen.width, Screen.height);
                var scale = viewport.width / ScreenFrame.Width;
                for (var selected = 0; selected < session.PilotCount; selected++)
                {
                    session.Select(selected);
                    yield return new WaitForEndOfFrame();
                    RenderTexture.active = null;
                    screen.ReadPixels(new Rect(0, 0, screen.width, screen.height), 0, 0);
                    screen.Apply();
                    var shown = screen.GetPixels32();
                    CompareDeparture(session.SelectedPilot, viewport, shown);
                    for (var index = 0; index < session.PilotCount; index++)
                    {
                        var pilot = session.PilotAt(index);
                        var x = 230f + 258f * index;
                        var px = Mathf.FloorToInt(viewport.x + (x + 4f) * scale);
                        var py = Mathf.FloorToInt(Screen.height - viewport.y - 626f * scale);
                        var panel = shown[Screen.width * py + px];
                        Compare(new Rect(x + 9, 624, 43, 52), pilot.Portrait(0), camera, renderer, shown, panel);
                        Compare(new Rect(x + 151, 624, 82, 50), pilot.FlightSprite(0), camera, renderer, shown, panel);
                    }

                    var lead = session.SelectedPilot;
                    var painting = lead.departureArt;
                    try
                    {
                        // 빈 인스펙터 슬롯도 양쪽 구도에서 실제 동료와 주인공을 올바르게 표시한다.
                        lead.departureArt = null;
                        yield return new WaitForEndOfFrame();
                        RenderTexture.active = null;
                        screen.ReadPixels(new Rect(0, 0, screen.width, screen.height), 0, 0);
                        screen.Apply();
                        var fallback = screen.GetPixels32();
                        Compare(new Rect(lead.infoOnRight ? 48 : 737, 26, 485, 574), lead.Portrait(0),
                            camera, renderer, fallback, null);
                        var companion = session.PilotAt((selected + 1) % session.PilotCount);
                        Compare(new Rect(lead.infoOnRight ? 526 : 602, 132, 146, 105), companion.FlightSprite(0),
                            camera, renderer, fallback, null);
                    }
                    finally { lead.departureArt = painting; }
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

        private static void CompareDeparture(PilotData pilot, Rect viewport, Color32[] shown)
        {
            var source = pilot.departureArt;
            Assert.That(source, Is.Not.Null);
            var width = Mathf.RoundToInt(viewport.width);
            var height = Mathf.RoundToInt(viewport.height);
            var cover = Mathf.Max(width / (float)source.width, height / (float)source.height);
            var uv = new Vector2(width / (cover * source.width), height / (cover * source.height));
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var reference = new Texture2D(width, height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                // 정보나 조작 버튼이 덮지 않는 쪽을 원화의 동일 카메라 영역과 대조한다.
                Graphics.Blit(source, target, uv, (Vector2.one - uv) * .5f);
                RenderTexture.active = target;
                reference.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                reference.Apply();
                var expected = reference.GetPixels32();
                var samples = 0;
                var total = 0L;
                var firstX = pilot.infoOnRight ? 60 : 700;
                var offsetX = Mathf.RoundToInt(viewport.x);
                var offsetY = Mathf.RoundToInt(Screen.height - viewport.yMax);
                for (var y = 168; y < 652; y += 11)
                for (var x = firstX; x < firstX + 512; x += 11)
                {
                    var px = Mathf.FloorToInt((x + .5f) * width / ScreenFrame.Width);
                    var py = Mathf.FloorToInt((y + .5f) * height / ScreenFrame.Height);
                    var a = expected[py * width + px];
                    var b = shown[(py + offsetY) * Screen.width + px + offsetX];
                    total += Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                    samples++;
                }
                var error = total / (3f * samples);
                Debug.Log($"Departure {source.name} at {width}x{height}: mean RGB error {error:F2}");
                Assert.That(error, Is.LessThan(5f), source.name);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(reference);
            }
        }

        private static void Compare(Rect box, Sprite sprite, Camera camera, SpriteRenderer renderer,
            Color32[] shown, Color32? panel)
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
                    if (color.a <= 4)
                    {
                        if (!panel.HasValue) continue;
                        color = panel.Value;
                    }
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
