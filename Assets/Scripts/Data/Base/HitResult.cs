using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.Data.Base
{
    public readonly struct HitResult
    {
        public readonly int DealtDamage;
        public readonly bool IsKilled;

        public HitResult(float dealtDamage, bool isKilled)
            : this((int)dealtDamage, isKilled)
        {
        }

        public HitResult(int dealtDamage, bool isKilled)
        {
            DealtDamage = dealtDamage.ThrowIfNegative();
            IsKilled = isKilled;
        }
    }
}
