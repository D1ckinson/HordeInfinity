using System.Collections.Generic;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.GeneralLogic
{
    public class DeathTriger
    {
        private readonly LootSpawner _lootSpawner;
        private readonly LootDropInfo[] _loots;
        private readonly EnemyComponents _owner;

        public DeathTriger(
            LootSpawner lootSpawner,
            LootDropInfo[] loots,
            EnemyComponents owner)
        {
            _lootSpawner = lootSpawner.ThrowIfNull();
            _loots = loots.ThrowIfNullOrEmpty();
            _owner = owner.ThrowIfNull();
        }

        public void OnDeath(Dictionary<LootType, LootDropAffect> dropAffects = null)
        {
            foreach (LootDropInfo lootConfig in _loots)
            {
                float dropChance = lootConfig.DropChance;
                int value = lootConfig.Value;
                LootType type = lootConfig.Type;

                if (dropAffects.IsNotNull() && dropAffects.TryGetValue(type, out LootDropAffect affect))
                {
                    dropChance += affect.AdditionalChance;
                    value += (int)(value * Constants.PercentToMultiplier(affect.AdditionalDropPercent));
                }

                if (Random.Range(Constants.Zero, Constants.Hundred) > dropChance)
                {
                    continue;
                }

                _lootSpawner.Spawn(type, _owner.transform.position, value);
            }

            _owner.SetActive(false);
            _owner.Mover.Stop();
            _owner.Rotator.Stop();
        }
    }
}
