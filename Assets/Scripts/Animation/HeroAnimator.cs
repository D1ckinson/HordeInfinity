using Assets.Scripts.AbilitySystem.Abilities;
using Assets.Scripts.Animation.Types;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.Animation
{
    public class HeroAnimator
    {
        private readonly IAnimator _animator;
        private readonly ITellDirection _tellDirection;
        private readonly SwordStrike _swordStrike;

        public HeroAnimator(Animator animator, ITellDirection tellDirection, SwordStrike swordStrike)
        {
            _animator = new EntityAnimator<HeroAnimation>(animator.ThrowIfNull());

            _tellDirection = tellDirection.ThrowIfNull();
            _swordStrike = swordStrike.ThrowIfNull();
        }
    }
}
