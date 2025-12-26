using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.BuffView;
using UnityEngine;

namespace Assets.Scripts.SpellBooks.Books
{
    public class PowerBook : SpellBook
    {
        [SerializeField] private MultiplyEffect _effect;
        [SerializeField] private BuffType _type = BuffType.Power;
        [SerializeField][Min(1f)] private float _time = 15f;

        protected override void Apply(HeroComponents hero)
        {
            hero.AbilityContainer.AddEffect(_effect, _time);
            hero.BuffView.AddBuff(_type, _time);

            this.SetActive(false);
        }
    }
}
