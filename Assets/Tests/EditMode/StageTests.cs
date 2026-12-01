using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class StageTests
    {
        [Test]
        public void ThreeBossClearsAdvanceInOrderAndKeepTheScore()
        {
            var root = new GameObject("Stage test");
            var config = ScriptableObject.CreateInstance<BossSpec>();
            var stages = new StageSpec[3];
            try
            {
                var world = root.AddComponent<BattleWorld>();
                var pilot = root.AddComponent<PlayerPilot>();
                var template = new GameObject("Boss template");
                template.transform.SetParent(root.transform);
                world.SetCombatPrefabs(null, null, template.AddComponent<BossUnit>());
                for (var index = 0; index < stages.Length; index++)
                {
                    stages[index] = ScriptableObject.CreateInstance<StageSpec>();
                    stages[index].boss = config;
                }

                var director = new StageDirector(stages, world, pilot, null);
                director.Begin(1);
                for (var number = 1; number <= stages.Length; number++)
                {
                    Assert.That(director.Number, Is.EqualTo(number));
                    director.Advance(2f);
                    director.Advance(0.01f);
                    Assert.That(director.Phase, Is.EqualTo(StagePhase.Boss));
                    director.Boss.TakeDamage(config.health);
                    world.Advance(0.01f, pilot);
                    director.Advance(0.01f);
                    if (number < stages.Length)
                    {
                        Assert.That(director.Phase, Is.EqualTo(StagePhase.Transfer));
                        director.Advance(2f);
                    }
                }

                Assert.That(director.Phase, Is.EqualTo(StagePhase.Clear));
                Assert.That(world.Score, Is.EqualTo(config.score * 3));
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(config);
                foreach (var stage in stages) Object.DestroyImmediate(stage);
            }
        }
    }
}
