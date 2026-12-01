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

        public void Begin(Vector2 position, Color tint, float size)
        {
            transform.position = position;
            remaining = Duration;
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

            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var emission = new ParticleSystem.EmitParams { startColor = tint, startSize = size };
            particles.Emit(emission, size > 0.35f ? 42 : 15);
            particles.Play();
        }

        public bool Advance(float delta)
        {
            remaining -= delta;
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
