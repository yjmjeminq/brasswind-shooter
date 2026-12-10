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
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private StageSpec[] stages = Array.Empty<StageSpec>();
        [SerializeField] private PilotData[] pilots = Array.Empty<PilotData>();
        [SerializeField, Range(1, 3)] private int editorStartStage = 1;

        public RunState State { get; private set; }
        public StageDirector Director { get; private set; }
        public PlayerPilot Pilot => pilot;
        public int SelectedIndex { get; private set; }
        public int PilotCount => pilots.Length;
        public PilotData SelectedPilot => pilots[SelectedIndex];
        public PilotData PilotAt(int index) => pilots[index];
        public bool Paused { get; private set; }
        public float BombFlash => world.BombFlash;
        public Color BombTint => world.BombTint;
        public float DamageCue => world.DamageCue;
        public float SupplyCue => world.SupplyCue;
        public SupplyKind LastSupply => world.LastSupply;
        public bool StockWasFull => world.StockWasFull;
        public int Score => world.Score;
        public TouchFlightControls TouchControls { get; } = new();

        private void Start()
        {
            Application.targetFrameRate = 60;
            OpenSelection();
        }

        public void Select(int index)
        {
            if (pilots.Length == 0) return;

            SelectedIndex = (index % pilots.Length + pilots.Length) % pilots.Length;
        }

        public void OpenSelection()
        {
            TouchControls.Reset();
            world.ClearBattle();
            Paused = false;
            ChangeMusic(null);
            State = RunState.Selection;
            pilot.gameObject.SetActive(false);
            if (backdrop != null && stages.Length > 0)
                backdrop.Apply(stages[0].sky, stages[0].backgroundSprites, stages[0].backgroundTints, stages[0].horizonStart);
        }

        public void BeginRun()
        {
            if (PilotCount == 0 || stages.Length == 0) return;

            TouchControls.Reset();
            Paused = false;
            world.ResetScore();
            pilot.gameObject.SetActive(true);
            pilot.Equip(SelectedPilot);
            Director = new StageDirector(stages, world, pilot, backdrop);
            Director.Begin(Application.isEditor ? editorStartStage : 1);
            ChangeMusic(Director.Current.music);
            State = RunState.Playing;
        }

        public void TogglePause()
        {
            if (State != RunState.Playing) return;

            Paused = !Paused;
            TouchControls.Reset();
            world.SetCuesPaused(Paused);
            if (musicSource == null) return;
            if (Paused) musicSource.Pause();
            else musicSource.UnPause();
        }

        private void ChangeMusic(AudioClip clip)
        {
            if (musicSource == null || musicSource.clip == clip) return;

            musicSource.Stop();
            musicSource.clip = clip;
            if (clip != null) musicSource.Play();
        }

        private void Update()
        {
            if (ScreenFrame.Phone)
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // 브라우저가 세로 안내를 띄우면 보이지 않는 곳에서 전투가 진행되지 않게 한다.
                if (Screen.height > Screen.width)
                {
                    if (State == RunState.Playing && !Paused) OnApplicationPause(true);
                    return;
                }
#endif
                TouchControls.Read(State == RunState.Playing && !Paused);
                AdvanceTouch(Time.deltaTime);
                return;
            }

            if (State == RunState.Selection)
            {
                if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Select(SelectedIndex + 1);
                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) Select(SelectedIndex - 1);
                if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
                if (PilotCount > 0 && Input.GetKeyDown(KeyCode.Return)) BeginRun();
            }

            else if (Paused && Input.GetKeyDown(KeyCode.Tab)) OpenSelection();
            else if (State == RunState.Playing && Input.GetKeyDown(KeyCode.Escape)) TogglePause();
            else if (State == RunState.GameOver || State == RunState.Clear)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.R)) BeginRun();
                else if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab)) OpenSelection();
            }

            Advance(FlightInput.ReadKeyboard(), Time.deltaTime);
        }

        public void AdvanceTouch(float delta)
        {
            var flying = State == RunState.Playing && !Paused;
            if (flying && TouchControls.PausePressed)
            {
                pilot.CancelCharge();
                TogglePause();
                return;
            }
            if (TouchControls.ChargeCanceled) pilot.CancelCharge();
            Advance(flying ? TouchControls.Flight : default, delta);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private void OnApplicationFocus(bool focused)
        {
            if (!focused) OnApplicationPause(true);
        }
#endif

        private void OnApplicationPause(bool backgrounded)
        {
            if (!backgrounded || !ScreenFrame.Phone) return;
            TouchControls.Reset();
            if (State == RunState.Playing && !Paused)
            {
                pilot.CancelCharge();
                TogglePause();
            }
        }

        public void Advance(FlightInput input, float delta)
        {
            if (Paused) return;
            if (backdrop != null) backdrop.Advance(delta);
            if (State != RunState.Playing)
            {
                if (State == RunState.Clear && pilot.Invulnerable) pilot.AdvanceRecovery(delta);
                world.AdvanceCosmetics(delta);
                return;
            }

            // 한 프레임의 폭탄 입력은 한 번만 소비하며 화면 지연 시에도 충돌 단계를 제한한다.
            while (delta > 0.000001f && State == RunState.Playing)
            {
                var step = Mathf.Min(delta, 1f / 60f);
                delta -= step;
                if (Director.CombatActive)
                    pilot.Advance(input, step, world);
                else if (pilot.Invulnerable)
                    pilot.AdvanceRecovery(step);

                world.Advance(step, pilot);
                if (!pilot.Alive)
                {
                    // 기체의 잔류 증기와 충전은 끄고 마지막 피격 폭발은 결과 화면에서 끝까지 재생한다.
                    pilot.StopWeaponFields();
                    world.ClearBattle(letEffectsFinish: true);
                    ChangeMusic(null);
                    State = RunState.GameOver;
                    break;
                }

                var stageBefore = Director.Number;
                Director.Advance(step);
                if (stageBefore != Director.Number) ChangeMusic(Director.Current.music);
                if (Director.Phase == StagePhase.Clear)
                {
                    ChangeMusic(null);
                    State = RunState.Clear;
                }
                input = new FlightInput(input.Move, input.Fire, input.Charge);
            }
        }
    }
}
