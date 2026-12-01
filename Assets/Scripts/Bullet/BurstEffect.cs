using UnityEngine;

namespace Brasswind
{
    public sealed class BurstEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;
        private float remaining;

        public void Begin(Vector2 position, Color tint, float size)
        {
            transform.position = position;
            remaining = 0.48f;
            gameObject.SetActive(true);
            if (particles == null) return;

            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var emission = new ParticleSystem.EmitParams { startColor = tint, startSize = size };
            particles.Emit(emission, size > 0.35f ? 42 : 15);
            particles.Play();
        }

        public bool Advance(float delta)
        {
            remaining -= delta;
            return remaining <= 0f;
        }
    }
}
