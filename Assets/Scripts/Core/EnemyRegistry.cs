using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.Core
{
    public class EnemyRegistry
    {
        private readonly HashSet<EnemyComponents> _allEnemies = new();
        private readonly List<EnemyComponents> _activeEnemies = new();
        private readonly Dictionary<Collider, EnemyComponents> _enemyColliders = new();

        ~EnemyRegistry()
        {
            foreach (EnemyComponents enemy in _allEnemies)
            {
                if (enemy.IsNull())
                {
                    continue;
                }

                enemy.Enabled -= Add;
                enemy.Disabled -= Remove;
            }
        }

        public void Register(EnemyComponents enemy)
        {
            if (_allEnemies.Add(enemy) == false)
            {
                return;
            }

            enemy.Enabled += Add;
            enemy.Disabled += Remove;

            if (enemy.TryGetComponent(out Collider collider))
            {
                _enemyColliders.Add(collider, enemy);
            }
        }

        public List<EnemyComponents> GetClosest(Vector3 position, int count)
        {
            return _activeEnemies.OrderBy(enemy => position.SqrDistanceTo(enemy.transform))
                .Take(count.ThrowIfNegative())
                .ToList();
        }

        public EnemyComponents GetClosest(Vector3 position)
        {
            return _activeEnemies.OrderBy(enemy => position.SqrDistanceTo(enemy.transform))
                .FirstOrDefault();
        }

        public List<EnemyComponents> GetClosest(Vector3 position, float radius, int count = 1)
        {
            radius *= radius.ThrowIfNegative();

            return _activeEnemies.Select(enemy => new Cache(enemy, position))
                .Where(cache => cache.SqrDistance <= radius)
                .OrderBy(cache => cache.SqrDistance)
                .Select(cache => cache.Enemy)
                .Take(count)
                .ToList();
        }

        public List<EnemyComponents> GetInRadius(Vector3 position, float radius)
        {
            radius *= radius.ThrowIfNegative();
            List<EnemyComponents> result = new();

            foreach (EnemyComponents enemy in _activeEnemies)
            {
                if (position.SqrDistanceTo(enemy.transform) <= radius)
                {
                    result.Add(enemy);
                }
            }

            return result;
        }


        public bool IsEnemy(Collider collider, out EnemyComponents enemy)
        {
            return _enemyColliders.TryGetValue(collider.ThrowIfNull(), out enemy);
        }

        private void Add(EnemyComponents enemy)
        {
            _activeEnemies.Add(enemy);
        }

        private void Remove(EnemyComponents enemy)
        {
            _activeEnemies.Remove(enemy);
        }

        private readonly struct Cache
        {
            public readonly EnemyComponents Enemy;
            public readonly float SqrDistance;

            public Cache(EnemyComponents enemy, Vector3 position)
            {
                Enemy = enemy;
                SqrDistance = position.SqrDistanceTo(Enemy.transform);
            }
        }
    }
}
