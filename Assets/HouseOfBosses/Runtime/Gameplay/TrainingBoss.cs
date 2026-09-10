using System;
using HouseOfBosses.Configuration;
using HouseOfBosses.Core;
using UnityEngine;
using UnityHFSM;

namespace HouseOfBosses.Gameplay
{
    public enum ThrowPhase { Recovery, Aiming, Locked, Flight, Impact }

    public sealed class TrainingBoss : MonoBehaviour
    {
        [SerializeField] private Transform warningDisc;
        [SerializeField] private LineRenderer boundary;
        [SerializeField] private Transform projectile;
        [SerializeField] private PlayerHitFeedback hitFeedback;
        private BattleSession session;
        private SandboxConfig config;
        private Transform player;
        private StateMachine<ThrowPhase> phases;
        private Renderer discRenderer;
        private MaterialPropertyBlock discProperties;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private float elapsed;
        private Vector3 targetPosition;
        private Vector3 restScale;
        private Vector3 launchPosition;
        public event Action Changed;
        public Vector3 PoseScale { get; private set; }
        public ThrowPhase Phase => phases?.ActiveStateName ?? ThrowPhase.Recovery;
        public Vector3 TargetPosition => targetPosition;
        public bool LastImpactHit { get; private set; }

        public void Configure(Transform disc) => warningDisc = disc;
        public void ConfigureThrow(LineRenderer ring, Transform payload, PlayerHitFeedback feedback)
        { boundary = ring; projectile = payload; hitFeedback = feedback; }

        public void Initialize(BattleSession battle, SandboxConfig settings, Transform playerTransform)
        {
            session = battle;
            config = settings;
            player = playerTransform;
            restScale = transform.localScale;
            PoseScale = restScale;
            discRenderer = warningDisc.GetComponent<Renderer>();
            discProperties = new MaterialPropertyBlock();
            for (int i = 0; i < boundary.positionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / boundary.positionCount;
                boundary.SetPosition(i, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * config.DangerRadius);
            }
            phases = new StateMachine<ThrowPhase>();
            foreach (ThrowPhase phase in Enum.GetValues(typeof(ThrowPhase)))
            {
                ThrowPhase captured = phase;
                phases.AddState(phase, onEnter: _ => Enter(captured));
            }
            AddTransition(ThrowPhase.Recovery, ThrowPhase.Aiming, () => config.RecoveryDuration);
            AddTransition(ThrowPhase.Aiming, ThrowPhase.Locked, () => config.AimDuration);
            AddTransition(ThrowPhase.Locked, ThrowPhase.Flight, () => config.WarningDuration);
            AddTransition(ThrowPhase.Flight, ThrowPhase.Impact, () => config.FlightDuration);
            AddTransition(ThrowPhase.Impact, ThrowPhase.Recovery, () => config.ImpactDuration);
            phases.SetStartState(ThrowPhase.Recovery);
            phases.Init();
        }
        private void AddTransition(ThrowPhase from, ThrowPhase to, Func<float> duration)
            => phases.AddTransition(from, to, _ => elapsed >= duration());

        public void ResetAttack()
        {
            LastImpactHit = false;
            phases?.Init();
            HideWarning();
        }
        public void HideWarning()
        {
            warningDisc.gameObject.SetActive(false);
            if (boundary != null) boundary.enabled = false;
            if (projectile != null) projectile.gameObject.SetActive(false);
            PoseScale = restScale;
            transform.localScale = restScale;
        }
        private void Update() => Advance(Time.deltaTime);

        // One transition per frame: a stalled frame cannot skip a visible warning or flight.
        public void Advance(float deltaTime)
        {
            if (session == null || !session.IsRunning || deltaTime <= 0f || float.IsNaN(deltaTime)) return;
            elapsed += deltaTime;
            phases.OnLogic();
            if (!session.IsRunning) return;
            RenderPhase();
        }
        private void Enter(ThrowPhase phase)
        {
            elapsed = 0f;
            if (Debug.isDebugBuild && !Application.isEditor)
                Debug.Log($"[HOB-THROW] phase={phase}");
            HideWarning();
            if (phase == ThrowPhase.Aiming) LastImpactHit = false;
            if (phase == ThrowPhase.Locked) targetPosition = Ground(player.position);
            if (phase == ThrowPhase.Flight) launchPosition = transform.position + Vector3.up * .6f;
            if (phase == ThrowPhase.Impact)
            {
                Vector3 delta = Ground(player.position) - targetPosition;
                // Ground-center rule: the capsule's decorative silhouette adds no hidden radius.
                LastImpactHit = delta.sqrMagnitude <= config.DangerRadius * config.DangerRadius
                    && hitFeedback.TryHit(config.BossDamage);
                if (!session.IsRunning) { Changed?.Invoke(); return; }
            }
            RenderPhase();
            Changed?.Invoke();
        }
        private void RenderPhase()
        {
            if (Phase == ThrowPhase.Recovery) return;
            if (Phase == ThrowPhase.Aiming) targetPosition = Ground(player.position);
            float progress = Phase == ThrowPhase.Aiming ? elapsed / config.AimDuration
                : Phase == ThrowPhase.Locked ? elapsed / config.WarningDuration : 1f;
            progress = Mathf.Clamp01(progress);
            boundary.enabled = true;
            boundary.transform.position = targetPosition + Vector3.up * .04f;
            boundary.startWidth = boundary.endWidth = Phase == ThrowPhase.Aiming ? .035f : .075f;
            warningDisc.position = targetPosition + Vector3.up * .025f;
            warningDisc.gameObject.SetActive(Phase != ThrowPhase.Aiming);
            float fill = Phase == ThrowPhase.Locked ? Mathf.Lerp(.08f, 1f, progress) : 1f;
            warningDisc.localScale = new Vector3(config.DangerRadius * 2f * fill, .015f, config.DangerRadius * 2f * fill);
            if (Phase == ThrowPhase.Aiming || Phase == ThrowPhase.Locked)
            {
                PoseScale = Vector3.Scale(restScale, new Vector3(1f + .18f * progress, 1f - .22f * progress, 1f + .18f * progress));
                transform.localScale = PoseScale;
            }
            if (Phase == ThrowPhase.Flight)
            {
                projectile.gameObject.SetActive(true);
                float t = Mathf.Clamp01(elapsed / config.FlightDuration);
                projectile.position = Vector3.Lerp(launchPosition, targetPosition + Vector3.up * .15f, t)
                    + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 2f);
            }
            discProperties.SetColor(BaseColor, Phase == ThrowPhase.Impact ? new Color(1f, .9f, .65f)
                : Phase == ThrowPhase.Flight ? new Color(1f, .25f, .12f) : new Color(1f, .55f, .12f));
            discRenderer.SetPropertyBlock(discProperties);
            if (Phase == ThrowPhase.Impact)
                warningDisc.localScale = new Vector3(config.DangerRadius * 2f, .025f, config.DangerRadius * 2f);
        }
        private static Vector3 Ground(Vector3 position) => new Vector3(position.x, 0f, position.z);
    }
}
