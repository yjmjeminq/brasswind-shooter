using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class TouchFlightPlayTests
    {
        [UnityTest]
        public IEnumerator TouchFlightDrivesBothPilotsWeaponsAndPause()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            for (var index = 0; index < session.PilotCount; index++)
            {
                session.OpenSelection();
                session.Select(index);
                session.BeginRun();
                var pad = session.TouchControls;
                session.Advance(default, 1.65f);
                var start = session.Pilot.Position;
                var stick = new Vector2(200, 450);
                pad.BeginFrame();
                pad.Handle(0, TouchPhase.Began, stick, true);
                pad.Handle(0, TouchPhase.Moved, stick + Vector2.right * 90f, true);
                session.AdvanceTouch(.10f);
                Assert.That(session.Pilot.Position.x, Is.GreaterThan(start.x));
                Assert.That(world.GetComponentsInChildren<Bullet>().Any(b => b.Friendly), Is.True);
                pad.Handle(0, TouchPhase.Ended, stick, true);
                pad.Handle(1, TouchPhase.Began, TouchFlightControls.ChargeButton.center, true);
                session.AdvanceTouch(session.SelectedPilot.weapons.chargeTime + .02f);
                Assert.That(session.Pilot.ChargeFraction, Is.EqualTo(1f));
                pad.BeginFrame();
                pad.Handle(1, TouchPhase.Ended, TouchFlightControls.ChargeButton.center, true);
                session.AdvanceTouch(1f / 60f);
                Assert.That(world.GetComponentsInChildren<Bullet>().Any(b => b.Friendly && b.Damage == session.SelectedPilot.weapons.chargeDamage), Is.True);

                var bombs = session.Pilot.Bombs;
                pad.BeginFrame();
                pad.Handle(2, TouchPhase.Began, TouchFlightControls.BombButton.center, true);
                session.AdvanceTouch(.1f);
                pad.BeginFrame();
                session.AdvanceTouch(.1f);
                Assert.That(session.Pilot.Bombs, Is.EqualTo(bombs - 1));
                pad.Handle(2, TouchPhase.Ended, TouchFlightControls.BombButton.center, true);
                pad.Handle(1, TouchPhase.Began, TouchFlightControls.ChargeButton.center, true);
                session.AdvanceTouch(.2f);
                pad.Handle(3, TouchPhase.Began, TouchFlightControls.PauseButton.center, true);
                session.AdvanceTouch(.1f);
                Assert.That(session.Paused, Is.True);
                Assert.That(session.Pilot.ChargeFraction, Is.Zero);
                session.TogglePause();
                Assert.That(session.Paused || pad.Charging || pad.Moving, Is.False);
            }
        }
    }
}
