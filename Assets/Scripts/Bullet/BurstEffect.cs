using UnityEngine;

namespace Brasswind
{
    public sealed class BurstEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;
        [SerializeField] private SpriteRenderer explosion;
        [SerializeField] private Sprite[] explosionFrames;
        private const float Duration = 0.48f;
        private float remaining;
        private bool animateExplosion;
        private SpriteRenderer glyph;
        private float glyphDuration;
        private float glyphSize;
        private Color glyphTint;
        private bool expands;

        internal void Stamp(Vector2 position, Mark mark, Color tint, float size, float seconds)
        {
            transform.position = position;
            gameObject.SetActive(true);
            animateExplosion = false;
            if (explosion != null) explosion.enabled = false;
            if (particles != null) particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (glyph == null)
            {
                var child = new GameObject("Impact");
                child.transform.SetParent(transform, false);
                glyph = child.AddComponent<SpriteRenderer>();
                glyph.sortingOrder = 18;
            }
            glyph.enabled = true;
            glyph.sprite = ArcadeArt.Get(mark);
            glyphTint = tint;
            glyph.color = tint;
            glyphSize = size;
            glyph.transform.localScale = Vector3.one * size;
            expands = mark == Mark.Ring;
            remaining = glyphDuration = seconds;
        }

        public void Begin(Vector2 position, Color tint, float size)
        {
            transform.position = position;
            remaining = Duration;
            if (glyph != null) glyph.enabled = false;
            gameObject.SetActive(true);
            animateExplosion = explosion != null && explosionFrames != null && explosionFrames.Length > 0 && size >= 0.21f;
            if (explosion != null)
            {
                explosion.transform.localScale = Vector3.one * (size * 4f);
                explosion.enabled = animateExplosion;
                if (animateExplosion)
                {
                    explosion.sprite = explosionFrames[0];
                    explosion.color = new Color(1f, 0.95f, 0.83f, 0.8f);
                }
            }
            if (particles == null) return;

            // 이전 입자를 지우고 일시정지 상태에서 새 입자를 낼 준비를 한다.
            particles.Simulate(.001f, true, true, false);
            var emission = new ParticleSystem.EmitParams { startColor = tint, startSize = size };
            particles.Emit(emission, size > 0.35f ? 42 : 15);
            particles.Pause(true);
        }

        public bool Advance(float delta)
        {
            remaining -= delta;
            if (glyph != null && glyph.enabled)
            {
                var left = Mathf.Clamp01(remaining/glyphDuration);
                glyph.transform.localScale = Vector3.one * glyphSize * (expands ? 2.1f-1.1f*left : .45f+.55f*left);
                var color = glyphTint;
                color.a *= left;
                glyph.color = color;
                return remaining <= 0f;
            }
            if (particles != null) particles.Simulate(delta, true, false, false);
            if (animateExplosion)
            {
                var frame = Mathf.FloorToInt((Duration - remaining) * 20f);
                explosion.enabled = frame < explosionFrames.Length;
                if (explosion.enabled) explosion.sprite = explosionFrames[frame];
            }

            return remaining <= 0f;
        }
    }
}
