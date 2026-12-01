using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class RestartPlayTests
    {
        [UnityTest]
        public IEnumerator AlternatingPilotsReuseTheSameObjectsAcrossTwelveSorties()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            var warmed = Vector3Int.zero;
            for (var sortie = 0; sortie < 12; sortie++)
            {
                session.Select(sortie % 2);
                session.BeginRun();
                Assert.That(session.Pilot.Lives, Is.EqualTo(3));
                Assert.That(session.Pilot.ChargeFraction, Is.Zero);
                Assert.That(session.Score, Is.Zero);
                // 매번 같은 8초를 비행해 풀의 최대 크기를 직접 비교한다.
                for (var frame = 0; frame < 480; frame++)
                {
                    session.Advance(new FlightInput(Vector2.zero, fire: true,
                        charge: frame >= 472, bomb: frame == 360), 1f / 60f);
                    if (frame % 60 == 0) yield return null;
                }
                Assert.That(session.Pilot.ChargeFraction, Is.Positive);
                Assert.That(session.Pilot.Bombs, Is.EqualTo(session.SelectedPilot.weapons.startingBombs - 1));
                session.TogglePause();
                session.OpenSelection();
                Assert.That(session.Paused, Is.False);
                Assert.That(session.State, Is.EqualTo(RunState.Selection));
                Assert.That(world.GetComponentsInChildren<Bullet>(), Is.Empty);
                Assert.That(world.GetComponentsInChildren<EnemyUnit>(), Is.Empty);
                Assert.That(world.GetComponentsInChildren<BurstEffect>(), Is.Empty);

                var allocated = new Vector3Int(world.GetComponentsInChildren<Bullet>(true).Length,
                    world.GetComponentsInChildren<EnemyUnit>(true).Length,
                    world.GetComponentsInChildren<BurstEffect>(true).Length);
                if (sortie == 1)
                {
                    warmed = allocated;
                    Assert.That(Mathf.Min(warmed.x, warmed.y, warmed.z), Is.Positive);
                }
                if (sortie > 1) Assert.That(allocated, Is.EqualTo(warmed), $"Sortie {sortie + 1}");
            }
            Debug.Log($"After 12 sorties: {warmed.x} bullets, {warmed.y} enemies, {warmed.z} effects in pools");
        }
    }
}
