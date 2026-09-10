using System;

namespace HouseOfBosses.Core
{
    public enum BattleState { Ready, Running, Paused, Won, Lost }

    // Owns health and terminal transitions. Unity objects only request changes.
    public sealed class BattleSession
    {
        private readonly Health player;
        private readonly Health boss;

        public event Action Changed;
        public BattleState State { get; private set; } = BattleState.Ready;
        public int PlayerHealth => player.Current;
        public int BossHealth => boss.Current;
        public int PlayerMaxHealth => player.Maximum;
        public int BossMaxHealth => boss.Maximum;
        public bool IsRunning => State == BattleState.Running;

        public BattleSession(int playerHealth, int bossHealth)
        {
            player = new Health(playerHealth);
            boss = new Health(bossHealth);
        }

        public bool Start()
        {
            if (State != BattleState.Ready)
                return false;
            ChangeState(BattleState.Running);
            return true;
        }

        public bool Pause()
        {
            if (!IsRunning)
                return false;
            ChangeState(BattleState.Paused);
            return true;
        }

        public bool Resume()
        {
            if (State != BattleState.Paused)
                return false;
            ChangeState(BattleState.Running);
            return true;
        }

        public bool DamagePlayer(int amount) => Damage(player, amount, BattleState.Lost);
        public bool DamageBoss(int amount) => Damage(boss, amount, BattleState.Won);

        public void Restart()
        {
            player.Reset();
            boss.Reset();
            ChangeState(BattleState.Running);
        }

        private bool Damage(Health target, int amount, BattleState terminalState)
        {
            if (!IsRunning)
                return false;
            target.Damage(amount);
            if (target.IsDepleted)
                State = terminalState;
            Changed?.Invoke();
            return true;
        }

        private void ChangeState(BattleState state)
        {
            State = state;
            Changed?.Invoke();
        }
    }
}
