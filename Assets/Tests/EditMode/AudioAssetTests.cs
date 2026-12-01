using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class AudioAssetTests
    {
        [TestCase("Assets/ThirdParty/KenneySciFi", 8)]
        [TestCase("Assets/ThirdParty/GurumJoseon", 2)]
        public void ImportedCombatCuesDecodeToAnAudibleWaveform(string folder, int expectedCount)
        {
            var ids = AssetDatabase.FindAssets("t:AudioClip", new[] { folder });
            Assert.That(ids.Length, Is.EqualTo(expectedCount));
            foreach (var id in ids)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(id));
                Assert.That(clip.LoadAudioData(), Is.True, clip.name);
                var pcm = new float[clip.samples * clip.channels];
                Assert.That(clip.GetData(pcm, 0), Is.True, clip.name);
                var peak = 0f;
                var energy = 0d;
                foreach (var sample in pcm)
                {
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                    energy += sample * sample;
                }
                var rms = Math.Sqrt(energy / pcm.Length);
                Debug.Log($"{clip.name}: {clip.frequency} Hz, {clip.channels} ch, peak {peak:F3}, RMS {rms:F4}");
                Assert.That(rms, Is.GreaterThan(.001d), clip.name);
                Assert.That(peak, Is.GreaterThan(.02f), clip.name);
            }
        }
    }
}
