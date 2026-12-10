using UnityEngine;

namespace Brasswind
{
    public enum StagePhase { Intro, Waves, Boss, Transfer, Clear }

    public sealed class StageDirector
    {
        private readonly StageSpec[] stages;
        private readonly BattleWorld world;
        private readonly PlayerPilot pilot;
        private readonly ParallaxBackdrop backdrop;
        private WavePlayer wave;
        private float wait;
        public StagePhase Phase { get; private set; }
        public int Number { get; private set; }
        public int Count => stages.Length;
        public StageSpec Current => stages[Number - 1];
        public BossUnit Boss { get; private set; }
        public bool CombatActive => Phase == StagePhase.Waves || Phase == StagePhase.Boss;

        public StageDirector(StageSpec[] stages, BattleWorld world, PlayerPilot pilot, ParallaxBackdrop backdrop)
        {
            this.stages = stages;
            this.world = world;
            this.pilot = pilot;
            this.backdrop = backdrop;
        }

        public void Begin(int number)
        {
            Number = Mathf.Clamp(number, 1, Count);
            Phase = StagePhase.Intro;
            wait = 1.55f;
            Boss = null;
            var stage = Current;
            wave = new WavePlayer(stage.wave);
            world.ClearBattle();
            pilot.ResetPosition(new Vector2(-7.2f, 0f));
            if (backdrop != null) backdrop.Apply(stage.sky, stage.backgroundSprites, stage.backgroundTints, stage.horizonStart);
        }

        public void Advance(float delta)
        {
            switch (Phase)
            {
                case StagePhase.Intro:
                    wait -= delta;
                    if (wait <= 0f) Phase = StagePhase.Waves;
                    break;
                case StagePhase.Waves:
                    wave.Advance(delta, world, Current.enemyHealthScale, Current.projectileSpeedScale);
                    if (wave.Complete && world.EnemyCount == 0)
                    {
                        world.ClearBullets();
                        Boss = world.SpawnBoss(Current.boss, Current.projectileSpeedScale,
                            Current.BossEndurance, Current.BossTempo);
                        Phase = StagePhase.Boss;
                    }
                    break;
                case StagePhase.Boss:
                    // 처치 점수가 반영되고 보스가 풀로 돌아간 뒤 전환한다.
                    if (Boss.Defeated && !Boss.gameObject.activeSelf)
                    {
                        world.ClearBullets();
                        pilot.StopWeaponFields();
                        Phase = Number == Count ? StagePhase.Clear : StagePhase.Transfer;
                        wait = 1.8f;
                    }
                    break;
                case StagePhase.Transfer:
                    wait -= delta;
                    if (wait <= 0f) Begin(Number + 1);
                    break;
            }
        }
    }
}
