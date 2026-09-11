using HouseOfBosses.Configuration;
using HouseOfBosses.Core;
using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class PlayerAutoAttack : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        public void ConfigureMuzzle(Transform point) => muzzle = point;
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
            ResetAttack();
        }

        public void ResetAttack()
        {
            remaining = config.ShotInterval;
            flashRemaining = 0f;
            shot.enabled = false;
        }

        public void HideShot() { if (shot != null) shot.enabled = false; }

        private void Update()
        {
            if (session == null || !session.IsRunning) return;
            flashRemaining -= Time.deltaTime;
            shot.enabled = flashRemaining > 0f;
            remaining -= Time.deltaTime;
            if (remaining > 0f) return;
            remaining += config.ShotInterval;
            shot.SetPosition(0, muzzle != null ? muzzle.position : transform.position);
            shot.SetPosition(1, target.position);
            flashRemaining = 0.09f;
            shot.enabled = true;
            session.DamageBoss(config.ShotDamage);
        }
    }
}
