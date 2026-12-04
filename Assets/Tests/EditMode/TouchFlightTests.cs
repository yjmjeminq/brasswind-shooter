using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class TouchFlightTests
    {
        [Test]
        public void MoveChargeAndBombWorkTogetherWithoutSwitchingFingers()
        {
            var controls = new TouchFlightControls();
            var start = new Vector2(200, 500);
            controls.Handle(7, TouchPhase.Began, start, true);
            controls.Handle(2, TouchPhase.Began, TouchFlightControls.ChargeButton.center, true);
            controls.Handle(7, TouchPhase.Moved, start + new Vector2(0, -160), true);
            controls.Handle(3, TouchPhase.Began, TouchFlightControls.BombButton.center, true);
            Assert.That(controls.Flight.Move, Is.EqualTo(Vector2.up));
            Assert.That(controls.Flight.Fire && controls.Flight.Charge && controls.Flight.Bomb, Is.True);
            controls.BeginFrame();
            controls.Handle(2, TouchPhase.Moved, TouchFlightControls.BombButton.center, true);
            Assert.That(controls.Flight.Charge, Is.True);
            Assert.That(controls.Flight.Bomb, Is.False);
            controls.Handle(2, TouchPhase.Ended, TouchFlightControls.BombButton.center, true);
            Assert.That(controls.Charging || controls.ChargeCanceled, Is.False);
            Assert.That(controls.Moving, Is.True);
            controls.Handle(7, TouchPhase.Canceled, start, true);
            Assert.That(controls.Flight.Move, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void CanceledChargeAndPauseDoNotLeakIntoTheNextMenu()
        {
            var controls = new TouchFlightControls();
            controls.Handle(1, TouchPhase.Began, TouchFlightControls.ChargeButton.center, true);
            controls.Handle(1, TouchPhase.Canceled, Vector2.zero, true);
            Assert.That(controls.ChargeCanceled, Is.True);
            controls.Handle(4, TouchPhase.Began, TouchFlightControls.PauseButton.center, true);
            Assert.That(controls.PausePressed, Is.True);
            controls.Reset();
            var resume = new Rect(400, 350, 230, 98);
            controls.Handle(4, TouchPhase.Ended, resume.center, false);
            Assert.That(controls.ConsumeTap(resume), Is.False);
            controls.Handle(1, TouchPhase.Began, resume.center, false);
            controls.Handle(1, TouchPhase.Ended, resume.center, false);
            Assert.That(controls.ConsumeTap(resume), Is.True);
            Assert.That(controls.ConsumeTap(resume), Is.False);
            controls.Handle(2, TouchPhase.Began, Vector2.zero, false);
            controls.Handle(2, TouchPhase.Ended, resume.center, false);
            Assert.That(controls.ConsumeTap(resume), Is.False);
        }

        [TestCase(2796, 1290, 159, 63)]
        [TestCase(1334, 750, 0, 0)]
        public void LandscapeSafeAreaMapsToTheSameCameraHudAndTouchCoordinates(int width, int height, int side, int bottom)
        {
            var safe = new Rect(side, bottom, width - 2 * side, height - bottom);
            var field = ScreenFrame.Fit(safe);
            Assert.That(field.xMin, Is.GreaterThanOrEqualTo(safe.xMin - .01f));
            Assert.That(field.yMin, Is.GreaterThanOrEqualTo(safe.yMin - .01f));
            Assert.That(field.xMax, Is.LessThanOrEqualTo(safe.xMax + .01f));
            Assert.That(field.yMax, Is.LessThanOrEqualTo(safe.yMax + .01f));
            var topLeft = ScreenFrame.TouchPosition(new Vector2(field.xMin, field.yMax), field);
            Assert.That(topLeft, Is.EqualTo(Vector2.zero));
            var lowerRight = ScreenFrame.TouchPosition(new Vector2(field.xMax, field.yMin), field);
            Assert.That(lowerRight.x, Is.EqualTo(1280).Within(.01f));
            Assert.That(lowerRight.y, Is.EqualTo(720).Within(.01f));
        }
    }
}
