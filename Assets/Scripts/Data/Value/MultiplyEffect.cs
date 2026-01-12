namespace Assets.Scripts.Data.Value
{
    public class MultiplyEffect : ValueEffect
    {
        public MultiplyEffect(float value, int priority = 1)
            : base(value, priority)
        {
        }

        public override float Apply(float value)
        {
            return value * Value;
        }
    }
}
