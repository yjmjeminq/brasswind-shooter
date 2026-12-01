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
        public void OnlyFullChargeFiresOnReleaseAndBombSweepsHostileProjectiles()
        {
            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.3f, world);
            pilot.Advance(default, 0.1f, world);
            Assert.That(world.BulletCount, Is.Zero);

            pilot.Advance(new FlightInput(Vector2.zero, charge: true), 0.8f, world);
            pilot.Advance(default, 0.1f, world);
            world.Fire(Vector2.zero, Vector2.left, 1f, false, 1);
            pilot.Advance(new FlightInput(Vector2.zero, bomb: true), 0.02f, world);

            Assert.That(world.BulletCount, Is.EqualTo(1));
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
