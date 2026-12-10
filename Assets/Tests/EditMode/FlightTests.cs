using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Brasswind.Tests
{
    public sealed class FlightTests
    {
        private GameObject root;
        private PlayerPilot pilot;
        private BattleWorld world;

        [SetUp]
        public void CreateFlight()
        {
            root = new GameObject("Flight test");
            pilot = root.AddComponent<PlayerPilot>();
            world = root.AddComponent<BattleWorld>();
            var template = new GameObject("Bullet template");
            template.transform.SetParent(root.transform);
            world.SetBulletPrefab(template.AddComponent<Bullet>());
        }

        [TearDown]
        public void RemoveFlight()
        {
            Object.DestroyImmediate(root);
        }

        [TestCase("Yun")]
        [TestCase("Seo")]
        public void EntireCraftStaysInsideVisiblePlayAreaAtEveryCorner(string pilotId)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<PlayerPilot>("Assets/Prefabs/Pilot.prefab");
            var data = AssetDatabase.LoadAssetAtPath<PilotData>($"Assets/ScriptableObjects/Pilot_{pilotId}.asset");
            var craft = Object.Instantiate(prefab, root.transform);
            craft.Equip(data);
            var renderer = craft.GetComponent<SpriteRenderer>();

            foreach (var corner in new[] { Vector2.one, -Vector2.one, new Vector2(-1, 1), new Vector2(1, -1) })
            {
                craft.ResetPosition(Vector2.zero);
                craft.Advance(new FlightInput(corner), 10f, world);
                var bounds = renderer.bounds;
                Assert.That(bounds.min.x, Is.GreaterThanOrEqualTo(-Playfield.HalfWidth - 0.001f));
                Assert.That(bounds.max.x, Is.LessThanOrEqualTo(Playfield.HalfWidth + 0.001f));
                Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(-5.501f));
                Assert.That(bounds.max.y, Is.LessThanOrEqualTo(4.585f));
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ReplacementSpriteFitsOnTheFirstSpawnOrDamageFrame(bool hitAtCorner)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<PlayerPilot>("Assets/Prefabs/Pilot.prefab");
            var craft = Object.Instantiate(prefab, root.transform);
            var profile = ScriptableObject.CreateInstance<PilotData>();
            var image = new Texture2D(256, 128);
            var rect = new Rect(0, 0, image.width, image.height);
            var normal = Sprite.Create(image, rect, new Vector2(.97f, .85f), 64f, 0, SpriteMeshType.FullRect);
            var damaged = Sprite.Create(image, rect, new Vector2(.04f, .10f), 64f, 0, SpriteMeshType.FullRect);
            try
            {
                profile.damageSprites[0].flight = normal;
                profile.damageSprites[1].flight = damaged;
                craft.Equip(profile);
                craft.ResetPosition(new Vector2(-7.2f, 0f));
                if (hitAtCorner)
                {
                    craft.Advance(new FlightInput(Vector2.one), 10f, world);
                    Assert.That(craft.TryHit(world), Is.True);
                }

                // 다음 이동 프레임이 오기 전에 교체 그림의 렌더링 경계를 검사한다.
                var bounds = craft.GetComponent<SpriteRenderer>().bounds;
                Debug.Log($"Replacement bounds at {(hitAtCorner ? "hit" : "spawn")}: min {bounds.min}, max {bounds.max}");
                Assert.That(bounds.min.x, Is.GreaterThanOrEqualTo(-Playfield.HalfWidth - .001f));
                Assert.That(bounds.max.x, Is.LessThanOrEqualTo(Playfield.HalfWidth + .001f));
                Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(-5.501f));
                Assert.That(bounds.max.y, Is.LessThanOrEqualTo(4.585f));
                Assert.That(craft.PreviousPosition, Is.EqualTo(craft.Position));
            }
            finally
            {
                Object.DestroyImmediate(craft.gameObject);
                Object.DestroyImmediate(profile);
                Object.DestroyImmediate(normal);
                Object.DestroyImmediate(damaged);
                Object.DestroyImmediate(image);
            }
        }

        [TestCase(0f)]
        [TestCase(.18f)]
        public void TwinShotsStartAtTheConfiguredGloves(float stagger)
        {
            var data = ScriptableObject.CreateInstance<PilotData>();
            try
            {
                data.weapons = new WeaponKit { shotLanes = 2, spreadPairs = 0,
                    muzzleOffset = new Vector2(.7f, .1f), shotLaneSpacing = .36f, shotLaneStagger = stagger };
                pilot.Equip(data);
                pilot.ResetPosition(new Vector2(-2f, .3f));
                pilot.Advance(new FlightInput(Vector2.zero, fire: true), .02f, world);
                Assert.That(world.BulletCount, Is.EqualTo(2));
                var center = pilot.Position + data.weapons.muzzleOffset;
                var half = new Vector2(stagger * .5f, .18f);
                var bullets = root.GetComponentsInChildren<Bullet>();
                Assert.That(System.Array.Exists(bullets, b => b.Friendly && Vector2.Distance(b.Position, center - half) < .0001f), Is.True);
                Assert.That(System.Array.Exists(bullets, b => b.Friendly && Vector2.Distance(b.Position, center + half) < .0001f), Is.True);
            }
            finally { Object.DestroyImmediate(data); }
        }

        [Test]
        public void HeldFireUsesCooldownAndMovementStaysInsideTheField()
        {
            pilot.Advance(new FlightInput(new Vector2(1f, 1f), fire: true), 0.02f, world);
            Assert.That(pilot.Position.magnitude, Is.EqualTo(7.2f * 0.02f).Within(0.0001f));
            pilot.Advance(new FlightInput(Vector2.right, fire: true), 0.02f, world);
            Assert.That(world.BulletCount, Is.EqualTo(3));
            pilot.Advance(new FlightInput(Vector2.right, fire: true), 2f, world);
            Assert.That(pilot.Position.x, Is.LessThan(Playfield.HalfWidth));
            Assert.That(world.BulletCount, Is.EqualTo(6));
        }

        [TestCase("Yun")]
        [TestCase("Seo")]
        public void ChargeAndBombArtworkFollowThePilotAndClearWhenCombatEnds(string pilotId)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<PlayerPilot>("Assets/Prefabs/Pilot.prefab");
            var data = AssetDatabase.LoadAssetAtPath<PilotData>($"Assets/ScriptableObjects/Pilot_{pilotId}.asset");
            var craft = Object.Instantiate(prefab, root.transform);
            craft.Equip(data);
            craft.ResetPosition(new Vector2(-4f, 1.5f));
            var field = craft.transform.Find("Weapon field").GetComponent<SpriteRenderer>();
            Assert.That(field.enabled, Is.False);
            craft.Advance(new FlightInput(Vector2.zero, charge: true), data.weapons.chargeTime, world);
            Assert.That(field.enabled, Is.True);
            Assert.That(field.sprite, Is.SameAs(data.chargeField));
            Assert.That((Vector2)field.transform.localPosition, Is.EqualTo(data.weapons.muzzleOffset));
            craft.Advance(default, .01f, world);
            Assert.That(field.enabled, Is.False);
            craft.Advance(new FlightInput(Vector2.zero, bomb: true), .01f, world);
            Assert.That(field.sprite, Is.SameAs(data.bombField));
            Assert.That(field.transform.position, Is.EqualTo(craft.transform.position));
            craft.StopWeaponFields();
            Assert.That(field.enabled, Is.False);
        }

        [Test]
        public void ChargeStrengthFollowsHoldDurationAndBombOnlySweepsHostileProjectiles()
        {
            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.3f, world);
            pilot.Advance(default, 0.1f, world);
            Assert.That(world.BulletCount, Is.EqualTo(1));
            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.45f, world);
            pilot.Advance(default, .01f, world);
            Assert.That(world.BulletCount, Is.EqualTo(2));

            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.8f, world);
            pilot.Advance(default, 0.1f, world);
            world.Fire(Vector2.zero, Vector2.left, 1f, false, 1);
            pilot.Advance(new FlightInput(Vector2.zero, bomb: true), 0.02f, world);

            Assert.That(world.BulletCount, Is.EqualTo(3));
            Assert.That(pilot.Bombs, Is.EqualTo(2));
        }

        [Test]
        public void DamagedEngineEmitsSteamAndANewRunPurgesThePlume()
        {
            var template = AssetDatabase.LoadAssetAtPath<PlayerPilot>("Assets/Prefabs/Pilot.prefab");
            var craft = Object.Instantiate(template, root.transform);
            var pilotData = AssetDatabase.LoadAssetAtPath<PilotData>("Assets/ScriptableObjects/Pilot_Yun.asset");
            var clouds = craft.GetComponentInChildren<SteamVent>().GetComponent<ParticleSystem>();
            craft.Equip(pilotData);
            craft.Advance(default, .10f, world);
            Assert.That(clouds.particleCount, Is.Zero);
            Assert.That(craft.TryHit(world), Is.True);
            craft.Advance(default, .10f, world);
            craft.Advance(default, .10f, world);
            Assert.That(clouds.particleCount, Is.Positive);
            craft.Equip(pilotData);
            Assert.That(clouds.particleCount, Is.Zero);
        }
    }
}
