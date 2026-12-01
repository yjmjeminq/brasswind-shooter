using UnityEngine;

namespace Brasswind
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class SteamVent : MonoBehaviour
    {
        [SerializeField] private Vector2 drift = new(0.85f, 0.8f);
        private ParticleSystem clouds;
        private float remaining;
        private int puff;
        private bool primed;

        public void Clear()
        {
            if (clouds == null) clouds = GetComponent<ParticleSystem>();
            clouds.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            remaining = 0f;
            puff = 0;
            primed = false;
        }

        public void Advance(float delta, float strength)
        {
            if (clouds == null) Clear();
            // 게임의 시간으로만 시뮬레이션해 일시정지 중 증기가 흘러가지 않게 한다.
            if (clouds.particleCount > 0) clouds.Simulate(delta, false, false, false);
            if (strength <= 0f) return;
            if (!primed)
            {
                // 정지 직후에는 Emit이 입자를 버리므로 활성 상태에서 시뮬레이션을 초기화한다.
                clouds.Simulate(.001f, false, true, false);
                primed = true;
            }
            remaining -= delta;
            if (remaining > 0f) return;
            remaining = Mathf.Lerp(.25f, .13f, strength);

            var wave = Mathf.Sin(++puff * 2.4f);
            var particle = new ParticleSystem.EmitParams
            {
                position = transform.position,
                velocity = drift + new Vector2(wave * .14f, wave * .10f),
                startLifetime = .78f + wave * .12f,
                startSize = Mathf.Lerp(.58f, .9f, strength) + wave * .12f,
                rotation = puff * 41f,
                startColor = new Color(.76f, .86f, .85f, Mathf.Lerp(.44f, .73f, strength))
            };
            clouds.Emit(particle, 1);
            // Emit이 자동 재생을 다시 시작하므로 다음 게임 프레임까지 입자를 고정한다.
            clouds.Pause(false);
        }
    }
}
