using System;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.EnemyLogic
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CollisionDamage))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(EnemyBooster))]
    public class EnemyComponents : MonoBehaviour
    {
        [SerializeField] private Animator _animator;

        private DeathTriger _deathTriger;

        public event Action<EnemyComponents> Enabled;
        public event Action<EnemyComponents> Disabled;

        [field: SerializeField] public Collider Collider { get; private set; }

        public Health Health { get; private set; }

        public CollisionDamage CollisionDamage { get; private set; }

        public CharacterType CharacterType { get; private set; }

        public Rigidbody Rigidbody { get; private set; }

        public Mover Mover { get; private set; }

        public Rotator Rotator { get; private set; }

        public EnemyBooster Booster { get; private set; }

        private void Awake()
        {
            Health = GetComponent<Health>();
            CollisionDamage = GetComponent<CollisionDamage>();
            Rigidbody = GetComponent<Rigidbody>();
            Booster = GetComponent<EnemyBooster>();
        }

        public void OnEnable()
        {
            Enabled?.Invoke(this);
        }

        public void OnDisable()
        {
            Disabled?.Invoke(this);
        }

        public void Initialize(CharacterConfig config, ITellDirection directionSource, LootSpawner lootSpawner)
        {
            config.ThrowIfNull();

            ValueContainer speed = new(config.MoveSpeed);
            Mover = new(directionSource, Rigidbody, _animator, speed);
            Rotator = new(directionSource, Rigidbody, config.RotationSpeed);

            Regenerator regenerator = new(Health, config.Regeneration);
            Resist resist = new(config.Resist);

            float triggerValue = config.MaxHealth * Constants.PercentToMultiplier(config.InvincibilityTriggerPercent);
            Invincibility invincibility = new(config.InvincibilityDuration, triggerValue);
            _deathTriger = new(lootSpawner, config.Loot, this);
            Health.Initialize(config.MaxHealth, invincibility, regenerator, resist, _animator, _deathTriger);

            CollisionDamage.Initialize(config.Damage, config.DamageLayer);
            Booster.Initialize(Mover, Health);
            CharacterType = config.Type;
        }
    }
}
