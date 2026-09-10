using HouseOfBosses.Configuration;
using HouseOfBosses.Core;
using HouseOfBosses.Input;
using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    public sealed class PlayerMotor : MonoBehaviour
    {
        private BattleSession session;
        private SandboxConfig config;
        private PointerMovementInput input;

        public void Initialize(BattleSession battle, SandboxConfig settings, PointerMovementInput movementInput)
        {
            session = battle;
            config = settings;
            input = movementInput;
            ResetPosition();
        }

        public void ResetPosition() => transform.position = config.PlayerSpawn;

        private void Update()
        {
            if (session == null || !session.IsRunning) return;
            Vector2 direction = input.Direction;
            Vector3 next = transform.position + new Vector3(direction.x, 0f, direction.y)
                * (config.MoveSpeed * Time.deltaTime);
            Vector2 limits = config.MovementHalfSize;
            next.x = Mathf.Clamp(next.x, -limits.x, limits.x);
            next.z = Mathf.Clamp(next.z, -limits.y, limits.y);
            transform.position = next;
        }
    }
}
