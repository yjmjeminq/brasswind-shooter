using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Brasswind.Tests
{
    public sealed class PrototypeSceneTests
    {
        [Test]
        public void DefaultExplosionFramesKeepTheWholeCanvasAndTheSamePivot()
        {
            for (var frame = 0; frame < 8; frame++)
            {
                var path = $"Assets/ThirdParty/OGAPlaneExplosion/explosion_{frame:00}.png";
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Assert.That(texture, Is.Not.Null, path);
                Assert.That(sprite, Is.Not.Null, path);
                Assert.That(sprite.rect, Is.EqualTo(new Rect(0, 0, texture.width, texture.height)), path);
                Assert.That(sprite.pivot, Is.EqualTo(sprite.rect.size * .5f), path);
                Assert.That(sprite.pixelsPerUnit, Is.EqualTo(125f), path);
            }
        }

        [Test]
        public void BuilderSceneHasTwoPilotsAndThreeIncreasingStagesWithValidReferences()
        {
            const string path = "Assets/Scenes/Brasswind.unity";
            Assert.That(EditorBuildSettings.scenes.Any(entry => entry.path == path && entry.enabled), Is.True);
            var existing = SceneManager.GetSceneByPath(path);
            var alreadyOpen = existing.IsValid() && existing.isLoaded;
            var scene = alreadyOpen ? existing : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                var rootObjects = scene.GetRootGameObjects();
                var session = rootObjects.Select(root => root.GetComponent<ShooterSession>()).Single(item => item != null);
                var world = rootObjects.Select(root => root.GetComponent<BattleWorld>()).Single(item => item != null);
                var sessionData = new SerializedObject(session);
                var worldData = new SerializedObject(world);
                foreach (var field in new[] { "pilot", "world", "backdrop", "musicSource" })
                    Assert.That(sessionData.FindProperty(field).objectReferenceValue, Is.Not.Null, field);
                foreach (var field in new[] { "bulletPrefab", "enemyPrefab", "bossPrefab", "effectPrefab", "fxAudio" })
                    Assert.That(worldData.FindProperty(field).objectReferenceValue, Is.Not.Null, field);

                Assert.That(session.PilotCount, Is.EqualTo(2));
                for (var index = 0; index < session.PilotCount; index++)
                {
                    var pilot = session.PilotAt(index);
                    Assert.That(pilot.age, Is.GreaterThanOrEqualTo(18));
                    Assert.That(pilot.departureArt, Is.Not.Null);
                    Assert.That(pilot.infoOnRight, Is.EqualTo(index == 1));
                    Assert.That(pilot.damageSprites.Length, Is.EqualTo(3));
                    Assert.That(pilot.damageSprites.All(set => set.flight != null && set.portrait != null), Is.True);
                }
                Assert.That(session.PilotAt(0).departureArt, Is.Not.SameAs(session.PilotAt(1).departureArt));
                Assert.That(session.PilotAt(0).weapons.shotLanes, Is.Not.EqualTo(session.PilotAt(1).weapons.shotLanes));
                Assert.That(session.PilotAt(0).weapons.chargePierces, Is.Not.EqualTo(session.PilotAt(1).weapons.chargePierces));
                Assert.That(session.PilotAt(0).weapons.bombDamage, Is.Not.EqualTo(session.PilotAt(1).weapons.bombDamage));

                var stages = sessionData.FindProperty("stages");
                Assert.That(stages.arraySize, Is.EqualTo(3));
                StageSpec previous = null;
                for (var index = 0; index < stages.arraySize; index++)
                {
                    var stage = (StageSpec)stages.GetArrayElementAtIndex(index).objectReferenceValue;
                    Assert.That(stage.backgroundSprites.Length, Is.EqualTo(3));
                    Assert.That(stage.backgroundSprites.All(sprite => sprite != null), Is.True);
                    Assert.That(stage.wave.spawns.All(spawn => spawn.enemy != null && spawn.enemy.sprite != null), Is.True);
                    Assert.That(stage.wave.spawns.Length, Is.GreaterThanOrEqualTo(10));
                    Assert.That(stage.boss.sprite, Is.Not.Null);
                    Assert.That(stage.nativeName, Is.Not.Null.And.Not.Empty);
                    Assert.That(stage.boss.nativeName, Is.Not.Null.And.Not.Empty);
                    Assert.That(stage.boss.volleySignal, Is.Not.Null);
                    if (previous != null)
                    {
                        Assert.That(stage.enemyHealthScale, Is.GreaterThan(previous.enemyHealthScale));
                        Assert.That(stage.projectileSpeedScale, Is.GreaterThan(previous.projectileSpeedScale));
                        Assert.That(stage.boss.health, Is.GreaterThan(previous.boss.health));
                    }
                    previous = stage;
                }

                foreach (var group in new[] { "ShooterPilot", "ShooterEnemy", "ShooterProjectile", "ShooterEffect" })
                {
                    Assert.That(UnityEditorInternal.InternalEditorUtility.tags, Does.Contain(group));
                    Assert.That(LayerMask.NameToLayer(group), Is.GreaterThanOrEqualTo(8));
                }
            }
            finally
            {
                if (!alreadyOpen) EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void MechanicalButterflyFlapsAndRestartsAtItsFirstFrameWhenReused()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<EnemyUnit>("Assets/Prefabs/Enemy.prefab");
            var data = AssetDatabase.LoadAssetAtPath<EnemySpec>("Assets/ScriptableObjects/Enemy_Sine.asset");
            Assert.That(data.flightFrames.Length, Is.EqualTo(9));
            Assert.That(data.flightFrames.All(frame => frame != null), Is.True);
            AssertDistinctPoses(data.flightFrames);
            var enemy = Object.Instantiate(prefab);
            try
            {
                var renderer = enemy.GetComponent<SpriteRenderer>();
                enemy.Activate(data, Vector2.right * Playfield.HalfWidth, 1f, 1f, 1);
                Assert.That(renderer.sprite, Is.SameAs(data.flightFrames[0]));
                enemy.Advance(1.01f / data.framesPerSecond, null, Vector2.left);
                Assert.That(renderer.sprite, Is.SameAs(data.flightFrames[1]));
                enemy.Activate(data, Vector2.zero, 1f, 1f, 2);
                Assert.That(renderer.sprite, Is.SameAs(data.flightFrames[0]));
            }
            finally
            {
                Object.DestroyImmediate(enemy.gameObject);
            }
        }

        [Test]
        public void WideAndTallDisplaysPreserveThePlayfieldAspect()
        {
            var wide = ScreenFrame.Fit(1920, 800);
            var tall = ScreenFrame.Fit(800, 1200);
            Assert.That(wide.width / wide.height, Is.EqualTo(16f / 9f).Within(0.001f));
            Assert.That(tall.width / tall.height, Is.EqualTo(16f / 9f).Within(0.001f));
            Assert.That(wide.x, Is.Positive);
            Assert.That(tall.y, Is.Positive);
        }

        private static void AssertDistinctPoses(Sprite[] frames)
        {
            var seen = new HashSet<string>();
            var preview = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            using var sha = SHA256.Create();
            try
            {
                foreach (var frame in frames)
                {
                    // 파일 이름과 GUID가 달라도 같은 포즈를 두 번 저장한 경우를 잡는다.
                    var path = AssetDatabase.GetAssetPath(frame.texture);
                    Assert.That(preview.LoadImage(File.ReadAllBytes(path)), Is.True, path);
                    var pixels = sha.ComputeHash(preview.GetRawTextureData());
                    var signature = System.Convert.ToBase64String(pixels) + frame.rect;
                    Assert.That(seen.Add(signature), Is.True, $"중복된 포즈: {path}");
                }
            }
            finally { Object.DestroyImmediate(preview); }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void BossMechanismLoopsAndReturnsToItsOpeningPoseWhenReused(int number)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<BossUnit>("Assets/Prefabs/Boss.prefab");
            var spec = AssetDatabase.LoadAssetAtPath<BossSpec>($"Assets/ScriptableObjects/Boss_{number:00}.asset");
            Assert.That(spec.flightFrames.Length, Is.EqualTo(6));
            Assert.That(spec.flightFrames.All(frame => frame != null), Is.True);
            AssertDistinctPoses(spec.flightFrames);
            var boss = Object.Instantiate(prefab);
            try
            {
                var renderer = boss.GetComponent<SpriteRenderer>();
                boss.Activate(spec, 1, 1);
                for (var frame = 0; frame <= spec.flightFrames.Length; frame++)
                {
                    Assert.That(renderer.sprite, Is.SameAs(spec.flightFrames[frame % spec.flightFrames.Length]));
                    boss.Advance(1.001f / spec.framesPerSecond, null, Vector2.left);
                }
                boss.Activate(spec, 1, 2);
                Assert.That(renderer.sprite, Is.SameAs(spec.sprite));
            }
            finally
            {
                Object.DestroyImmediate(boss.gameObject);
            }
        }
    }
}
