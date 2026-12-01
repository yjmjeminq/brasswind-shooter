using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class MixerPlayTests
    {
        [UnityTest]
        public IEnumerator EmptyCueStaysSilentAndPilotShotReachesTheListener()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.Select(0);
            session.BeginRun();
            Assert.That(session.SelectedPilot.shotSound.LoadAudioData(), Is.True);
            var samples = new float[1024];
            world.PlayCue(null);
            yield return new WaitForSecondsRealtime(.15f);
            var silence = ReadListenerPeak(samples);
            var shot = 0f;
            // 실제 출력 장치의 DSP 시간에 맞춰 첫 발과 그 뒤의 잔향을 관측한다.
            session.Pilot.Advance(new FlightInput(Vector2.zero, fire: true), 1f / 60f, world);
            var until = Time.realtimeSinceStartup + .7f;
            do
            {
                yield return null;
                shot = Mathf.Max(shot, ReadListenerPeak(samples));
            } while (Time.realtimeSinceStartup < until);
            Debug.Log($"Digital listener output: empty {silence:F6}, shot {shot:F4}");
            Assert.That(silence, Is.LessThan(.0001f), "Empty cue");
            Assert.That(shot, Is.GreaterThan(.002f), "Pilot shot");
        }

        private static float ReadListenerPeak(float[] samples)
        {
            AudioListener.GetOutputData(samples, 0);
            var peak = 0f;
            foreach (var sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
            return peak;
        }
    }
}
