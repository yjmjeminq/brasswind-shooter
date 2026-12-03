using UnityEngine;

namespace Brasswind
{
    public sealed class ParallaxBackdrop : MonoBehaviour
    {
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private ParallaxBand[] bands = new ParallaxBand[3];

        public void Apply(Color sky, Sprite[] art, Color[] tints, float horizonStart = 0f)
        {
            if (sceneCamera != null) sceneCamera.backgroundColor = sky;
            for (var index = 0; index < bands.Length; index++)
            {
                var sprite = art != null && index < art.Length ? art[index] : null;
                var tint = tints != null && index < tints.Length ? tints[index] : Color.white;
                if (bands[index] != null) bands[index].Apply(sprite, tint, index == 0 ? horizonStart : 0f);
            }
        }

        public void Advance(float delta)
        {
            foreach (var band in bands)
                if (band != null) band.Advance(delta);
        }
    }
}
