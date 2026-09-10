using HouseOfBosses.Configuration;
using HouseOfBosses.Core;
using HouseOfBosses.Gameplay;
using HouseOfBosses.Input;
using HouseOfBosses.UI;
using UnityEngine;

namespace HouseOfBosses.Bootstrap
{
    public sealed class BattleBootstrap : MonoBehaviour
    {
        [SerializeField] private CombatFeedback combatFeedback;
        public void ConfigureCombatFeedback(CombatFeedback feedback) => combatFeedback = feedback;
        [SerializeField] private PlayerHitFeedback hitFeedback;
        public void ConfigureHitFeedback(PlayerHitFeedback feedback) => hitFeedback = feedback;
        [SerializeField] private SandboxConfig config;
        [SerializeField] private PlayerMotor player;
        [SerializeField] private PlayerAutoAttack weapon;
        [SerializeField] private TrainingBoss boss;
        [SerializeField] private PointerMovementInput input;
        [SerializeField] private BattleHud hud;

        public BattleSession Session { get; private set; }
        public Transform PlayerTransform => player.transform;

        public void Configure(SandboxConfig settings, PlayerMotor motor, PlayerAutoAttack autoAttack,
            TrainingBoss trainingBoss, PointerMovementInput movementInput, BattleHud battleHud)
        {
            config = settings;
            player = motor;
            weapon = autoAttack;
            boss = trainingBoss;
            input = movementInput;
            hud = battleHud;
        }

        private void Start()
        {
            if (hitFeedback == null || config == null || player == null || weapon == null || boss == null || input == null || hud == null)
            {
                Debug.LogError("BattleBootstrap: scene references are incomplete.", this);
                enabled = false;
                return;
            }

            Session = new BattleSession(config.PlayerHealth, config.BossHealth);
            player.Initialize(Session, config, input);
            weapon.Initialize(Session, config, boss.transform);
            hitFeedback.Initialize(Session, config.HitProtectionDuration);
            boss.Initialize(Session, config, player.transform);
            if (combatFeedback != null) combatFeedback.Initialize(Session);
            boss.Changed += Refresh;
            Session.Changed += Refresh;
            hud.PauseButton.onClick.AddListener(TogglePause);
            hud.RestartButton.onClick.AddListener(Restart);
            Session.Start();
            if (Debug.isDebugBuild && !Application.isEditor)
                gameObject.AddComponent<DevelopmentDiagnostics>().Initialize(Session);
        }

        public void TogglePause()
        {
            if (Session == null) return;
            if (Session.State == BattleState.Paused) Session.Resume();
            else Session.Pause();
        }

        public void Restart()
        {
            if (Session == null) return;
            input.SetInteractionEnabled(false);
            player.ResetPosition();
            weapon.ResetAttack();
            boss.ResetAttack();
            hitFeedback.ResetFeedback();
            if (combatFeedback != null) combatFeedback.ResetFeedback();
            Session.Restart();
        }

        private void Refresh()
        {
            input.SetInteractionEnabled(Session.IsRunning);
            hud.Render(Session);
            if (Session.State == BattleState.Won || Session.State == BattleState.Lost)
            {
                boss.HideWarning();
                hitFeedback.ResetFeedback();
                weapon.HideShot();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Session?.Pause();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) Session?.Pause();
        }

        private void OnDestroy()
        {
            if (boss != null) boss.Changed -= Refresh;
            if (Session != null) Session.Changed -= Refresh;
            if (hud == null) return;
            hud.PauseButton.onClick.RemoveListener(TogglePause);
            hud.RestartButton.onClick.RemoveListener(Restart);
        }
    }
}
