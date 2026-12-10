using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class CombatArcadePlayTests
    {
        [UnityTest]
        public IEnumerator WeaponsSuppliesAndDamageInTheBattleScene()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = UnityEngine.Object.FindFirstObjectByType<ShooterSession>();
            session.enabled = false;
            yield return Exercise(session, UnityEngine.Object.FindFirstObjectByType<BattleWorld>(), null);
        }

        public static IEnumerator Exercise(ShooterSession session, BattleWorld world, Func<string, IEnumerator> capture)
        {
            const float step = 1f / 60f;
            for (var index = 0; index < 2; index++)
            {
                session.OpenSelection();
                session.Select(index);
                session.BeginRun();
                session.Advance(default, 1.6f);
                var pilot = session.Pilot;
                var kit = session.SelectedPilot.weapons;
                var power = new FlightInput(Vector2.zero, charge: true);
                foreach (var fraction in new[] { .12f, .60f, 1f })
                {
                    world.ClearBattle();
                    pilot.Advance(power, kit.chargeTime * fraction, world);
                    pilot.Advance(default, step, world);
                    var shots = world.GetComponentsInChildren<Bullet>();
                    var tap = fraction < .45f;
                    int pairs = fraction == 1f ? kit.chargeSpreadPairs : Mathf.Min(1, kit.chargeSpreadPairs);
                    Check(shots.Length == (tap ? 1 : pairs * 2 + 1), "차지 단계별 탄 수");
                    Check(shots.All(shot => shot.Charged == !tap && shot.Pierces == (!tap && kit.chargePierces)), "차지 관통 및 형태");
                    Check(shots.All(shot => tap ? shot.Damage == kit.shotDamage : fraction < 1f
                        ? shot.Damage > kit.shotDamage && shot.Damage < kit.chargeDamage : shot.Damage == kit.chargeDamage), "차지 위력");
                    if (capture != null && fraction == 1f)
                    {
                        for (var frame = 0; frame < 12; frame++) world.Advance(step, pilot);
                        yield return capture("full-charge-" + index);
                    }
                }
            }

            session.OpenSelection();
            session.Select(0);
            session.BeginRun();
            session.Advance(default, 1.6f);
            world.ClearBattle();
            var craft = session.Pilot;
            var enemySpec = session.Director.Current.wave.spawns[0].enemy;
            craft.Advance(new FlightInput(Vector2.zero, bomb: true), step, world);
            var startingBombs = craft.Bombs;
            craft.Advance(default, 2f, world);
            for (var slot = 0; slot < 10; slot++)
            {
                craft.ResetPosition(new Vector2(-6, 0));
                var enemy = world.Spawn(enemySpec, new Vector2(2, 0), 2f, 1f);
                var kind = slot == 4 ? SupplyKind.Bomb : slot == 1 || slot == 6 || slot == 9 ? SupplyKind.Power : SupplyKind.None;
                Check(enemy.Cargo == kind, "운반기 보급 표식");
                world.Fire(enemy.Position, Vector2.zero, 0, true, 1);
                int hp = enemy.Health;
                world.Advance(step, craft);
                Check(enemy.Health == hp - 1 && world.SupplyCount == 0, "일반탄 명중");
                if (capture != null && slot == 1) yield return capture("contact");
                world.Fire(enemy.Position, Vector2.zero, 0, true, enemy.Health);
                world.Advance(step, craft);
                Check(world.SupplyCount == (kind == SupplyKind.None ? 0 : 1), "격추 보급 배출");
                if (kind == SupplyKind.None) continue;
                var drop = world.GetComponentInChildren<SupplyDrop>();
                if (capture != null && slot == 1)
                {
                    for (var frame = 0; frame < 34; frame++) world.Advance(step, craft);
                    yield return capture("power-drop");
                }
                craft.ResetPosition(drop.Position + Vector2.left * 1.1f);
                var score = world.Score;
                for (var frame = 0; frame < 20; frame++) world.Advance(step, craft);
                Check(world.SupplyCount == 0 && world.Score == score + (slot == 9 ? 750 : 250), "자동 회수와 초과 보급 점수");
                if (slot == 1) Check(craft.PowerLevel == 2, "화력 상승");
                if (slot == 4) Check(craft.Bombs == startingBombs + 1, "폭탄 보충");
            }
            Check(craft.PowerLevel == PlayerPilot.MaxPower, "최대 화력");
            world.Fire(craft.Position, Vector2.zero, 0, false, 1);
            world.Advance(step, craft);
            Check(craft.Lives == 2 && craft.PowerLevel == 2 && world.DamageCue > 0 && world.CameraOffset.sqrMagnitude > 0, "피격 연출과 장비 손실");
            if (capture != null) yield return capture("pilot-hit");
            world.Fire(craft.Position, Vector2.zero, 0, false, 1);
            world.Advance(step, craft);
            Check(craft.Lives == 2 && craft.PowerLevel == 2, "피격 직후 무적");
            session.BeginRun();
            Check(craft.Lives == 3 && craft.PowerLevel == 1 && world.SupplyCount == 0, "재출격 초기화");
        }

        private static void Check(bool condition, string message) => Assert.That(condition, Is.True, message);
    }
}
