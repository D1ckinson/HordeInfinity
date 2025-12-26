using Assets.Code.Data.Base;
using System;

namespace Assets.Scripts.AbilitySystem.Interfaces
{
    public interface IProjectile
    {
        public event Action<HitResult> Hit;
    }
}
