using HouseOfBosses.Configuration;
using HouseOfBosses.Core;
using HouseOfBosses.Input;
using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class PlayerAutoAttack : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        public void ConfigureMuzzle(Transform point) => muzzle = point;
        [SerializeField] private PointerMovementInput movementInput;
        public void ConfigureInput(PointerMovementInput input) => movementInput = input;
        public bool ChargeEnabled { get; private set; }
        public float ChargeProgress => config == null ? 0f : chargeElapsed / config.ChargeDuration;
        public bool IsCoolingDown => remaining > 0f;
        public bool LastShotCharged { get; private set; }
        private float chargeElapsed;
        private BattleSession session;
        private SandboxConfig config;
        private Transform target;
        private LineRenderer shot;
        private float remaining;
        private float flashRemaining;

        public void Initialize(BattleSession battle, SandboxConfig settings, Transform boss)
        {
            session = battle;
            config = settings;
            target = boss;
            shot = GetComponent<LineRenderer>();
            ChargeEnabled = config.ChargeEnabled;
            ResetAttack();
        }

        public void ResetAttack()
        {
            remaining = ChargeEnabled ? 0f : config.ShotInterval;
            chargeElapsed = 0f;
            LastShotCharged = false;
            flashRemaining = 0f;
            shot.enabled = false;
        }

        public void SetChargeEnabled(bool value)
        {
            if (session == null || session.IsRunning) return;
            ChargeEnabled = value;
            ResetAttack();
        }

        public void HideShot()
        {
            if (shot != null) shot.enabled = false;
            chargeElapsed = 0f;
        }

        private void Update() => Advance(Time.deltaTime, movementInput != null && movementInput.Direction.sqrMagnitude > 0f);

        // Shared cooldown: moving cancels charge, but cannot bypass the rate of fire.
        public void Advance(float deltaTime, bool moving)
        {
            if (session == null || !session.IsRunning || deltaTime <= 0f || float.IsNaN(deltaTime)) return;
            flashRemaining = Mathf.Max(0f, flashRemaining - deltaTime);
            shot.enabled = flashRemaining > 0f;
            if (moving) chargeElapsed = 0f;
            if (remaining > 0f)
            {
                remaining = Mathf.Max(0f, remaining - deltaTime);
                if (remaining > 0f) return;
                // Start charging on the next frame; a hitch must not consume an unseen charge.
                if (ChargeEnabled && !moving) return;
            }
            bool charged = ChargeEnabled && !moving;
            if (charged)
            {
                chargeElapsed = Mathf.Min(config.ChargeDuration, chargeElapsed + deltaTime);
                if (chargeElapsed < config.ChargeDuration) return;
            }
            chargeElapsed = 0f;
            remaining = config.ShotInterval;
            LastShotCharged = charged;
            shot.SetPosition(0, muzzle != null ? muzzle.position : transform.position);
            shot.SetPosition(1, target.position);
            shot.startWidth = shot.endWidth = charged ? .2f : .07f;
            flashRemaining = charged ? .18f : .09f;
            shot.enabled = true;
            session.DamageBoss(charged ? config.ChargedDamage : config.ShotDamage);
        }
    }
}
