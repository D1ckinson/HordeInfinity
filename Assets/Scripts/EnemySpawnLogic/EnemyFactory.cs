using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.CharactersLogic.Movement.Configs;
using Assets.Scripts.CharactersLogic.Movement.DirectionSources;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.EnemySpawnLogic
{
    public class EnemyFactory
    {
        private readonly LootSpawner _lootSpawner;
        private readonly Transform _hero;
        private readonly Dictionary<CharacterType, Pool<EnemyComponents>> _pools = new();
        private readonly SocialDirectionTellerConfig _socialConfig;
        private readonly EnemyRegistry _enemyRegistry;

        private int _socialSaturation;

        public EnemyFactory(
            CharacterConfig[] enemiesConfigs,
            LootSpawner lootSpawner,
            Transform hero,
            SocialDirectionTellerConfig socialConfig,
            EnemyRegistry enemyRegistry)
        {
            enemiesConfigs.ThrowIfNullOrEmpty();
            _lootSpawner = lootSpawner.ThrowIfNull();
            _hero = hero.ThrowIfNull();
            _socialConfig = socialConfig.ThrowIfNull();
            _enemyRegistry = enemyRegistry.ThrowIfNull();

            foreach (CharacterConfig config in enemiesConfigs)
            {
                _pools.Add(config.Type, new(() => Create(config)));
            }
        }

        public int ActiveCount => _pools.Values.Sum(pool => pool.ReleaseCount);

        private IEnumerable<EnemyComponents> Active => _pools.Values.SelectMany(pool => pool.GetAllActive());

        public EnemyComponents Create(CharacterType characterType)
        {
            EnemyComponents enemy = _pools[characterType].Get();

            enemy.Mover.Run();
            enemy.Rotator.Run();

            return enemy;
        }

        public void DisableAll()
        {
            foreach (Pool<EnemyComponents> pool in _pools.Values)
            {
                pool.DisableAll();
                pool.ForEach(enemy => enemy.Booster.ResetHealthBoost());
            }

            _lootSpawner.DisableAll();
        }

        public void StopAll()
        {
            Active.ForEach(enemyComponent => enemyComponent.Mover.Stop());
        }

        public void ContinueAll()
        {
            Active.ForEach(enemyComponent => enemyComponent.Mover.Run());
        }

        private EnemyComponents Create(CharacterConfig config)
        {
            EnemyComponents enemy = config.Prefab.Instantiate().GetComponentOrThrow<EnemyComponents>();
            ITellDirection tellDirection = PickDirevtionTeller(config, enemy);

            enemy.Initialize(config, tellDirection, _lootSpawner);
            _enemyRegistry.Register(enemy);

            return enemy;
        }

        private ITellDirection PickDirevtionTeller(CharacterConfig config, EnemyComponents enemy)
        {
            if (config.Type == CharacterType.GoldEnemy)
            {
                return new DirectionTellerFrom(enemy.transform, _hero);
            }

            if (_socialSaturation < _socialConfig.Saturation)
            {
                _socialSaturation++;

                return new DirectionTellerTo(enemy.transform, _hero);
            }

            _socialSaturation = Constants.Zero;
            LayerMask layer = Constants.One << enemy.gameObject.layer;

            return new SocialDirectionTeller(enemy.transform, _hero, _socialConfig, enemy.Collider, layer);
        }
    }
}
