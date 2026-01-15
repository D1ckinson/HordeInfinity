using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.BuffView;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.HeroLogic
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(LootCollector))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody))]
    public class HeroComponents : MonoBehaviour
    {
        private Vector3 _defaultPosition;

        [field: SerializeField] public Transform Center { get; private set; }

        [field: SerializeField] public BuffView BuffView { get; private set; }

        [field: SerializeField] public Animator Animator { get; private set; }

        public AbilityContainer AbilityContainer { get; } = new();

        public BuffContainer BuffContainer { get; } = new();

        public LootCollector LootCollector { get; private set; }

        public HeroLevel HeroLevel { get; private set; }

        public Rotator Rotator { get; private set; }

        public Health Health { get; private set; }

        public Mover Mover { get; private set; }

        private void Awake()
        {
            Health = GetComponent<Health>();
            LootCollector = GetComponent<LootCollector>();
            Animator = GetComponent<Animator>();

            _defaultPosition = transform.position;
        }

        public HeroComponents Initialize(
            ITellDirection directionSource,
            CharacterConfig config,
            HeroLevel heroLevel,
            IWalletService wallet)
        {
            Rigidbody rigidbody = GetComponent<Rigidbody>();
            HeroLevel = heroLevel.ThrowIfNull();

            ValueContainer speed = new(config.MoveSpeed);
            Mover = new(directionSource, rigidbody, Animator, speed);
            Rotator = new(directionSource, rigidbody, config.RotationSpeed);

            Regenerator regenerator = new(Health, config.Regeneration);
            Resist resist = new(config.Resist);
            float triggerValue = config.MaxHealth * Constants.PercentToMultiplier(config.InvincibilityTriggerPercent);
            Invincibility invincibility = new(config.InvincibilityDuration, triggerValue);
            Health.Initialize(config.MaxHealth, invincibility, regenerator, resist, Animator);

            IValueContainer attractionRadius = new ValueContainer(config.AttractionRadius, Constants.One);
            LootCollector.Initialize(attractionRadius, config.PullSpeed, wallet, heroLevel);

            return this;
        }

        public void SetDefaultPosition()
        {
            transform.SetPositionAndRotation(_defaultPosition, Quaternion.identity);
        }
    }
}
