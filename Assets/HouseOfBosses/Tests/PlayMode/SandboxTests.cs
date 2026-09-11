using System.Collections;
using HouseOfBosses.Bootstrap;
using HouseOfBosses.Core;
using HouseOfBosses.Input;
using HouseOfBosses.Gameplay;
using HouseOfBosses.Configuration;
using HouseOfBosses.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HouseOfBosses.Tests
{
    public sealed class SandboxTests
    {
        private BattleBootstrap battle;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("BattleSandbox");
            yield return null;
            battle = Object.FindAnyObjectByType<BattleBootstrap>();
            Assert.That(battle, Is.Not.Null);
            Assert.That(battle.Session, Is.Not.Null);
            // Test runner/editor focus can differ from a user-facing player window.
            if (battle.Session.State == BattleState.Paused) battle.TogglePause();
            Assert.That(battle.Session.State, Is.EqualTo(BattleState.Running));
        }

        [UnityTest]
        public IEnumerator ChargeCancelsOnMovementFreezesOnPauseAndCanBeDisabled()
        {
            Object.FindAnyObjectByType<TrainingBoss>().enabled = false;
            var weapon = Object.FindAnyObjectByType<PlayerAutoAttack>();
            weapon.enabled = false;
            battle.TogglePause();
            weapon.SetChargeEnabled(true);
            battle.Restart();
            int health = battle.Session.BossHealth;
            weapon.Advance(.3f, false);
            Assert.That(weapon.ChargeProgress, Is.InRange(.49f, .51f));
            weapon.Advance(.01f, true);
            Assert.That(weapon.ChargeProgress, Is.Zero);
            Assert.That(weapon.LastShotCharged, Is.False);
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health - 1));
            weapon.Advance(1.2f, false);
            weapon.Advance(.3f, false);
            battle.TogglePause();
            weapon.Advance(3f, false);
            Assert.That(weapon.ChargeProgress, Is.InRange(.49f, .51f));
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health - 1));
            battle.TogglePause();
            weapon.Advance(.31f, false);
            Assert.That(weapon.LastShotCharged, Is.True);
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health - 4));
            weapon.Advance(.1f, true);
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health - 4));
            battle.TogglePause();
            weapon.SetChargeEnabled(false);
            battle.Restart();
            Assert.That(weapon.ChargeEnabled, Is.False);
            Assert.That(weapon.ChargeProgress, Is.Zero);
            weapon.Advance(1.2f, false);
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health - 1));
            Assert.That(weapon.LastShotCharged, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ConfiguredRadiusControlsBothOutlineAndDamageBoundary()
        {
            var boss = Object.FindAnyObjectByType<TrainingBoss>();
            var settings = ScriptableObject.CreateInstance<SandboxConfig>();
            JsonUtility.FromJsonOverwrite("{\"dangerRadius\":2.25}", settings);
            boss.enabled = false;
            battle.PlayerTransform.position = new Vector3(0f, .65f, 0f);
            boss.Initialize(battle.Session, settings, battle.PlayerTransform);
            boss.Advance(99f);
            var ring = GameObject.Find("Throw Boundary").GetComponent<LineRenderer>();
            Assert.That(ring.transform.TransformVector(ring.GetPosition(0)).magnitude,
                Is.EqualTo(2.25f).Within(.001f));
            boss.Advance(99f);
            battle.PlayerTransform.position = new Vector3(2.25f, .65f, 0f);
            boss.Advance(99f);
            boss.Advance(99f);
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(battle.Session.PlayerMaxHealth - 1),
                "Exact boundary is inside; the renderer and hit test must share the configured radius");
            Object.Destroy(settings);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ThrowLocksTargetAndAllowsEscapeAtArenaEdge()
        {
            var boss = Object.FindAnyObjectByType<TrainingBoss>();
            var config = Resources.FindObjectsOfTypeAll<SandboxConfig>()[0];
            boss.enabled = false;
            battle.PlayerTransform.position = new Vector3(3.8f, .65f, 5.8f);
            boss.ResetAttack();
            boss.Advance(config.RecoveryDuration);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Aiming));
            boss.Advance(config.AimDuration);
            Vector3 locked = boss.TargetPosition;
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Locked));
            // Outside with the ground center, even though the capsule silhouette overlaps.
            battle.PlayerTransform.position -= Vector3.right * (config.DangerRadius + .01f);
            boss.Advance(config.WarningDuration * .5f);
            Assert.That(boss.TargetPosition, Is.EqualTo(locked));
            var ring = GameObject.Find("Throw Boundary").GetComponent<LineRenderer>();
            Assert.That(ring.transform.TransformVector(ring.GetPosition(0)).magnitude,
                Is.EqualTo(config.DangerRadius).Within(.001f), "Boss squash must not resize the danger boundary");
            int health = battle.Session.PlayerHealth;
            battle.TogglePause();
            boss.Advance(100f);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Locked));
            battle.TogglePause();
            boss.Advance(config.WarningDuration);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Flight));
            boss.Advance(config.FlightDuration);
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(health));
            Assert.That(boss.LastImpactHit, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ImpactHitsOnceAndProtectionPausesAndExpires()
        {
            var boss = Object.FindAnyObjectByType<TrainingBoss>();
            var feedback = battle.PlayerTransform.GetComponent<PlayerHitFeedback>();
            boss.enabled = false;
            boss.ResetAttack();
            int health = battle.Session.PlayerHealth;
            // Even extreme frame stalls advance only one visible phase per call.
            boss.Advance(99f);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Aiming));
            boss.Advance(99f);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Locked));
            boss.Advance(99f);
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(health));
            boss.Advance(99f);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Impact));
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(health - 1));
            boss.Advance(.05f);
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(health - 1));
            Assert.That(feedback.TryHit(1), Is.False);
            battle.TogglePause();
            yield return new WaitForSeconds(.75f);
            Assert.That(feedback.IsProtected, Is.True);
            battle.TogglePause();
            yield return new WaitForSeconds(.75f);
            Assert.That(feedback.IsProtected, Is.False);
            Assert.That(feedback.TryHit(1), Is.True);
            battle.Restart();
            Assert.That(feedback.IsProtected, Is.False);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Recovery));
        }

        [UnityTest]
        public IEnumerator WinningDuringFlightCancelsPendingImpactAndRestartIsClean()
        {
            var boss = Object.FindAnyObjectByType<TrainingBoss>();
            boss.enabled = false;
            boss.ResetAttack();
            boss.Advance(99f);
            boss.Advance(99f);
            boss.Advance(99f);
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Flight));
            battle.Session.DamageBoss(battle.Session.BossMaxHealth);
            boss.Advance(99f);
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(battle.Session.PlayerMaxHealth));
            var payload = System.Array.Find(SceneManager.GetActiveScene().GetRootGameObjects(),
                candidate => candidate.name == "Throw Payload");
            Assert.That(payload, Is.Not.Null);
            Assert.That(payload.activeSelf, Is.False);
            Assert.That(GameObject.Find("Throw Boundary").GetComponent<LineRenderer>().enabled, Is.False);
            battle.Restart();
            Assert.That(boss.Phase, Is.EqualTo(ThrowPhase.Recovery));
            Assert.That(boss.LastImpactHit, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator StickIgnoresSecondFingerAndClearsOnInterruption()
        {
            var input = Object.FindAnyObjectByType<PointerMovementInput>();
            var visual = Object.FindAnyObjectByType<JoystickGraphic>(FindObjectsInactive.Include);
            var events = Object.FindAnyObjectByType<EventSystem>();
            var first = new PointerEventData(events) { pointerId = 1, position = new Vector2(200, 200) };
            var second = new PointerEventData(events) { pointerId = 2, position = new Vector2(800, 400) };
            input.OnPointerDown(first);
            first.position += Vector2.one;
            input.OnDrag(first);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero), "Small tremor must stay in dead zone");
            Assert.That(visual.enabled, Is.True);
            first.position += Vector2.right * 200;
            input.OnDrag(first);
            Vector2 direction = input.Direction;
            input.OnPointerDown(second);
            input.OnDrag(second);
            input.OnPointerUp(second);
            Assert.That(input.Direction, Is.EqualTo(direction));
            input.SetInteractionEnabled(true); // Health refresh must not cancel held input.
            Assert.That(input.Direction, Is.EqualTo(direction));
            input.OnPointerUp(first);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
            Assert.That(visual.enabled, Is.False);
            input.OnPointerDown(first);
            first.position += Vector2.right * 200;
            input.OnDrag(first);
            input.SendMessage("OnApplicationFocus", false);
            input.OnDrag(first);
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero), "Stale drag must not resume movement");
            yield return null;
        }

        [UnityTest]
        public IEnumerator HudButtonsOwnTheirTouchesAndArenaFitsViewport()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            var hud = Object.FindAnyObjectByType<BattleHud>();
            var events = Object.FindAnyObjectByType<EventSystem>();
            var point = new PointerEventData(events) { position = hud.PauseButton.transform.position };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            events.RaycastAll(point, hits);
            Assert.That(hits.Count, Is.GreaterThan(0));
            Assert.That(ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject),
                Is.EqualTo(hud.PauseButton.gameObject));
            Assert.That(hud.RestartButton.gameObject.activeSelf, Is.False);
            var camera = Camera.main;
            foreach (float screenAspect in new[] { 9f / 20f, 9f / 16f, 3f / 4f })
            {
                camera.aspect = screenAspect / .6f;
                yield return null;
                // Bounds include the circle radius at the movement limits.
                foreach (float x in new[] { -5.45f, 5.45f })
                foreach (float z in new[] { -7.45f, 7.45f })
                {
                    Vector3 projected = camera.WorldToViewportPoint(new Vector3(x, 0f, z));
                    Assert.That(projected.x, Is.InRange(0f, 1f));
                    Assert.That(projected.y, Is.InRange(0f, 1f));
                }
            }
            Assert.That(camera.rect.yMin, Is.GreaterThanOrEqualTo(.21f));
            Assert.That(camera.rect.yMax, Is.LessThanOrEqualTo(.83f));
        }

        [UnityTest]
        public IEnumerator PointerMovesPlayerAndPauseStopsSimulation()
        {
            var input = Object.FindAnyObjectByType<PointerMovementInput>();
            var events = Object.FindAnyObjectByType<EventSystem>();
            var data = new PointerEventData(events) { pointerId = 12, position = new Vector2(200, 200) };
            Vector3 start = battle.PlayerTransform.position;
            input.OnPointerDown(data);
            data.position = new Vector2(400, 200);
            input.OnDrag(data);
            yield return new WaitForSeconds(0.2f);
            Assert.That(battle.PlayerTransform.position.x, Is.GreaterThan(start.x));

            var hud = Object.FindAnyObjectByType<BattleHud>();
            hud.PauseButton.onClick.Invoke();
            Vector3 pausedPosition = battle.PlayerTransform.position;
            int health = battle.Session.BossHealth;
            yield return new WaitForSeconds(1.3f);
            Assert.That(battle.PlayerTransform.position, Is.EqualTo(pausedPosition));
            Assert.That(battle.Session.BossHealth, Is.EqualTo(health));
            Assert.That(input.Direction, Is.EqualTo(Vector2.zero));
            hud.PauseButton.onClick.Invoke();
            Assert.That(battle.Session.State, Is.EqualTo(BattleState.Running));
        }

        [UnityTest]
        public IEnumerator WinAndLossAllowCleanRestartThroughHud()
        {
            var hud = Object.FindAnyObjectByType<BattleHud>();
            Vector3 spawn = battle.PlayerTransform.position;
            battle.Session.DamageBoss(battle.Session.BossMaxHealth);
            yield return null;
            Assert.That(battle.Session.State, Is.EqualTo(BattleState.Won));
            Assert.That(hud.PauseButton.interactable, Is.False);
            hud.RestartButton.onClick.Invoke();
            Assert.That(battle.Session.PlayerHealth, Is.EqualTo(battle.Session.PlayerMaxHealth));
            Assert.That(battle.Session.BossHealth, Is.EqualTo(battle.Session.BossMaxHealth));
            Assert.That(battle.PlayerTransform.position, Is.EqualTo(spawn));
            battle.Session.DamagePlayer(battle.Session.PlayerMaxHealth);
            Assert.That(battle.Session.State, Is.EqualTo(BattleState.Lost));
            hud.RestartButton.onClick.Invoke();
            Assert.That(battle.Session.IsRunning, Is.True);
            yield return new WaitForSeconds(1.3f);
            Assert.That(battle.Session.BossHealth, Is.LessThan(battle.Session.BossMaxHealth));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator StandingInMarkedCircleDealsDamage()
        {
            int health = battle.Session.PlayerHealth;
            yield return new WaitForSeconds(3.6f);
            Assert.That(battle.Session.PlayerHealth, Is.LessThan(health));
            Assert.That(battle.Session.IsRunning, Is.True);
        }
    }
}
