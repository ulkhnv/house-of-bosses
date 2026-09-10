using System;

namespace HouseOfBosses.Core
{
    public sealed class Health
    {
        public int Maximum { get; }
        public int Current { get; private set; }
        public bool IsDepleted => Current == 0;

        public Health(int maximum)
        {
            if (maximum <= 0)
                throw new ArgumentOutOfRangeException(nameof(maximum));

            Maximum = maximum;
            Current = maximum;
        }

        public bool Damage(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDepleted)
                return false;

            Current = Math.Max(0, Current - amount);
            return true;
        }

        public void Reset() => Current = Maximum;
    }
}
