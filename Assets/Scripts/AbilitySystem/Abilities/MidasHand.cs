using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.AbilitySystem.StatTypes;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Scripts.AbilitySystem.Abilities
{
    [Preserve]
    public class MidasHand : Ability
    {
        private readonly LayerMask _damageLayer;
        private readonly Collider[] _colliders = new Collider[50];
        private readonly Transform _heroCenter;
        private readonly AudioSource _hitSound;
        private readonly Dictionary<LootType, LootDropAffect> _dropAffects = new();

        public MidasHand(AbilityData abilityData)
            : base(abilityData)
        {
            AbilityConfig config = abilityData.ThrowIfNull().Configs[AbilityType.MidasHand];

            _damageLayer = config.DamageLayer;
            _heroCenter = abilityData.HeroCenter;

            _hitSound = config.HitSound.Instantiate(_heroCenter);
            _dropAffects.Add(LootType.Coin, default);
            OnStatsUpdate();
        }

        protected override void OnDispose()
        {
            _hitSound.DestroyGameObject();
        }

        protected override void Apply()
        {
            int count = Physics.OverlapSphereNonAlloc(
                _heroCenter.position,
                CurrentStats.Get(FloatStatType.Range),
                _colliders,
                _damageLayer);

            float distance = float.MaxValue;
            Collider closest = null;

            for (int i = Constants.Zero; i < count; i++)
            {
                Collider collider = _colliders[i];
                float sqrDistance = (collider.transform.position - _heroCenter.position).sqrMagnitude;

                if (sqrDistance < distance)
                {
                    closest = collider;
                    distance = sqrDistance;
                }
            }

            if (closest.IsNotNull() && closest.TryGetComponent(out Health health))
            {
                RecordHitResult(health.TakeDamage(CurrentStats.Get(FloatStatType.Damage), _dropAffects));
                _hitSound.Play();
            }
        }

        protected override void OnStatsUpdate()
        {
            _dropAffects[LootType.Coin] = new(
                LootType.Coin,
                CurrentStats.Get(FloatStatType.GoldPercent),
                Constants.Hundred);
        }
    }
}
