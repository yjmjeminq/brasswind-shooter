using UnityEngine;

namespace Brasswind
{
    [RequireComponent(typeof(Camera))]
    public sealed class ScreenFrame : MonoBehaviour
    {
        public const float Width = 1280f;
        public const float Height = 720f;
        private Camera view;
        private BattleWorld world;
        private Vector3 restingPosition;

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern int BrasswindPrimaryTouch();

        public static bool Phone { get; } = BrasswindPrimaryTouch() != 0;
#else
        public static bool Phone => Application.platform == RuntimePlatform.IPhonePlayer;
#endif
        public static Rect Current
        {
            get
            {
                var area = Screen.safeArea;
                return Phone && area.width > 0f && area.height > 0f ? Fit(area) : Fit(Screen.width, Screen.height);
            }
        }

        public static Rect Fit(Rect area)
        {
            var fit = Fit(area.width, area.height);
            fit.position += area.position;
            return fit;
        }

        // 카메라와 터치는 아래가 원점이고, 메뉴와 가상 조종간은 위가 원점이다.
        public static Vector2 TouchPosition(Vector2 pixels, Rect frame)
        {
            return new Vector2((pixels.x - frame.x) * Width / frame.width,
                (frame.yMax - pixels.y) * Height / frame.height);
        }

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
            restingPosition = transform.localPosition;
            Apply();
        }

        private void Start() => world = FindFirstObjectByType<BattleWorld>();

        private void LateUpdate()
        {
            Apply();
            if (world != null) transform.localPosition = restingPosition + (Vector3)world.CameraOffset;
        }

        private void Apply()
        {
            var fit = Current;
            view.rect = new Rect(fit.x / Screen.width, fit.y / Screen.height, fit.width / Screen.width, fit.height / Screen.height);
            view.aspect = Width / Height;
        }
    }
}
