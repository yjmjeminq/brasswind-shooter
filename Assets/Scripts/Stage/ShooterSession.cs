using System;
using UnityEngine;

namespace Brasswind
{
    public enum RunState { Selection, Playing, GameOver, Clear }

    public sealed class ShooterSession : MonoBehaviour
    {
        [SerializeField] private BattleWorld world;
        [SerializeField] private PlayerPilot pilot;
        [SerializeField] private ParallaxBackdrop backdrop;
        [SerializeField] private StageSpec[] stages = Array.Empty<StageSpec>();
        [SerializeField, Range(1, 3)] private int editorStartStage = 1;

        public RunState State { get; private set; }
        public StageDirector Director { get; private set; }
        public PlayerPilot Pilot => pilot;
        public int Score => world.Score;

        private void Start()
        {
            Screen.fullScreen = false;
            Application.targetFrameRate = 60;
            if (backdrop != null && stages.Length > 0)
                backdrop.Apply(stages[0].sky, stages[0].backgroundSprites, stages[0].backgroundTints);
            if (pilot != null) pilot.gameObject.SetActive(false);
        }

        public void BeginRun(WeaponKit kit)
        {
            world.ResetScore();
            pilot.gameObject.SetActive(true);
            pilot.Equip(kit);
            Director = new StageDirector(stages, world, pilot, backdrop);
            Director.Begin(Application.isEditor ? editorStartStage : 1);
            State = RunState.Playing;
        }

        private void Update()
        {
            Advance(FlightInput.ReadKeyboard(), Time.deltaTime);
        }

        public void Advance(FlightInput input, float delta)
        {
            if (backdrop != null) backdrop.Advance(delta);
            if (State != RunState.Playing) return;

            // 한 프레임의 폭탄 입력은 한 번만 소비하며 화면 지연 시에도 충돌 단계를 제한한다.
            while (delta > 0.000001f && State == RunState.Playing)
            {
                var step = Mathf.Min(delta, 1f / 60f);
                delta -= step;
                if (Director.CombatActive)
                    pilot.Advance(input, step, world);

                world.Advance(step, pilot);
                if (!pilot.Alive)
                {
                    world.ClearBattle();
                    State = RunState.GameOver;
                    break;
                }

                Director.Advance(step);
                if (Director.Phase == StagePhase.Clear) State = RunState.Clear;
                input = new FlightInput(input.Move, input.Fire, input.Charge);
            }
        }
    }
}
