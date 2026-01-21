using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Base
{
    public abstract class Buff
    {
        private readonly BuffData _data;

        public Buff(BuffData buffData)
        {
            _data = buffData.ThrowIfNull();
            Type = Constants.GetCoincidence<BuffType>(GetType());

            Level = _data.StartLevel;
            Value = Config.GetValue(Level);
        }

        public bool IsMaxed => Level == Config.MaxLevel;

        public HeroComponents Hero => _data.Hero;

        public BuffType Type { get; }

        public int Level { get; private set; }

        public float Value { get; private set; }

        private BuffConfig Config => _data.Configs[Type];

        public void LevelUp()
        {
            Level++;
            Value = Config.GetValue(Level);
            OnLevelUp();
        }

        public abstract void Apply();

        protected abstract void OnLevelUp();
    }
}
