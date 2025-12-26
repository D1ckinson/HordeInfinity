using System;
using Assets.Scripts.Data.Base;

namespace Assets.Scripts.AbilitySystem.Interfaces
{
    public interface IProjectile
    {
        public event Action<HitResult> Hit;
    }
}
