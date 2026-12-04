using UnityEngine;

namespace Brasswind
{
    public sealed class TouchFlightControls
    {
        public static readonly Rect PauseButton = new(1178, 0, 102, 82);
        public static readonly Rect ChargeButton = new(974, 572, 149, 99);
        public static readonly Rect BombButton = new(1138, 572, 124, 99);
        public const float StickRadius = 76f;

        private int moveFinger = -1;
        private int chargeFinger = -1;
        private int menuFinger = -1;
        private Vector2 tapStart;
        private Vector2 tapEnd;
        private bool tapped;

        public bool Moving => moveFinger >= 0;
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickOffset { get; private set; }
        public bool Charging => chargeFinger >= 0;
        public bool BombPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool ChargeCanceled { get; private set; }
        public FlightInput Flight => new(new Vector2(StickOffset.x, -StickOffset.y) / StickRadius, true, Charging, BombPressed);

        public void Reset()
        {
            moveFinger = chargeFinger = menuFinger = -1;
            StickOffset = Vector2.zero;
            BeginFrame();
        }

        public void BeginFrame()
        {
            tapped = BombPressed = PausePressed = ChargeCanceled = false;
        }

        public void Read(bool flying)
        {
            BeginFrame();
            var frame = ScreenFrame.Current;
            for (var index = 0; index < Input.touchCount; index++)
            {
                var touch = Input.GetTouch(index);
                var p = ScreenFrame.TouchPosition(touch.position, frame);
                Handle(touch.fingerId, touch.phase, p, flying);
            }
        }

        public void Handle(int id, TouchPhase phase, Vector2 p, bool flying)
        {
            if (!flying)
            {
                if (phase == TouchPhase.Began && menuFinger < 0)
                {
                    menuFinger = id;
                    tapStart = p;
                }
                if (id == menuFinger && (phase == TouchPhase.Ended || phase == TouchPhase.Canceled))
                {
                    tapEnd = p;
                    tapped = phase == TouchPhase.Ended;
                    menuFinger = -1;
                }
                return;
            }

            if (phase == TouchPhase.Began)
            {
                if (PauseButton.Contains(p)) PausePressed = true;
                else if (BombButton.Contains(p)) BombPressed = true;
                else if (ChargeButton.Contains(p) && chargeFinger < 0) chargeFinger = id;
                else if (moveFinger < 0 && p.x >= 0 && p.x < ScreenFrame.Width * .5f && p.y >= 0 && p.y < ScreenFrame.Height)
                {
                    moveFinger = id;
                    StickOrigin = p;
                }
            }

            // 시작한 손가락만 끝까지 담당해, 움직이다 다른 버튼 위를 지나도 오발하지 않는다.
            if (id == moveFinger)
            {
                if (phase == TouchPhase.Ended || phase == TouchPhase.Canceled)
                {
                    moveFinger = -1;
                    StickOffset = Vector2.zero;
                }
                else StickOffset = Vector2.ClampMagnitude(p - StickOrigin, StickRadius);
            }
            if (id == chargeFinger && (phase == TouchPhase.Ended || phase == TouchPhase.Canceled))
            {
                chargeFinger = -1;
                ChargeCanceled = phase == TouchPhase.Canceled;
            }
        }

        public bool ConsumeTap(Rect button)
        {
            if (!tapped || !button.Contains(tapStart) || !button.Contains(tapEnd)) return false;
            tapped = false;
            return true;
        }
    }
}
