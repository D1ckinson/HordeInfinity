using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Data.Value;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.BuffView;
using UnityEngine;

namespace Assets.Scripts.SpellBooks.Books
{
    public class ProtectionBook : SpellBook
    {
        [SerializeField][Min(1f)] private float _additionalResist = 100f;
        [SerializeField][Min(1f)] private float _time = 15f;
        [SerializeField] private BuffType _type = BuffType.Armor;

        private IValueEffect _effect;

        private void Awake()
        {
            _effect = new SumEffect(-_additionalResist);
        }

        protected override void Apply(HeroComponents hero)
        {
            Resist resist = hero.Health.Resist;

            resist.AddEffect(_effect);
            hero.BuffView.AddBuff(_type, _time);

            TimerService.StartTimer(_time, () => resist.RemoveEffect(_effect));
            this.SetActive(false);
        }
    }
}
