using Assets.Code.CharactersLogic.EnemyLogic;
using Assets.Code.CharactersLogic.Movement.Configs;
using Assets.Code.CharactersLogic.Movement.DirectionSources;
using Assets.Code.Core;
using Assets.Code.Data.Base;
using Assets.Code.LootSystem;
using Assets.Code.Tools.Base;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Code.EnemySpawnLogic
{
    public class EnemyFactory
    {
        private readonly LootSpawner _lootSpawner;
        private readonly Transform _hero;
        private readonly Dictionary<CharacterType, Pool<EnemyComponents>> _pools;
        private readonly CharacterConfig _goldEnemy;
        private readonly SocialDirectionTellerConfig _socialConfig;

        public EnemyFactory(
            Dictionary<CharacterType, CharacterConfig> enemiesConfigs,
            LootSpawner lootSpawner,
            Transform hero,
            CharacterConfig goldEnemy,
            SocialDirectionTellerConfig socialConfig)
        {
            _lootSpawner = lootSpawner.ThrowIfNull();
            _hero = hero.ThrowIfNull();
            _goldEnemy = goldEnemy.ThrowIfNull();
            _socialConfig = socialConfig.ThrowIfNull();

            _pools = new();

            foreach (KeyValuePair<CharacterType, CharacterConfig> pair in enemiesConfigs)
            {
                _pools.Add(pair.Key, new(() => Create(pair.Value)));
            }

            _pools.Add(CharacterType.GoldEnemy, new(CreateGoldEnemy));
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
            LayerMask layer = Constants.One << enemy.gameObject.layer;

            SocialDirectionTeller directionTeller = new(enemy.transform, _hero, _socialConfig, enemy.Collider, layer);

            enemy.Initialize(config, directionTeller, _lootSpawner);

            return enemy;
        }

        private EnemyComponents CreateGoldEnemy()
        {
            EnemyComponents enemy = _goldEnemy.Prefab.Instantiate().GetComponentOrThrow<EnemyComponents>();
            DirectionTellerFrom directionSource = new(enemy.transform, _hero);

            enemy.Initialize(_goldEnemy, directionSource, _lootSpawner);

            return enemy;
        }
    }
}
