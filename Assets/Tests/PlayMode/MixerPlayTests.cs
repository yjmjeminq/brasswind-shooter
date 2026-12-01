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

        [UnityTest]
        public IEnumerator BombingEightEnemiesKeepsTheStereoMixWithinFullScale()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.Select(1);
            session.BeginRun();
            session.Director.Begin(3);
            var stage = session.Director.Current;
            var expectedScore = 0;
            for (var index = 0; index < 8; index++)
            {
                var enemy = stage.wave.spawns[index].enemy;
                world.Spawn(enemy, new Vector2(3f + index * .45f, (index % 3) - 1f),
                    stage.enemyHealthScale, stage.projectileSpeedScale);
                expectedScore += enemy.score;
            }

            yield return new WaitForSecondsRealtime(.2f);
            const float step = 1f / 60f;
            session.Pilot.Advance(new FlightInput(Vector2.zero, bomb: true), step, world);
            world.Advance(step, session.Pilot);
            Assert.That(world.EnemyCount, Is.Zero);
            Assert.That(world.Score, Is.EqualTo(expectedScore));
            var samples = new float[8192];
            var peak = 0f;
            var until = Time.realtimeSinceStartup + .8f;
            do
            {
                yield return null;
                peak = Mathf.Max(peak, ReadListenerPeak(samples), ReadListenerPeak(samples, 1));
            } while (Time.realtimeSinceStartup < until);
            Debug.Log($"Eight-enemy bomb, stereo peak {peak:F4}");
            Assert.That(peak, Is.GreaterThan(.02f).And.LessThan(1f));
        }

        [UnityTest]
        public IEnumerator PausedCombatCuesResumeAndAreDiscardedOnPilotSelection()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.BeginRun();

            // 교체용 에셋의 길이와 관계없이 화면 전환 전후에 같은 소리가 남는지 측정한다.
            const int rate = 24000;
            var tone = AudioClip.Create("Pause test", rate * 3, 1, rate, false);
            try
            {
                var pcm = new float[tone.samples];
                for (var i = 0; i < pcm.Length; i++)
                    pcm[i] = .2f * Mathf.Sin(2f * Mathf.PI * 375f * i / rate);
                Assert.That(tone.SetData(pcm, 0), Is.True);
                var samples = new float[1024];
                ReadListenerPeak(samples);
                world.PlayCue(tone);
                yield return CheckCueOutput(samples, true, "Before pause");

                session.TogglePause();
                yield return CheckCueOutput(samples, false, "Paused effects");
                session.TogglePause();
                yield return CheckCueOutput(samples, true, "Resumed effect");

                session.TogglePause();
                session.OpenSelection();
                session.BeginRun();
                yield return CheckCueOutput(samples, false, "Previous sortie");
                world.PlayCue(tone);
                yield return CheckCueOutput(samples, true, "New sortie");
                session.OpenSelection();
                yield return CheckCueOutput(samples, false, "Pilot selection");
            }
            finally
            {
                Object.Destroy(tone);
            }
        }

        private static IEnumerator CheckCueOutput(float[] samples, bool audible, string label)
        {
            // 장치의 이전 출력 버퍼가 빠진 후 여러 DSP 구간을 읽는다.
            yield return new WaitForSecondsRealtime(.15f);
            var peak = 0f;
            var until = Time.realtimeSinceStartup + .18f;
            do
            {
                yield return null;
                peak = Mathf.Max(peak, ReadListenerPeak(samples));
            } while (Time.realtimeSinceStartup < until);
            if (audible) Assert.That(peak, Is.GreaterThan(.04f), label);
            else Assert.That(peak, Is.LessThan(.0001f), label);
        }

        private static float ReadListenerPeak(float[] samples, int channel = 0)
        {
            AudioListener.GetOutputData(samples, channel);
            var peak = 0f;
            foreach (var sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
            return peak;
        }
    }
}
