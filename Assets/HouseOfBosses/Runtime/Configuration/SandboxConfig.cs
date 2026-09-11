using UnityEngine;

namespace HouseOfBosses.Configuration
{
    [CreateAssetMenu(menuName = "House of Bosses/Sandbox Config")]
    public sealed class SandboxConfig : ScriptableObject
    {
        [Header("Player")]
        [SerializeField, Min(1)] private int playerHealth = 5;
        [SerializeField, Min(0.1f)] private float moveSpeed = 5.5f;
        [SerializeField, Min(0.1f)] private float shotInterval = 1.1f;
        [SerializeField, Min(1)] private int shotDamage = 1;

        [Header("Stop to charge — prototype")]
        [SerializeField] private bool chargeEnabled;
        [SerializeField, Min(.1f)] private float chargeDuration = .6f;
        [SerializeField, Min(1)] private int chargedDamage = 3;
        public bool ChargeEnabled => chargeEnabled;
        public float ChargeDuration => Mathf.Max(.1f, chargeDuration);
        public int ChargedDamage => Mathf.Max(1, chargedDamage);

        [Header("Boss throw — prototype")]
        [SerializeField, Min(1)] private int bossHealth = 30;
        [SerializeField, Min(0.1f)] private float warningDuration = 1.1f;
        [SerializeField, Min(0.1f)] private float recoveryDuration = 1.7f;
        [SerializeField, Min(0.1f)] private float dangerRadius = 1.65f;
        [SerializeField, Min(1)] private int bossDamage = 1;

        [SerializeField, Min(0.1f)] private float aimDuration = 0.45f;
        [SerializeField, Min(0.1f)] private float flightDuration = 0.4f;
        [SerializeField, Min(0.05f)] private float impactDuration = 0.18f;
        [SerializeField, Min(0.1f)] private float hitProtectionDuration = 0.65f;

        [Header("Arena (XZ plane, world units)")]
        [SerializeField] private Vector2 movementHalfSize = new Vector2(3.8f, 5.8f);
        [SerializeField] private Vector3 playerSpawn = new Vector3(0f, 0.65f, -3.5f);

        public int PlayerHealth => Mathf.Max(1, playerHealth);
        public float MoveSpeed => Mathf.Max(0.1f, moveSpeed);
        public float ShotInterval => Mathf.Max(0.1f, shotInterval);
        public int ShotDamage => Mathf.Max(1, shotDamage);
        public int BossHealth => Mathf.Max(1, bossHealth);
        public float AimDuration => Mathf.Max(0.1f, aimDuration);
        public float FlightDuration => Mathf.Max(0.1f, flightDuration);
        public float ImpactDuration => Mathf.Max(0.05f, impactDuration);
        public float HitProtectionDuration => Mathf.Max(0.1f, hitProtectionDuration);
        public float WarningDuration => Mathf.Max(0.1f, warningDuration);
        public float RecoveryDuration => Mathf.Max(0.1f, recoveryDuration);
        public float DangerRadius => Mathf.Max(0.1f, dangerRadius);
        public int BossDamage => Mathf.Max(1, bossDamage);
        public Vector2 MovementHalfSize => new Vector2(
            Mathf.Max(1f, movementHalfSize.x), Mathf.Max(1f, movementHalfSize.y));
        public Vector3 PlayerSpawn => playerSpawn;
    }
}
