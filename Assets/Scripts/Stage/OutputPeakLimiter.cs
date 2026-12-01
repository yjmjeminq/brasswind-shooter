using System;
using UnityEngine;

namespace Brasswind
{
    [DisallowMultipleComponent, RequireComponent(typeof(AudioListener))]
    public sealed class OutputPeakLimiter : MonoBehaviour
    {
        private const float Ceiling = .92f;
        private const float ReleaseSeconds = .08f;
        private volatile float recoveryPerFrame = 1f / (48000f * ReleaseSeconds);
        private float gain = 1f;

        private void OnEnable()
        {
            UpdateSampleRate(false);
            AudioSettings.OnAudioConfigurationChanged += UpdateSampleRate;
        }

        private void OnDisable()
        {
            AudioSettings.OnAudioConfigurationChanged -= UpdateSampleRate;
        }

        private void UpdateSampleRate(bool deviceChanged)
        {
            recoveryPerFrame = 1f / (Math.Max(1, AudioSettings.outputSampleRate) * ReleaseSeconds);
        }

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (channels < 1 || data.Length == 0) return;

            // 이번 출력 블록의 가장 큰 샘플을 먼저 읽어 좌우 균형을 유지하며 피크를 낮춘다.
            var peak = 0f;
            foreach (var sample in data) peak = Math.Max(peak, Math.Abs(sample));
            var target = peak > Ceiling ? Ceiling / peak : 1f;
            if (gain >= 1f && target >= 1f) return;

            gain = Math.Min(gain, target);
            var recovery = recoveryPerFrame;
            for (var frame = 0; frame < data.Length; frame += channels)
            {
                // 큰 소리가 끝나면 다음 샘플들에 걸쳐 원래 음량으로 복귀한다.
                gain = Math.Min(target, gain + recovery);
                for (var channel = 0; channel < channels; channel++) data[frame + channel] *= gain;
            }
        }
    }
}
