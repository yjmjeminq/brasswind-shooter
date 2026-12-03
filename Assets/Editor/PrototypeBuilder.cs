using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Brasswind.Editor
{
    public static class PrototypeBuilder
    {
        public const string ScenePath = "Assets/Scenes/Brasswind.unity";
        private const string Prefabs = "Assets/Prefabs";
        private const string Data = "Assets/ScriptableObjects";

        [MenuItem("Tools/Shooter/Build Prototype Scene")]
        public static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            BuildBatch();
        }

        public static void BuildBatch()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(Prefabs);
            Directory.CreateDirectory(Data);
            ConfigureProject();

            // 재실행 시 씬과 인스펙터에서 수정한 참조를 보존한다.
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                EditorSceneManager.OpenScene(ScenePath);
            else
                BuildScene();

            var listener = Object.FindFirstObjectByType<AudioListener>();
            if (listener != null && !listener.TryGetComponent<OutputPeakLimiter>(out _))
            {
                listener.gameObject.AddComponent<OutputPeakLimiter>();
                EditorSceneManager.SaveScene(listener.gameObject.scene);
            }

            // 시작 씬만 앞에 두고 사용자가 추가한 씬의 순서와 활성 상태를 보존한다.
            var buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            buildScenes.RemoveAll(entry => entry.path == ScenePath);
            buildScenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log($"Brasswind scene ready: {ScenePath}");
        }

        public static void BuildWindows()
        {
            BuildBatch();
            const string output = "Builds/Windows/Brasswind.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, output,
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Windows build result: {report.summary.result}");

            Debug.Log($"Brasswind Windows build succeeded: {report.summary.totalSize} bytes");
        }

        public static void InstallVerifiedAssets()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var world = Object.FindFirstObjectByType<BattleWorld>();
            Apply(world, so =>
            {
                var property = so.FindProperty("enemyBurstSound");
                if (property.objectReferenceValue == null)
                    property.objectReferenceValue = Clip("explosionCrunch_000");
            });

            for (var i = 0; i < 2; i++)
            {
                var pilot = CreatePilot(i);
                AssignDefaultCues(pilot, i);
                AssignWeaponFields(pilot, i);
                EditorUtility.SetDirty(pilot);
            }

            var pilotPath = Prefabs + "/Pilot.prefab";
            var pilotRoot = PrefabUtility.LoadPrefabContents(pilotPath);
            try
            {
                var pilot = pilotRoot.GetComponent<PlayerPilot>();
                var fields = new SerializedObject(pilot);
                var needsWeapon = fields.FindProperty("weaponField").objectReferenceValue == null;
                var needsSteam = fields.FindProperty("steam").objectReferenceValue == null;
                if (needsWeapon) AddWeaponRenderer(pilot);
                if (needsSteam) AddSteam(pilot, new Vector2(-.68f,0f), new Vector2(-1.45f,.58f));
                if (needsWeapon || needsSteam) PrefabUtility.SaveAsPrefabAsset(pilotRoot, pilotPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(pilotRoot);
            }

            var bossPath = Prefabs + "/Boss.prefab";
            var bossRoot = PrefabUtility.LoadPrefabContents(bossPath);
            try
            {
                var boss = bossRoot.GetComponent<BossUnit>();
                if (new SerializedObject(boss).FindProperty("steam").objectReferenceValue == null)
                {
                    AddSteam(boss, new Vector2(-.74f,.60f), new Vector2(1.15f,.96f));
                    PrefabUtility.SaveAsPrefabAsset(bossRoot, bossPath);
                    var warden = AssetDatabase.LoadAssetAtPath<BossSpec>(Data + "/Boss_01.asset");
                    if (warden != null && warden.sprite == PrototypeArt.Enemy(0, true))
                    {
                        warden.emitsSteam = true;
                        EditorUtility.SetDirty(warden);
                    }
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(bossRoot);
            }

            var sine = AssetDatabase.LoadAssetAtPath<EnemySpec>(Data + "/Enemy_Sine.asset");
            if (sine != null && sine.sprite == PrototypeArt.Enemy(1, false) &&
                (sine.flightFrames == null || sine.flightFrames.Length == 0))
            {
                SetButterflyFrames(sine);
                EditorUtility.SetDirty(sine);
            }

            for (var index = 0; index < 3; index++)
            {
                var boss = AssetDatabase.LoadAssetAtPath<BossSpec>($"{Data}/Boss_{index+1:00}.asset");
                if (boss == null || boss.sprite != PrototypeArt.Enemy(index, true) ||
                    (boss.flightFrames != null && boss.flightFrames.Length != 0)) continue;
                AssignBossFrames(boss, index);
                EditorUtility.SetDirty(boss);
            }

            var prefabPath = Prefabs + "/Burst.prefab";
            var effect = PrefabUtility.LoadPrefabContents(prefabPath);
            if (effect.transform.Find("Explosion sprite") == null)
            {
                ApplyExplosionArt(effect.GetComponent<BurstEffect>());
                PrefabUtility.SaveAsPrefabAsset(effect, prefabPath);
            }
            PrefabUtility.UnloadPrefabContents(effect);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static AudioClip Clip(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/ThirdParty/KenneySciFi/{name}.ogg");
        }

        private static void AssignDefaultCues(PilotData data, int index)
        {
            if (data.shotSound == null) data.shotSound = Clip(index == 0 ? "laserSmall_000" : "laserSmall_003");
            if (data.chargeSound == null) data.chargeSound = Clip(index == 0 ? "laserLarge_002" : "laserLarge_004");
            if (data.bombSound == null)
            {
                var name = index == 0 ? "shaman_bells_bangul" : "buk_drum";
                data.bombSound = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/ThirdParty/GurumJoseon/{name}.ogg");
                if (data.bombSound == null)
                    data.bombSound = Clip(index == 0 ? "forceField_002" : "lowFrequency_explosion_000");
            }
            if (data.hitSound == null) data.hitSound = Clip("impactMetal_003");
        }

        private static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = Vector3.back * 10f;
            camera.orthographic = true;
            camera.orthographicSize = Playfield.HalfHeight;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.allowHDR = false;
            camera.gameObject.AddComponent<ScreenFrame>();
            camera.gameObject.AddComponent<AudioListener>();

            var background = new GameObject("Three parallax bands").AddComponent<ParallaxBackdrop>();
            var scrollSpeeds = new[] { 0.28f, 1.12f, 3.15f };
            var bands = new ParallaxBand[scrollSpeeds.Length];
            for (var i = 0; i < bands.Length; i++)
            {
                var band = Child($"Band {i + 1}", background.transform).AddComponent<ParallaxBand>();
                var left = Child("Left tile", band.transform).AddComponent<SpriteRenderer>();
                var right = Child("Right tile", band.transform).AddComponent<SpriteRenderer>();
                left.sortingOrder = right.sortingOrder = -30 + i * 3;
                Apply(band, so =>
                {
                    so.FindProperty("speed").floatValue = scrollSpeeds[i];
                    Ref(so, "leftTile", left);
                    Ref(so, "rightTile", right);
                });
                bands[i] = band;
            }
            Apply(background, so =>
            {
                Ref(so, "sceneCamera", camera);
                Refs(so, "bands", bands);
            });

            var data = CreateStages();
            var pilots = new[] { CreatePilot(0), CreatePilot(1) };
            var world = new GameObject("Combat world").AddComponent<BattleWorld>();
            var pilot = (GameObject)PrefabUtility.InstantiatePrefab(CreatePilotPrefab(pilots[0]).gameObject, scene);
            pilot.transform.position = new Vector3(-7.2f, 0f, 0f);
            var cues = Child("Combat audio", world.transform).AddComponent<AudioSource>();
            cues.playOnAwake = false;

            Apply(world, so =>
            {
                Ref(so, "bulletPrefab", CreateBullet());
                Ref(so, "enemyPrefab", CreateActor<EnemyUnit>("Enemy", "ShooterEnemy", 6));
                Ref(so, "bossPrefab", CreateActor<BossUnit>("Boss", "ShooterEnemy", 7));
                Ref(so, "effectPrefab", CreateEffect());
                Ref(so, "fxAudio", cues);
                Ref(so, "enemyBurstSound", Clip("explosionCrunch_000"));
            });

            var session = new GameObject("Shooter Session").AddComponent<ShooterSession>();
            var music = Child("Stage music", session.transform).AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.volume = 0.62f;
            Apply(session, so =>
            {
                Ref(so, "world", world);
                Ref(so, "pilot", pilot.GetComponent<PlayerPilot>());
                Ref(so, "backdrop", background);
                Ref(so, "musicSource", music);
                Refs(so, "stages", data);
                Refs(so, "pilots", pilots);
            });

            var hud = new GameObject("Flight HUD").AddComponent<FlightHud>();
            Apply(hud, so => Ref(so, "session", session));
            background.Apply(data[0].sky, data[0].backgroundSprites, data[0].backgroundTints, data[0].horizonStart);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Could not save prototype scene");
        }

        private static void ConfigureProject()
        {
            PlayerSettings.companyName = "Brasswind";
            PlayerSettings.productName = "Brasswind Yard Patrol";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            var tags = tagManager.FindProperty("tags");
            foreach (var group in new[] { "ShooterPilot", "ShooterEnemy", "ShooterProjectile", "ShooterEffect" })
            {
                var registered = false;
                for (var i = 0; i < tags.arraySize; i++)
                    if (tags.GetArrayElementAtIndex(i).stringValue == group) registered = true;
                if (!registered)
                {
                    var slot = tags.arraySize;
                    tags.InsertArrayElementAtIndex(slot);
                    tags.GetArrayElementAtIndex(slot).stringValue = group;
                }

                var empty = -1;
                var found = false;
                for (var i = 8; i < layers.arraySize; i++)
                {
                    var value = layers.GetArrayElementAtIndex(i).stringValue;
                    if (value == group) found = true;
                    if (empty < 0 && string.IsNullOrEmpty(value)) empty = i;
                }
                if (!found && empty < 0) throw new InvalidOperationException($"No free layer for {group}");
                if (!found) layers.GetArrayElementAtIndex(empty).stringValue = group;
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static PilotData CreatePilot(int index)
        {
            return Asset<PilotData>(index == 0 ? "Pilot_Yun" : "Pilot_Seo", pilot =>
            {
                var teal = new Color(0.41f, 0.92f, 0.81f);
                var copper = new Color(1f, 0.68f, 0.39f);
                pilot.displayName = index == 0 ? "Yun Haerin" : "Seo Mina";
                pilot.nativeName = index == 0 ? "윤해린" : "서미나";
                pilot.age = index == 0 ? 29 : 32;
                pilot.craftName = index == 0 ? "Jade Kestrel" : "Copper Magpie";
                var sceneName = index == 0 ? "HanRiverLeap" : "HarborDescent";
                pilot.departureArt = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/DepartureArt/{sceneName}.png");
                pilot.infoOnRight = index == 1;
                pilot.description = index == 0
                    ? "Seoul test pilot. A jade gauntlet channels her piercing lance."
                    : "Busan rescue engineer. Twin resonators cast a wide barrage.";
                pilot.nativeDescription = index == 0
                    ? "서울 도심 항로의 시험비행사. 비취 장갑으로 관통 광창을 쏜다."
                    : "부산 항만의 공중 구조기사. 쌍공명기로 넓은 탄막을 펼친다.";
                pilot.accent = index == 0 ? teal : copper;
                pilot.weapons = index == 0
                    ? new WeaponKit { glow = teal, shotDamage = 5, bombDamage = 53, bombShield = 1.65f }
                    : new WeaponKit
                    {
                        moveSpeed = 6.2f, shotInterval = 0.19f, shotLanes = 2, shotDamage = 4, shotSpeed = 16f,
                        spreadPairs = 2, spreadAngle = 15f, chargeTime = 0.96f, chargeSpreadPairs = 2,
                        chargeDamage = 15, chargePierces = false, bombDamage = 82, bombShield = 0.65f,
                        glow = new Color(1f, 0.937f, 0.749f), bombTint = new Color(1f, 0.56f, 0.30f)
                    };
                PaintedPilotArt.SetGlovePositions(pilot.weapons, index);
                AssignDefaultCues(pilot, index);
                AssignWeaponFields(pilot, index);
                for (var damage = 0; damage < pilot.damageSprites.Length; damage++)
                {
                    var still = PrototypeArt.PilotFigure(index, damage);
                    pilot.damageSprites[damage] = new DamageSpriteSet
                    {
                        flight = still,
                        portrait = PrototypeArt.Portrait(index, damage),
                        flightFrames = new[] { still, PrototypeArt.PilotFigure(index, damage, 1),
                            still, PrototypeArt.PilotFigure(index, damage, 2) }
                    };
                }
            });
        }

        private static void SetButterflyFrames(EnemySpec config)
        {
            var frames = new Sprite[9];
            if (CombatMachineAtlas.Available)
            {
                for (var frame = 0; frame < frames.Length; frame++)
                    frames[frame] = PrototypeArt.Enemy(1, false, frame);
                config.sprite = frames[0];
                config.flightFrames = frames;
                config.framesPerSecond = 12f;
                config.muzzleOffsetInRadii = Vector2.zero;
                return;
            }
            for (var i = 0; i < frames.Length; i++)
            {
                var path = $"Assets/ThirdParty/FieraRyanButterfly/moth_{i * 3:000}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) return;

                if (importer.textureType != TextureImporterType.Sprite ||
                    importer.spriteImportMode != SpriteImportMode.Single || importer.spritePixelsPerUnit != 148f)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 148f;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }

                frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (frames[i] == null) return;
            }

            config.sprite = frames[0];
            config.flightFrames = frames;
            // 나비는 날개가 접혀도 몸통 한가운데의 코어에서 조준탄을 발사한다.
            config.muzzleOffsetInRadii = Vector2.zero;
        }

        private static void AssignWeaponFields(PilotData pilot, int index)
        {
            if (pilot.chargeField == null) pilot.chargeField = PrototypeArt.WeaponField(index, false);
            if (pilot.bombField == null)
            {
                pilot.bombField = PrototypeArt.WeaponField(index, true);
                pilot.bombFieldScale = index == 0 ? 1.35f : 3.1f;
            }
        }

        private static StageSpec[] CreateStages()
        {
            var enemies = new EnemySpec[3];
            for (var i = 0; i < enemies.Length; i++)
            {
                var index = i;
                enemies[i] = Asset<EnemySpec>("Enemy_" + (EnemyMovement)i, config =>
                {
                    config.movement = (EnemyMovement)index;
                    config.sprite = PrototypeArt.Enemy(index, false);
                    if (config.movement == EnemyMovement.Sine) SetButterflyFrames(config);
                    config.speed = 3.65f - index * 0.48f;
                    config.health = 10 + index * 5;
                    config.score = 120 + index * 65;
                    config.bulletSpeed = 4.6f + index * 0.44f;
                    config.fireInterval = 1.65f - index * 0.19f;
                    config.stopX = 0.48f;
                    config.haltSeconds = 2.3f;
                });
            }

            var colors = new[] { new Color(0.064f, 0.117f, 0.178f), new Color(0.088f, 0.082f, 0.147f),
                new Color(0.135f, 0.079f, 0.115f) };
            var names = new[] { "Signal Yard", "Furnace Port", "Eclipse Foundry" };
            var bosses = new[] { "Switchyard Warden", "Copper Leviathan", "Eclipse Engine" };
            var stageNamesKo = new[] { "한강 철도", "부산 항만", "일식 주조소" };
            var bossNamesKo = new[] { "분기선 파수기관", "청동 이무기", "일식 천문기" };
            var output = new StageSpec[3];
            for (var i = 0; i < output.Length; i++)
            {
                var index = i;
                var wave = Asset<WaveSpec>($"Wave_{i + 1:00}", config => config.spawns = Schedule(index, enemies));
                var boss = Asset<BossSpec>($"Boss_{i + 1:00}", config =>
                {
                    config.displayName = bosses[index];
                    config.nativeName = bossNamesKo[index];
                    config.volleySignal = PrototypeArt.VolleySignal();
                    config.sprite = PrototypeArt.Enemy(index, true);
                    config.emitsSteam = index == 0;
                    AssignBossFrames(config, index);
                    ConfigureBossHull(config, index);
                    config.health = 182 + index * 69;
                    config.score = 2800 + index * 1700;
                    config.patternSpeed = 0.88f + index * 0.14f;
                    config.bulletSpeed = 4.75f + index * 0.38f;
                    config.verticalTravel = 1.55f + index * 0.25f;
                });
                output[i] = Asset<StageSpec>($"Stage_{i + 1:00}", config =>
                {
                    config.displayName = names[index];
                    config.nativeName = stageNamesKo[index];
                    config.wave = wave;
                    config.boss = boss;
                    config.sky = colors[index];
                    config.horizonStart = index == 0 ? .82f : 0f;
                    config.enemyHealthScale = 1f + index * 0.23f;
                    config.projectileSpeedScale = 1f + index * 0.14f;
                    for (var depth = 0; depth < config.backgroundSprites.Length; depth++)
                        config.backgroundSprites[depth] = PrototypeArt.Terrain(index, depth);
                });
            }

            return output;
        }

        private static void ConfigureBossHull(BossSpec boss, int index)
        {
            // 원화의 선체 윤곽과 포구를 스프라이트 피벗 기준 로컬 단위로 맞춘다.
            switch (index)
            {
                case 0:
                    boss.visualScale = 1.85f;
                    boss.muzzleOffsetInRadii = new(-1.037f, .02f);
                    boss.splitMuzzleOffset = new(.115f, .169f);
                    boss.hull = new HullCapsule[]
                    {
                        new(new(-.954f, -.008f), new(1.085f, -.008f), .285f),
                        new(new(-1.262f, -.369f), new(.977f, -.354f), .185f),
                        new(new(-1.569f, -.531f), new(-1.108f, -.369f), .046f),
                        new(new(1.077f, -.115f), new(1.554f, -.085f), .231f),
                        new(new(-.738f, .523f), new(-.738f, .185f), .108f),
                    };
                    break;
                case 1:
                    boss.visualScale = 2.1f;
                    boss.muzzleOffsetInRadii = new(-1.458f, .02f);
                    boss.splitMuzzleOffset = new(.208f, .092f);
                    boss.hull = new HullCapsule[]
                    {
                        new(new(-1.569f, 0f), new(-.992f, 0f), .1f),
                        new(new(-1.054f, -.008f), new(-.369f, -.046f), .238f),
                        new(new(-.392f, -.046f), new(.346f, -.1f), .169f),
                        new(new(.308f, -.092f), new(1.054f, -.015f), .108f),
                        new(new(1.023f, -.015f), new(1.462f, .2f), .062f),
                        new(new(1.046f, -.023f), new(1.523f, -.285f), .062f),
                    };
                    break;
                default:
                    boss.visualScale = 2.25f;
                    boss.muzzleOffsetInRadii = new(-1.485f, .04f);
                    boss.splitMuzzleOffset = new(1.054f, .246f);
                    boss.hull = new HullCapsule[]
                    {
                        new(new(-1.662f, .046f), new(-.623f, .046f), .027f),
                        new(new(-1.115f, .038f), new(-.485f, .038f), .069f),
                        new(new(-.646f, .038f), new(-.208f, -.015f), .146f),
                        new(new(.023f, -.062f), new(.515f, .085f), .492f),
                        new(new(-.123f, -.254f), new(.092f, -.454f), .185f),
                        new(new(.7f, .008f), new(1.277f, .046f), .177f),
                        new(new(1.169f, .092f), new(1.562f, .138f), .054f),
                    };
                    break;
            }
        }

        private static void AssignBossFrames(BossSpec boss, int index)
        {
            boss.flightFrames = new Sprite[6];
            for (var frame = 0; frame < boss.flightFrames.Length; frame++)
                boss.flightFrames[frame] = PrototypeArt.Enemy(index, true, frame);
        }

        private static WaveSpawn[] Schedule(int stage, EnemySpec[] enemies)
        {
            WaveSpawn Spawn(float time, int enemy, float height, float offset = 0f)
            {
                return new WaveSpawn { seconds = time, enemy = enemies[enemy], height = height, entryOffset = offset };
            }

            return stage switch
            {
                0 => new[]
                {
                    Spawn(0.55f, 0, 0f), Spawn(1.2f, 0, 0.42f), Spawn(1.9f, 0, -0.42f),
                    Spawn(4f, 1, 0.23f), Spawn(4.45f, 1, -0.32f),
                    Spawn(7.3f, 2, 0.52f), Spawn(7.9f, 0, -0.26f), Spawn(8.6f, 0, 0.19f),
                    Spawn(11.2f, 2, -0.5f), Spawn(12.0f, 1, 0.37f)
                },
                1 => new[]
                {
                    Spawn(0.5f, 1, 0.45f), Spawn(0.5f, 1, -0.45f, 0.9f), Spawn(2.3f, 0, 0f),
                    Spawn(4.0f, 2, 0.57f), Spawn(4.3f, 2, -0.5f), Spawn(5.8f, 0, 0.22f),
                    Spawn(7.6f, 1, -0.18f), Spawn(8.2f, 1, 0.33f), Spawn(9.0f, 0, -0.61f),
                    Spawn(11.1f, 2, 0f), Spawn(12.5f, 1, 0.56f), Spawn(12.5f, 1, -0.58f, 1.1f)
                },
                _ => new[]
                {
                    Spawn(0.5f, 2, 0.5f), Spawn(0.5f, 2, -0.5f, 1.1f), Spawn(2.1f, 0, 0f),
                    Spawn(3.4f, 1, 0.12f), Spawn(3.9f, 1, -0.30f), Spawn(4.7f, 0, 0.62f),
                    Spawn(6.2f, 2, 0.43f), Spawn(6.8f, 1, -0.55f), Spawn(7.6f, 0, 0.0f),
                    Spawn(9.2f, 2, -0.42f), Spawn(9.2f, 2, 0.39f, 1.4f), Spawn(10.3f, 1, 0.21f),
                    Spawn(12.1f, 0, 0.64f), Spawn(12.9f, 1, 0f), Spawn(13.2f, 0, -0.62f)
                }
            };
        }

        private static PlayerPilot CreatePilotPrefab(PilotData data)
        {
            return Prefab<PlayerPilot>("Pilot", "ShooterPilot", root =>
            {
                var renderer = root.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 12;
                renderer.sprite = data.FlightSprite(0);
                var pilot = root.AddComponent<PlayerPilot>();
                Apply(pilot, so => Ref(so, "art", renderer));
                AddWeaponRenderer(pilot);
                AddSteam(pilot, new Vector2(-.68f,0f), new Vector2(-1.45f,.58f));
                return pilot;
            });
        }

        private static void AddWeaponRenderer(PlayerPilot pilot)
        {
            var field = Child("Weapon field", pilot.transform).AddComponent<SpriteRenderer>();
            field.sortingOrder = 11;
            field.enabled = false;
            Apply(pilot, so => Ref(so, "weaponField", field));
        }

        private static T CreateActor<T>(string name, string group, int order) where T : EnemyUnit
        {
            return Prefab<T>(name, group, root =>
            {
                var renderer = root.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = order;
                var unit = root.AddComponent<T>();
                Apply(unit, so => Ref(so, "art", renderer));
                if (unit is BossUnit boss) AddSteam(boss, new Vector2(-.74f,.60f), new Vector2(1.15f,.96f));
                return unit;
            });
        }

        private static void AddSteam(MonoBehaviour actor, Vector2 outlet, Vector2 drift)
        {
            const string texturePath = "Assets/ThirdParty/KenneyParticles/smoke_06.png";
            var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer == null) return;
            if (importer.alphaSource != TextureImporterAlphaSource.FromGrayScale)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaSource = TextureImporterAlphaSource.FromGrayScale;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 256;
                importer.SaveAndReimport();
            }
            const string materialPath = "Assets/PrototypeArt/Steam.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default"));
                material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            var vent = Child("Steam vent", actor.transform);
            vent.transform.localPosition = outlet;
            var system = vent.AddComponent<ParticleSystem>();
            var main = system.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 12;
            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.enabled = false;
            var fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white,0f), new GradientColorKey(Color.white,1f) },
                new[] { new GradientAlphaKey(.55f,0f), new GradientAlphaKey(1f,.15f), new GradientAlphaKey(0f,1f) });
            fade.color = gradient;
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f,.35f,1f,1f));
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = actor.GetComponent<SpriteRenderer>().sortingOrder - 1;
            var steam = vent.AddComponent<SteamVent>();
            Apply(steam, so => so.FindProperty("drift").vector2Value = drift);
            Apply(actor, so => Ref(so, "steam", steam));
        }

        private static Bullet CreateBullet()
        {
            return Prefab<Bullet>("Bullet", "ShooterProjectile", root =>
            {
                var renderer = root.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 14;
                var bullet = root.AddComponent<Bullet>();
                Apply(bullet, so =>
                {
                    Ref(so, "art", renderer);
                    Ref(so, "friendlySprite", PrototypeArt.Projectile("friendly"));
                    Ref(so, "hostileSprite", PrototypeArt.Projectile("hostile"));
                });
                return bullet;
            });
        }

        private static BurstEffect CreateEffect()
        {
            return Prefab<BurstEffect>("Burst", "ShooterEffect", root =>
            {
                var particle = root.AddComponent<ParticleSystem>();
                var main = particle.main;
                main.loop = false;
                main.playOnAwake = false;
                main.duration = 0.45f;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.44f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 6f);
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                var shape = particle.shape;
                shape.shapeType = ParticleSystemShapeType.Circle;
                shape.radius = 0.38f;
                var emission = particle.emission;
                emission.enabled = false;
                var renderer = root.GetComponent<ParticleSystemRenderer>();
                renderer.sortingOrder = 13;
                const string path = "Assets/PrototypeArt/Spark.mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    material = new Material(Shader.Find("Sprites/Default"));
                    material.mainTexture = PrototypeArt.Projectile("friendly").texture;
                    AssetDatabase.CreateAsset(material, path);
                }
                renderer.sharedMaterial = material;
                var effect = root.AddComponent<BurstEffect>();
                Apply(effect, so => Ref(so, "particles", particle));
                ApplyExplosionArt(effect);
                return effect;
            });
        }

        private static void ApplyExplosionArt(BurstEffect effect)
        {
            var frames = new Sprite[8];
            for (var i = 0; i < frames.Length; i++)
            {
                var path = $"Assets/ThirdParty/OGAPlaneExplosion/explosion_{i:00}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) return;
                // 한 PNG가 한 프레임이다. 투명 영역으로 나뉜 불똥도 같은 중심에 묶어 둔다.
                if (importer.textureType != TextureImporterType.Sprite ||
                    importer.spriteImportMode != SpriteImportMode.Single || importer.spritePixelsPerUnit != 125f)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 125f;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.SaveAndReimport();
                }

                frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (frames[i] == null) return;
            }

            var renderer = Child("Explosion sprite", effect.transform).AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 13;
            Apply(effect, so =>
            {
                Ref(so, "explosion", renderer);
                Refs(so, "explosionFrames", frames);
            });
        }

        private static T Asset<T>(string name, Action<T> initialize) where T : ScriptableObject
        {
            var path = $"{Data}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<T>();
            initialize(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static T Prefab<T>(string name, string group, Func<GameObject, T> initialize) where T : Component
        {
            var path = $"{Prefabs}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var root = new GameObject(name) { layer = LayerMask.NameToLayer(group), tag = group };
            initialize(root);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path).GetComponent<T>();
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject Child(string name, Transform parent)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        private static void Apply(Object target, Action<SerializedObject> update)
        {
            var serialized = new SerializedObject(target);
            update(serialized);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Ref(SerializedObject target, string name, Object value)
        {
            target.FindProperty(name).objectReferenceValue = value;
        }

        private static void Refs(SerializedObject target, string name, Object[] values)
        {
            var list = target.FindProperty(name);
            list.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
