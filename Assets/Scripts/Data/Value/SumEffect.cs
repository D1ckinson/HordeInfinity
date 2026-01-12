namespace Assets.Scripts.Data.Value
{
    public class SumEffect : ValueEffect
    {
        public SumEffect(float value, int priority = 0)
            : base(value, priority)
        {
        }

        public override float Apply(float value)
        {
            return value + Value;
        }
    }
}
