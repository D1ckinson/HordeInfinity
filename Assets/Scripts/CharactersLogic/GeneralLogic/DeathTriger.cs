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

        public void OnDeath(DeathAffect deathAffect = default)
        {
            foreach (LootDropInfo lootConfig in _loots)
            {
                if (Random.Range(Constants.Zero, Constants.Hundred) > lootConfig.DropChance)
                {
                    continue;
                }

                _lootSpawner.Spawn(lootConfig.Type, _owner.transform.position, lootConfig.Value);
            }

            _owner.SetActive(false);
            _owner.Mover.Stop();
            _owner.Rotator.Stop();
        }
    }
}
