using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Brasswind.Tests
{
    public sealed class FlightPlayTests
    {
        private const float Step = 1f / 60f;
        private static readonly Vector2[] Moves =
        {
            Vector2.zero, Vector2.left, Vector2.right, Vector2.up, Vector2.down,
            new(-1, -1), new(-1, 1), new(1, -1), new(1, 1)
        };

        // 백그라운드 검수에서만 실제 창 크기를 바꾸고 시뮬레이션 중간 프레임도 렌더링한다.
        private static bool ExtendedReview => !Application.isEditor &&
            !string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("BRASSWIND_QA_SIZE"));

        [UnitySetUp]
        public IEnumerator FitReviewWindow() => ReviewWindow.Fit();

        [UnityTest]
        public IEnumerator BurstSparksFreezeWithTheExplosionAndResetWhenReused()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.BeginRun();
            world.Burst(Vector2.zero, Color.white, .47f);
            var burst = world.GetComponentsInChildren<BurstEffect>().FirstOrDefault(effect =>
                effect.GetComponentsInChildren<SpriteRenderer>().Any(sprite =>
                    sprite.enabled && sprite.gameObject.name != "Impact"));
            var particles = burst.GetComponent<ParticleSystem>();
            var explosion = burst.GetComponentsInChildren<SpriteRenderer>().First(sprite => sprite.enabled && sprite.gameObject.name != "Impact");
            var samples = new ParticleSystem.Particle[64];
            var count = particles.GetParticles(samples);
            Assert.That(count, Is.EqualTo(42), "Bomb sparks on first frame");
            var lifetime = samples[0].remainingLifetime;
            var firstFrame = explosion.sprite;
            session.TogglePause();
            yield return new WaitForSecondsRealtime(.55f);
            Assert.That(particles.GetParticles(samples), Is.EqualTo(count), "Paused spark count");
            Assert.That(samples[0].remainingLifetime, Is.EqualTo(lifetime).Within(.001f));
            Assert.That(explosion.sprite, Is.SameAs(firstFrame));
            session.TogglePause();
            session.Advance(default, .10f);
            Assert.That(particles.GetParticles(samples), Is.EqualTo(count));
            Assert.That(samples[0].remainingLifetime, Is.EqualTo(lifetime - .10f).Within(.002f));
            Assert.That(explosion.sprite, Is.Not.SameAs(firstFrame));

            session.OpenSelection();
            session.BeginRun();
            world.Burst(Vector2.left, Color.cyan, .16f);
            Assert.That(world.GetComponentInChildren<BurstEffect>(), Is.SameAs(burst));
            Assert.That(particles.particleCount, Is.EqualTo(15), "Reused small burst");
            Assert.That(explosion.enabled, Is.False);
            session.Advance(default, .5f);
            Assert.That(burst.gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator DamagedPilotSteamFreezesInThePauseMenu()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.BeginRun();
            session.Advance(default, 1.6f);
            Assert.That(session.Pilot.TryHit(world), Is.True);
            session.Advance(default, Step);
            var steam = session.Pilot.GetComponentInChildren<SteamVent>().GetComponent<ParticleSystem>();
            var samples = new ParticleSystem.Particle[16];
            var count = steam.GetParticles(samples);
            Assert.That(count, Is.Positive);
            var lifetime = samples[0].remainingLifetime;
            session.TogglePause();
            yield return new WaitForSecondsRealtime(.30f);
            Assert.That(steam.GetParticles(samples), Is.EqualTo(count));
            Assert.That(samples[0].remainingLifetime, Is.EqualTo(lifetime).Within(.001f));
            session.TogglePause();
            session.Advance(default, .05f);
            steam.GetParticles(samples);
            Assert.That(samples[0].remainingLifetime, Is.EqualTo(lifetime - .05f).Within(.002f));
        }

        [UnityTest]
        public IEnumerator LastHitPlaysItsBurstAndClearsThePilotsChargeAndSteam()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            session.BeginRun();
            session.Advance(default, 1.6f);
            var pilot = session.Pilot;
            var steam = pilot.GetComponentInChildren<SteamVent>().GetComponent<ParticleSystem>();
            var charge = new FlightInput(Vector2.zero, charge: true);
            for (var hit = 0; hit < 2; hit++)
            {
                world.Fire(pilot.Position, Vector2.zero, 0, false, 1);
                session.Advance(charge, Step);
                Assert.That(pilot.HitsTaken, Is.EqualTo(hit + 1));
                session.Advance(charge, 1.5f);
            }
            Assert.That(steam.particleCount, Is.Positive);
            Assert.That(pilot.ChargeFraction, Is.EqualTo(1f));

            var impact = pilot.Position;
            world.Fire(impact, Vector2.zero, 0, false, 1);
            session.Advance(charge, Step);
            Assert.That(session.State, Is.EqualTo(RunState.GameOver));
            var burst = world.GetComponentInChildren<BurstEffect>();
            Debug.Log($"Game over: burst {burst != null}, steam {steam.particleCount}, charge {pilot.ChargeFraction}");
            Assert.That(burst, Is.Not.Null, "The final hit should reach its first rendered frame");
            Assert.That((Vector2)burst.transform.position, Is.EqualTo(impact));
            Assert.That(pilot.ChargeFraction, Is.Zero);
            Assert.That(steam.particleCount, Is.Zero);
            Assert.That(world.BulletCount, Is.Zero);
            Assert.That(world.EnemyCount, Is.Zero);
            var explosion = burst.GetComponentInChildren<SpriteRenderer>();
            var firstFrame = explosion.sprite;
            Assert.That(explosion.enabled, Is.True);
            Assert.That(firstFrame, Is.Not.Null);
            session.Advance(default, .12f);
            Assert.That(explosion.sprite, Is.Not.SameAs(firstFrame));
            session.Advance(default, .5f);
            Assert.That(burst.gameObject.activeSelf, Is.False);
            session.BeginRun();
            Assert.That(pilot.Lives, Is.EqualTo(3));
            Assert.That(world.GetComponentInChildren<BurstEffect>(), Is.Null);
        }

        [UnityTest]
        public IEnumerator StageBossesFitTheViewportAfterEntry()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            for (var stage = 1; stage <= 3; stage++)
            {
                session.Select(0);
                session.BeginRun();
                session.Director.Begin(stage);
                // 같은 시점의 보스전을 비교하도록 웨이브만 건너뛰고 보스전은 고정 입력으로 진행한다.
                for (var tick = 0; tick < 2400 && session.Director.Phase != StagePhase.Boss; tick++)
                {
                    world.ClearBullets();
                    foreach (var enemy in world.GetComponentsInChildren<EnemyUnit>()) enemy.TakeDamage(enemy.Health);
                    session.Advance(default, Step);
                }
                Assert.That(session.Director.Phase, Is.EqualTo(StagePhase.Boss));
                var boss = session.Director.Boss;
                boss.TakeDamage(boss.MaxHealth * 2 / 5);
                for (var tick = 0; tick < 293; tick++)
                    session.Advance(new FlightInput(Vector2.zero, tick >= 267, false), Step);

                Assert.That(boss.Phase, Is.EqualTo(2));
                var hull = boss.GetComponent<SpriteRenderer>();
                var bounds = hull.bounds;
                Assert.That(bounds.max.x, Is.LessThan(Playfield.HalfWidth));
                Assert.That(bounds.min.y, Is.GreaterThan(-Playfield.HalfHeight));
                Assert.That(bounds.max.y, Is.LessThan(Playfield.HalfHeight));
                if (!ExtendedReview) continue;
                yield return Capture($"boss-stage-{stage}");
                // 선체만 끈 두 번째 프레임을 저장해 투명 여백을 제외한 실제 픽셀 폭을 잰다.
                hull.enabled = false;
                try { yield return Capture($"boss-stage-{stage}-background"); }
                finally { hull.enabled = true; }
            }
        }

        [UnityTest]
        public IEnumerator DamageBlinkExpiresAfterTheBossFalls()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            var recovered = new List<int>();

            foreach (var stage in new[] { 1, 3 })
            {
                session.Select(stage == 1 ? 0 : 1);
                session.BeginRun();
                session.Director.Begin(stage);
                // 웨이브만 빨리 넘기고 보스 처치와 기체 피격은 실제 탄 충돌로 동시에 일으킨다.
                for (var tick = 0; tick < 2400 && session.Director.Phase != StagePhase.Boss; tick++)
                {
                    world.ClearBullets();
                    foreach (var enemy in world.GetComponentsInChildren<EnemyUnit>()) enemy.TakeDamage(enemy.Health);
                    session.Advance(default, Step);
                }
                Assert.That(session.Director.Phase, Is.EqualTo(StagePhase.Boss));
                session.Advance(default, 1f);
                var boss = session.Director.Boss;
                var pilot = session.Pilot;
                var art = pilot.GetComponent<SpriteRenderer>();
                world.Fire(boss.Position, Vector2.zero, 0f, true, boss.Health);
                world.Fire(pilot.Position, Vector2.zero, 0f, false, 1);
                session.Advance(default, Step);
                Assert.That(session.Director.Phase, Is.EqualTo(stage == 1 ? StagePhase.Transfer : StagePhase.Clear));
                Assert.That(pilot.Lives, Is.EqualTo(2));
                Assert.That(pilot.Invulnerable, Is.True);
                Assert.That(art.color.a, Is.LessThan(0.5f));

                if (stage == 1)
                {
                    session.TogglePause();
                    session.Advance(default, 2f);
                    Assert.That(art.color.a, Is.LessThan(0.5f));
                    Assert.That(pilot.Invulnerable, Is.True);
                    session.TogglePause();
                }
                session.Advance(default, 1.6f);
                Debug.Log($"Boss {stage} recovery: invulnerable {pilot.Invulnerable}, opacity {art.color.a}");
                Assert.That(art.sprite, Is.SameAs(session.SelectedPilot.FlightSprite(1)));
                if (!pilot.Invulnerable && Mathf.Approximately(art.color.a, 1f)) recovered.Add(stage);
            }
            Assert.That(recovered, Is.EqualTo(new[] { 1, 3 }), "The damaged ship must regain normal opacity");
        }

        [UnityTest]
        public IEnumerator IdleRunLosesAllLivesAndCanRestart()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            session.enabled = false;
            Assert.That(session.State, Is.EqualTo(RunState.Selection));
            yield return Capture("01-pilot-select");

            var renderer = session.Pilot.GetComponent<SpriteRenderer>();
            var renderInterval = ExtendedReview ? 2 : 60;
            for (var pilot = 0; pilot < session.PilotCount; pilot++)
            {
                session.OpenSelection();
                session.Select(pilot);
                if (pilot == 1) yield return Capture("02-pilot-two");
                session.BeginRun();
                Assert.That(renderer.sprite, Is.SameAs(session.SelectedPilot.damageSprites[0].flight));
                var samples = new Color32[3][];
                yield return ReadHudPortrait(pilot, 0, samples);
                var lastHits = 0;
                for (var i = 0; i < 3600 && session.State == RunState.Playing; i++)
                {
                    session.Advance(default, Step);
                    var hits = session.Pilot.HitsTaken;
                    if (hits != lastHits && session.Pilot.Alive)
                    {
                        Assert.That(hits, Is.EqualTo(lastHits + 1));
                        Assert.That(renderer.sprite, Is.SameAs(session.SelectedPilot.damageSprites[hits].flight));
                        yield return ReadHudPortrait(pilot, hits, samples);
                        if (pilot == 1) yield return Capture($"11-damage-{hits}");
                        lastHits = hits;
                    }
                    if (i % renderInterval == 0) yield return null;
                }
                Assert.That(lastHits, Is.EqualTo(2));
                Assert.That(session.State, Is.EqualTo(RunState.GameOver));
                Assert.That(session.Pilot.HitsTaken, Is.EqualTo(3));
            }
            yield return Capture("06-game-over");
            session.BeginRun();
            Assert.That(Object.FindFirstObjectByType<BattleWorld>().GetComponentsInChildren<BurstEffect>(), Is.Empty);
            yield return Capture("07-restart");
            Assert.That(renderer.sprite, Is.SameAs(session.SelectedPilot.damageSprites[0].flight));
            Assert.That(session.Pilot.Lives, Is.EqualTo(3));
            Assert.That(session.Pilot.Bombs, Is.EqualTo(session.SelectedPilot.weapons.startingBombs));
            Assert.That(session.Score, Is.Zero);
            Assert.That(session.Director.Number, Is.EqualTo(1));
            session.TogglePause();
            yield return Capture("05-pause");
            session.Advance(new FlightInput(Vector2.right, fire: true), 2f);
            Assert.That(session.Director.Phase, Is.EqualTo(StagePhase.Intro));
            session.TogglePause();
            session.Advance(default, 2f);
            Assert.That(session.Director.Phase, Is.EqualTo(StagePhase.Waves));
            session.OpenSelection();
            Assert.That(session.State, Is.EqualTo(RunState.Selection));
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator InspectorCanStartAtThirdStage()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var inspector = new UnityEditor.SerializedObject(session);
            inspector.FindProperty("editorStartStage").intValue = 3;
            inspector.ApplyModifiedPropertiesWithoutUndo();
            session.BeginRun();
            Assert.That(session.Director.Number, Is.EqualTo(3));
            Assert.That(session.Director.Current.displayName, Is.EqualTo("Eclipse Foundry"));
        }
#endif

        [UnityTest]
        public IEnumerator BothPilotsCanClearAllStagesUsingMovementAndWeapons()
        {
            yield return SceneManager.LoadSceneAsync("Brasswind");
            yield return null;
            var session = Object.FindFirstObjectByType<ShooterSession>();
            var world = Object.FindFirstObjectByType<BattleWorld>();
            session.enabled = false;
            var threats = new List<Bullet>();
            var enemies = new List<EnemyUnit>();
            var renderInterval = ExtendedReview ? 2 : 36;

            for (var pilot = 0; pilot < 2; pilot++)
            {
                session.OpenSelection();
                session.Select(pilot);
                session.BeginRun();
                var usedBomb = false;
                var releasedCharge = false;
                var bossPhases = 0;
                var encounterTime = new float[3];
                var frames = 0;
                var lastCapturedBoss = 0;
                var bombCapture = false;
                var lastCapturedStage = 1;
                for (; frames < 14400 && session.State == RunState.Playing; frames++)
                {
                    var director = session.Director;
                    var flying = director.CombatActive;
                    bool charge = flying && director.Number == 1 && director.Phase == StagePhase.Waves &&
                        frames >= 120 && frames <= 195;
                    if (flying && !charge && session.Pilot.ChargeFraction >= 0.99f) releasedCharge = true;
                    if (director.Phase == StagePhase.Boss)
                    {
                        encounterTime[director.Number - 1] += Step;
                        bossPhases |= 1 << director.Boss.Phase;
                    }

                    var move = Vector2.zero;
                    var bomb = false;
                    if (flying)
                    {
                        world.GetComponentsInChildren(true, threats);
                        world.GetComponentsInChildren(true, enemies);
                        move = ChooseMove(session, enemies, threats, out var risk);
                        if ((!usedBomb && director.Number == 1 && director.Phase == StagePhase.Boss && director.Boss.Phase == 2)
                            || risk > 3f && !session.Pilot.Invulnerable)
                        {
                            bomb = session.Pilot.Bombs > 0;
                            usedBomb |= bomb;
                        }
                    }

                    if (pilot == 0 && frames == 390) yield return Capture("03-flight");
                    if (frames == 195) yield return Capture($"12-charge-{pilot+1}");
                    if (pilot == 1 && frames == 390) yield return Capture("03-flight-seo");
                    if (pilot == 0 && director.Number > lastCapturedBoss && director.Phase == StagePhase.Boss && director.Boss.Phase == 2)
                    {
                        yield return Capture(director.Number == 1 ? "04-boss" : $"04-boss-{director.Number}");
                        lastCapturedBoss = director.Number;
                    }
                    if (pilot == 0 && director.Number > lastCapturedStage && director.Phase == StagePhase.Waves)
                    {
                        yield return Capture($"08-stage-{director.Number}");
                        lastCapturedStage = director.Number;
                    }

                    session.Advance(new FlightInput(move, fire: true, charge: charge, bomb: bomb), Step);
                    if (bomb && !bombCapture)
                    {
                        yield return Capture(pilot == 0 ? "10-bomb" : "10-bomb-seo");
                        bombCapture = true;
                    }
                    if (frames % renderInterval == 0) yield return null;
                }

                Debug.Log($"Pilot {pilot + 1}: {session.State}, stage {session.Director.Number}, " +
                    $"phase {session.Director.Phase}, lives {session.Pilot.Lives}, score {session.Score}, simulation frames {frames}");
                foreach (var seconds in encounterTime) Assert.That(seconds, Is.InRange(9f, 60f));
                Assert.That(releasedCharge, Is.True, "Charge input never reached release");
                Assert.That(usedBomb, Is.True, "Bomb path was not exercised");
                Assert.That(session.State, Is.EqualTo(RunState.Clear));
                Assert.That(session.Director.Number, Is.EqualTo(3));
                Assert.That(session.Score, Is.GreaterThanOrEqualTo(13500));
                Assert.That(bossPhases, Is.EqualTo(14), "Expected to see all three boss phases");
                if (pilot == 0)
                {
                    session.Advance(default, 0.65f);
                    yield return Capture("09-clear");
                }
            }
        }

        private static IEnumerator ReadHudPortrait(int pilot, int damage, Color32[][] samples)
        {
            if (Application.isEditor) yield break;
            yield return new WaitForEndOfFrame();
            var viewport = ScreenFrame.Fit(Screen.width, Screen.height);
            var scale = viewport.width / ScreenFrame.Width;
            var x = Mathf.RoundToInt(viewport.x + 344f * scale);
            var y = Mathf.RoundToInt(Screen.height - viewport.y - 52f * scale);
            var width = Mathf.Max(1, Mathf.RoundToInt(47f * scale));
            var height = Mathf.Max(1, Mathf.RoundToInt(49f * scale));
            var icon = new Texture2D(width, height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = null;
                icon.ReadPixels(new Rect(x, y, width, height), 0, 0);
                icon.Apply();
                samples[damage] = icon.GetPixels32();
                var output = System.Environment.GetEnvironmentVariable("BRASSWIND_QA_SHOTS");
                if (!string.IsNullOrEmpty(output))
                {
                    var directory = Path.Combine(output, "hud-portraits");
                    Directory.CreateDirectory(directory);
                    File.WriteAllBytes(Path.Combine(directory, $"pilot-{pilot + 1}-damage-{damage}.png"), icon.EncodeToPNG());
                }
                if (damage > 0)
                {
                    // 불투명도 97%인 HUD 뒤 배경의 움직임은 24단계의 색차를 만들 수 없다.
                    var changed = 0;
                    for (var i = 0; i < samples[damage].Length; i++)
                    {
                        var before = samples[damage - 1][i];
                        var after = samples[damage][i];
                        if (Mathf.Max(Mathf.Abs(after.r - before.r), Mathf.Abs(after.g - before.g),
                            Mathf.Abs(after.b - before.b)) >= 24) changed++;
                    }
                    Debug.Log($"HUD portrait {pilot + 1}, damage {damage}, {width}x{height}: {changed} changed pixels");
                    Assert.That(changed, Is.GreaterThanOrEqualTo(3), "Visible damage state in the rendered HUD");
                }
            }
            finally
            {
                RenderTexture.active = previous;
                Object.Destroy(icon);
            }
        }

        private static IEnumerator Capture(string name)
        {
            var directory = System.Environment.GetEnvironmentVariable("BRASSWIND_QA_SHOTS");
            if (Application.isEditor || string.IsNullOrEmpty(directory)) yield break;

            yield return new WaitForEndOfFrame();
            var texture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = null;
                texture.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
                texture.Apply();
                var middle = texture.GetPixel(texture.width / 2, texture.height / 2);
                var upper = texture.GetPixel(texture.width / 4, texture.height * 3 / 4);
                var lower = texture.GetPixel(texture.width / 4, texture.height / 4);
                Assert.That(middle.maxColorComponent + upper.maxColorComponent + lower.maxColorComponent,
                    Is.GreaterThan(0.05f), $"No rendered frame for {name}");
                if (ExtendedReview)
                {
                    CheckRenderedViewport(texture, name);
                    if (name.StartsWith("03-flight"))
                        yield return CheckSilhouette(texture, Object.FindFirstObjectByType<PlayerPilot>().GetComponent<SpriteRenderer>(), name);
                    if (name.StartsWith("04-boss"))
                        yield return CheckSilhouette(texture, Object.FindFirstObjectByType<BossUnit>().GetComponent<SpriteRenderer>(), name);
                }
                Directory.CreateDirectory(directory);
                File.WriteAllBytes(Path.Combine(directory, name + ".png"), texture.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                Object.Destroy(texture);
            }
        }

        private static void CheckRenderedViewport(Texture2D texture, string screenName)
        {
            var width = texture.width;
            var height = texture.height;
            var viewport = ScreenFrame.Fit(width, height);
            // 셰이더를 잃은 오브젝트는 Unity의 분홍색 오류 재질로 표시된다.
            var pixels = texture.GetPixels32();
            var magenta = 0;
            for (var y = 0; y < height; y += 5)
            {
                for (var x = 0; x < width; x += 5)
                {
                    var pixel = pixels[y * width + x];
                    if (pixel.r > 247 && pixel.g < 12 && pixel.b > 247) magenta++;
                }
            }
            Assert.That(magenta, Is.LessThan(5), $"{screenName}: magenta error-color samples");
            // 좌우 또는 상하 여백에 이전 프레임과 HUD가 새어 나오지 않는지 실제 픽셀을 읽는다.
            if (viewport.x >= 4f)
            {
                Assert.That(texture.GetPixel((int)viewport.x / 2, height / 2).maxColorComponent, Is.LessThan(.03f), screenName);
                Assert.That(texture.GetPixel(width - 1 - (int)viewport.x / 2, height / 2).maxColorComponent, Is.LessThan(.03f), screenName);
            }
            if (viewport.y >= 4f)
            {
                Assert.That(texture.GetPixel(width / 2, (int)viewport.y / 2).maxColorComponent, Is.LessThan(.03f), screenName);
                Assert.That(texture.GetPixel(width / 2, height - 1 - (int)viewport.y / 2).maxColorComponent, Is.LessThan(.03f), screenName);
            }
        }

        private static IEnumerator CheckSilhouette(Texture2D shown, SpriteRenderer actor, string name)
        {
            // 같은 위치에서 스프라이트만 한 번 숨긴 뒤, 실제 프레임 간 차이를 측정한다.
            Assert.That(actor.enabled && actor.sprite != null, Is.True, name);
            var view = Camera.main;
            var min = view.WorldToScreenPoint(actor.bounds.min);
            var max = view.WorldToScreenPoint(actor.bounds.max);
            var x = Mathf.Clamp(Mathf.FloorToInt(min.x), 0, shown.width - 1);
            var y = Mathf.Clamp(Mathf.FloorToInt(min.y), 0, shown.height - 1);
            var width = Mathf.Min(Mathf.CeilToInt(max.x), shown.width) - x;
            var height = Mathf.Min(Mathf.CeilToInt(max.y), shown.height) - y;
            Assert.That(width * height, Is.GreaterThan(80), name);
            var hidden = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                actor.enabled = false;
                yield return new WaitForEndOfFrame();
                hidden.ReadPixels(new Rect(x,y,width,height), 0, 0);
                hidden.Apply();
                var visible = shown.GetPixels(x,y,width,height);
                var background = hidden.GetPixels32();
                var distinct = 0;
                for (var i = 0; i < visible.Length; i++)
                {
                    Color32 pixel = visible[i];
                    var other = background[i];
                    if (Mathf.Max(Mathf.Abs(pixel.r-other.r), Mathf.Abs(pixel.g-other.g), Mathf.Abs(pixel.b-other.b)) >= 32)
                        distinct++;
                }
                var fraction = distinct / (float)visible.Length;
                Debug.Log($"{name} at {shown.width}x{shown.height}: silhouette contrast {fraction:P1}");
                Assert.That(fraction, Is.GreaterThan(.065f), $"{name}: visible silhouette against the stage");
            }
            finally
            {
                actor.enabled = true;
                Object.Destroy(hidden);
            }
        }

        private static Vector2 ChooseMove(ShooterSession session, List<EnemyUnit> enemies, List<Bullet> threats,
            out float minimumRisk)
        {
            var pilot = session.Pilot;
            var start = pilot.Position;
            var kit = session.SelectedPilot.weapons;
            EnemyUnit target = null;
            var priority = float.PositiveInfinity;
            foreach (var enemy in enemies)
            {
                if (!enemy.gameObject.activeSelf || enemy.Defeated || enemy.Position.x < start.x + 0.65f) continue;
                var value = Mathf.Abs(start.y - enemy.Position.y) * 0.45f + (enemy.Position.x - start.x) * 0.29f;
                if (value >= priority) continue;
                priority = value;
                target = enemy;
            }

            var best = Vector2.zero;
            var bestScore = float.PositiveInfinity;
            minimumRisk = float.PositiveInfinity;
            var boss = session.Director.Phase == StagePhase.Boss;
            var desired = new Vector2(boss ? 0.45f : -4.0f, 0f);
            if (target != null)
            {
                var travel = Mathf.Max(0f, target.Position.x - desired.x) / kit.shotSpeed;
                var targetVelocity = (target.Position - target.PreviousPosition) / Step;
                desired.y = Mathf.Clamp(target.Position.y + targetVelocity.y * travel * 0.75f, -4.75f, 4.15f);
            }

            foreach (var move in Moves)
            {
                var future = pilot.ClampPosition(start + move.normalized * (kit.moveSpeed * 0.22f));
                var risk = 0f;
                foreach (var bullet in threats)
                {
                    if (!bullet.gameObject.activeSelf || bullet.Friendly || (bullet.Position - start).sqrMagnitude > 36f)
                        continue;

                    var end = bullet.Position + (bullet.Position - bullet.PreviousPosition) * (0.33f / Step);
                    if (SweptHit.Circle(start, future, bullet.Position, end, bullet.Radius + 0.29f, out var impact))
                        risk += 9f - impact * 4f;
                }

                foreach (var enemy in enemies)
                {
                    if (!enemy.gameObject.activeSelf || enemy.Defeated) continue;
                    var end = enemy.Position + (enemy.Position - enemy.PreviousPosition) * (0.26f / Step);
                    if (SweptHit.Circle(start, future, enemy.Position, end, enemy.Radius + 0.35f, out _))
                        risk += 12f;
                }

                minimumRisk = Mathf.Min(minimumRisk, risk);
                var difference = future - desired;
                var cost = risk + Mathf.Abs(difference.x) * 0.22f + Mathf.Abs(difference.y) * 0.76f;
                if (cost >= bestScore) continue;

                bestScore = cost;
                best = move;
            }
            return best;
        }
    }
}
