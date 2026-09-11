using HouseOfBosses.Core;
using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    // Presentation only: observes battle events and never applies damage.
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private TrainingBoss boss;
        [SerializeField] private Renderer bossBody;
        [SerializeField] private AudioSource hitSound;
        [SerializeField] private AudioSource throwSound;
        [SerializeField] private AudioSource impactSound;
        [SerializeField] private ParticleSystem impactParticles;
        private BattleSession session;
        private MaterialPropertyBlock properties;
        private Color restColor;
        private int lastHealth;
        private ThrowPhase lastPhase;
        private BattleState lastState;
        private float hitRemaining;
        private const float HitDuration = .22f;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public void Configure(TrainingBoss target, Renderer body, AudioSource hit, AudioSource launch,
            AudioSource impact, ParticleSystem particles)
        {
            boss = target; bossBody = body; hitSound = hit; throwSound = launch;
            impactSound = impact; impactParticles = particles;
        }

        public void ConfigureBossBody(Renderer renderer) => bossBody = renderer;

        public void Initialize(BattleSession battle)
        {
            session = battle;
            properties = new MaterialPropertyBlock();
            restColor = bossBody.sharedMaterial.GetColor(BaseColor);
            lastHealth = session.BossHealth;
            lastState = session.State;
            lastPhase = boss.Phase;
            session.Changed += OnBattleChanged;
            boss.Changed += OnPhaseChanged;
            ResetFeedback();
        }

        public void ResetFeedback()
        {
            hitRemaining = 0f;
            if (bossBody != null) bossBody.SetPropertyBlock(null);
            if (boss != null) boss.transform.localScale = boss.PoseScale;
            hitSound.Stop(); throwSound.Stop(); impactSound.Stop();
            impactParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (session != null) lastHealth = session.BossHealth;
            if (boss != null) lastPhase = boss.Phase;
        }

        private void OnBattleChanged()
        {
            if (session.State == BattleState.Paused)
            {
                hitSound.Pause(); throwSound.Pause(); impactSound.Pause();
                impactParticles.Pause(true);
            }
            else if (session.IsRunning && lastState == BattleState.Paused)
            {
                hitSound.UnPause(); throwSound.UnPause(); impactSound.UnPause();
                if (impactParticles.isPaused) impactParticles.Play(true);
            }
            else if (session.State == BattleState.Won || session.State == BattleState.Lost)
            {
                // Stop old sounds, then allow the final hit to finish beneath the result UI.
                throwSound.Stop(); impactSound.Stop(); hitSound.Stop();
            }
            if (session.BossHealth < lastHealth)
            {
                hitRemaining = HitDuration;
                hitSound.Play();
            }
            lastHealth = session.BossHealth;
            lastState = session.State;
        }

        private void OnPhaseChanged()
        {
            if (boss.Phase == lastPhase) return;
            lastPhase = boss.Phase;
            if (boss.Phase == ThrowPhase.Flight && session.IsRunning) throwSound.Play();
            if (boss.Phase != ThrowPhase.Impact) return;
            if (!session.IsRunning && session.State != BattleState.Lost) return;
            impactSound.Play();
            impactParticles.transform.position = boss.TargetPosition + Vector3.up * .06f;
            impactParticles.Play(true);
            impactParticles.Emit(9);
        }

        private void LateUpdate()
        {
            if (session == null || session.State == BattleState.Paused) return;
            hitRemaining = Mathf.Max(0f, hitRemaining - Time.deltaTime);
            float pulse = hitRemaining / HitDuration;
            // Compose recoil with the telegraph pose, rather than overwrite or accumulate it.
            boss.transform.localScale = Vector3.Scale(boss.PoseScale,
                new Vector3(1f + .2f * pulse, 1f - .25f * pulse, 1f + .2f * pulse));
            properties.SetColor(BaseColor, Color.Lerp(restColor, new Color(1f, .96f, .72f), pulse));
            bossBody.SetPropertyBlock(properties);
        }

        private void OnDestroy()
        {
            if (session != null) session.Changed -= OnBattleChanged;
            if (boss != null) boss.Changed -= OnPhaseChanged;
        }
    }
}
