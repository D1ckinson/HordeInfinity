using System;
using System.Collections.Generic;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Data.Value;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.HeroLogic
{
    [RequireComponent(typeof(SphereCollider))]
    public class LootCollector : MonoBehaviour
    {
        private const float CollectDistance = 1f;
        private const float ExperienceTransferDelay = 0.15f;

        private readonly List<Loot> _loots = new();

        private float _time;
        private float _pullSpeed;
        private SphereCollider _collectArea;
        private IWalletService _wallet;
        private HeroLevel _heroLevel;

        public event Action<int> GoldValueChanged;

        public LootAffecter LootAffecter { get; } = new();

        public IValueContainer AttractionRadius { get; private set; }

        public float CollectedGold { get; private set; }

        private void Awake()
        {
            _collectArea = GetComponent<SphereCollider>();
            _collectArea.isTrigger = true;
        }

        private void OnDestroy()
        {
            if (AttractionRadius.IsNotNull())
            {
                AttractionRadius.ValueChanged -= SetRadius;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Loot loot) == false || _loots.Contains(loot))
            {
                return;
            }

            _loots.Add(loot);
        }

        public void Initialize(
            IValueContainer attractionRadius,
            float pullSpeed,
            IWalletService wallet,
            HeroLevel heroLevel)
        {
            AttractionRadius = attractionRadius.ThrowIfNull();
            _pullSpeed = pullSpeed.ThrowIfZeroOrLess();
            _wallet = wallet.ThrowIfNull();
            _heroLevel = heroLevel.ThrowIfNull();

            _collectArea.radius = AttractionRadius.Value;
            AttractionRadius.ValueChanged += SetRadius;
        }

        public void Run()
        {
            UpdateService.RegisterUpdate(TransferExperience);
            UpdateService.RegisterFixedUpdate(AttractLoot);
        }

        public void Stop()
        {
            UpdateService.UnregisterUpdate(TransferExperience);
            UpdateService.UnregisterFixedUpdate(AttractLoot);

            _loots.ForEach(loot => loot.Rigidbody.velocity = Vector3.zero);
        }

        public void Reset()
        {
            Stop();
            _loots.Clear();
            LootAffecter.Reset();
            AttractionRadius.Reset();
        }

        public void TransferGold()
        {
            if (CollectedGold > Constants.Zero)
            {
                _wallet.Add((int)CollectedGold);

                CollectedGold = Constants.Zero;
                GoldValueChanged?.Invoke((int)CollectedGold);
            }
        }

        private void TransferExperience(float deltaTime)
        {
            if (_heroLevel.IsNull())
            {
                return;
            }

            _time += Time.deltaTime;

            if (_time > ExperienceTransferDelay)
            {
                _heroLevel.Transfer();
                _time = Constants.Zero;
            }
        }

        private void AttractLoot(float deltaTime)
        {
            for (int i = _loots.LastIndex(); i >= Constants.Zero; i--)
            {
                Loot loot = _loots[i];

                Vector3 distance = transform.position - loot.transform.position;
                Vector3 rawDirection = distance / (distance.magnitude + Constants.One);

                loot.Rigidbody.velocity = rawDirection * _pullSpeed;

                if (distance.sqrMagnitude <= CollectDistance)
                {
                    Collect(loot);
                }
            }
        }

        private void Collect(Loot loot)
        {
            _loots.Remove(loot);
            loot.SetActive(false);

            float resultValue = LootAffecter.Affect(loot.Value, loot.Type);

            switch (loot.Type)
            {
                case LootType.Coin:
                    CollectGold(resultValue);
                    break;

                case LootType.Experience:
                    _heroLevel.Add(resultValue);
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        private void CollectGold(float value)
        {
            CollectedGold += value;
            GoldValueChanged?.Invoke((int)CollectedGold);
        }

        private void SetRadius(ValueContainer container)
        {
            _collectArea.radius = container.Value;
        }
    }
}
