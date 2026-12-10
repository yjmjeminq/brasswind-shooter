using UnityEngine;

namespace Brasswind
{
    internal enum CombatCue { Strike, Heavy, Hurt, Ready, Supply }

    internal static class CombatSounds
    {
        private static readonly AudioClip[] clips = new AudioClip[5];

        public static AudioClip Get(CombatCue cue)
        {
            var index = (int)cue;
            if (clips[index] != null) return clips[index];
            const int rate = 24000;
            float duration = cue == CombatCue.Strike ? .075f : cue == CombatCue.Hurt ? .36f : .22f;
            var samples = new float[Mathf.CeilToInt(duration*rate)];
            uint seed = 173;
            float phase = 0f;
            for (var i = 0; i < samples.Length; i++)
            {
                var t = i/(float)rate;
                var u = t/duration;
                seed = unchecked(seed*1664525u+1013904223u);
                var noise = ((seed >> 9)/4194304f)-1f;
                float hz, grit;
                switch (cue)
                {
                    case CombatCue.Strike: hz = 970f-650f*u; grit = .48f; break;
                    case CombatCue.Heavy: hz = 320f-240f*u; grit = .27f; break;
                    case CombatCue.Hurt: hz = 175f-115f*u; grit = .45f; break;
                    case CombatCue.Ready: hz = u < .43f ? 740f : 1110f; grit = 0f; break;
                    default: hz = u < .26f ? 622f : u < .55f ? 830f : 1245f; grit = 0f; break;
                }
                phase += 2f*Mathf.PI*hz/rate;
                var envelope = Mathf.Min(1f,t*800f)*(1f-u)*(1f-u);
                samples[i] = envelope*(.52f*Mathf.Sin(phase)+.17f*Mathf.Sin(phase*2.04f)+grit*noise*Mathf.Exp(-30f*t));
            }
            var clip = AudioClip.Create("Brasswind " + cue,samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clips[index] = clip;
        }
    }
}
