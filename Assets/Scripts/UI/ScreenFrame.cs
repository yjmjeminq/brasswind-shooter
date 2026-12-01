using UnityEngine;

namespace Brasswind
{
    [RequireComponent(typeof(Camera))]
    public sealed class ScreenFrame : MonoBehaviour
    {
        public const float Width = 1280f;
        public const float Height = 720f;
        private Camera view;

        public static Rect Fit(float width, float height)
        {
            var scale = Mathf.Min(width / Width, height / Height);
            var fittedWidth = Width * scale;
            var fittedHeight = Height * scale;
            return new Rect((width - fittedWidth) * 0.5f, (height - fittedHeight) * 0.5f, fittedWidth, fittedHeight);
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            Apply();
        }

        private void LateUpdate() => Apply();

        private void Apply()
        {
            var fit = Fit(Screen.width, Screen.height);
            view.rect = new Rect(fit.x / Screen.width, fit.y / Screen.height, fit.width / Screen.width, fit.height / Screen.height);
            view.aspect = Width / Height;
        }
    }
}
