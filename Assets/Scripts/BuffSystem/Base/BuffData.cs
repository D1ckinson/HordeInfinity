using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.BuffSystem.Base
{
    public class BuffData
    {
        public BuffData(BuffConfig[] configs, HeroComponents hero, int startLevel = 1)
        {
            Configs = configs.ThrowIfNullOrEmpty().ToDictionary(config => config.Type);
            Hero = hero.ThrowIfNull();
            StartLevel = startLevel.ThrowIfZeroOrLess();
        }

        public int StartLevel { get; }

        public HeroComponents Hero { get; }

        public IReadOnlyDictionary<BuffType, BuffConfig> Configs { get; }
    }
}
