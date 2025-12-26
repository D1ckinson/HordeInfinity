using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.CharactersLogic.Movement.Configs;
using Assets.Scripts.CharactersLogic.Movement.DirectionSources;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.EnemySpawnLogic
{
    public class EnemyFactory
    {
        private readonly LootSpawner _lootSpawner;
        private readonly Transform _hero;
        private readonly Dictionary<CharacterType, Pool<EnemyComponents>> _pools = new();
        private readonly SocialDirectionTellerConfig _socialConfig;

        private int _socialSaturation;

        public EnemyFactory(
            CharacterConfig[] enemiesConfigs,
            LootSpawner lootSpawner,
            Transform hero,
            SocialDirectionTellerConfig socialConfig)
        {
            enemiesConfigs.ThrowIfNullOrEmpty();
            _lootSpawner = lootSpawner.ThrowIfNull();
            _hero = hero.ThrowIfNull();
            _socialConfig = socialConfig.ThrowIfNull();

            foreach (CharacterConfig config in enemiesConfigs)
            {
                _pools.Add(config.Type, new(() => Create(config)));
            }
        }

        public int ActiveCount => _pools.Values.Sum(pool => pool.ReleaseCount);

        public EnemyComponents Create(CharacterType characterType)
        {
            EnemyComponents enemy = _pools[characterType].Get();

            enemy.Mover.Run();
            enemy.Rotator.Run();

            return enemy;
        }

        public void DisableAll()
        {
            _pools.ForEachValues(pool => pool.DisableAll());
            _pools.ForEachValues(pool => pool.ForEach(enemy => enemy.Booster.ResetHealthBoost()));
            _lootSpawner.DisableAll();
        }

        public void StopAll()
        {
            IEnumerable<EnemyComponents> enemyComponents = _pools.Values.SelectMany(pool => pool.GetAllActive());
            enemyComponents.ForEach(enemyComponent => enemyComponent.Mover.Stop());
        }

        public void ContinueAll()
        {
            IEnumerable<EnemyComponents> enemyComponents = _pools.Values.SelectMany(pool => pool.GetAllActive());
            enemyComponents.ForEach(enemyComponent => enemyComponent.Mover.Run());
        }

        private EnemyComponents Create(CharacterConfig config)
        {
            EnemyComponents enemy = config.Prefab.Instantiate().GetComponentOrThrow<EnemyComponents>();
            ITellDirection tellDirection;

            if (config.Type == CharacterType.GoldEnemy)
            {
                tellDirection = new DirectionTellerFrom(enemy.transform, _hero);
            }
            else if (_socialSaturation >= _socialConfig.Saturation)
            {
                _socialSaturation = Constants.Zero;

                LayerMask layer = Constants.One << enemy.gameObject.layer;
                tellDirection = new SocialDirectionTeller(enemy.transform, _hero, _socialConfig, enemy.Collider, layer);
            }
            else
            {
                _socialSaturation++;
                tellDirection = new DirectionTellerTo(enemy.transform, _hero);
            }

            enemy.Initialize(config, tellDirection, _lootSpawner);

            return enemy;
        }
    }
}
