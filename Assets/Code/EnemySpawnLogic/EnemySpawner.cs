using Assets.Code.CharactersLogic.EnemyLogic;
using Assets.Code.Core;
using Assets.Code.Data.SettingsStructures;
using Assets.Code.Tools.Base;
using UnityEngine;

namespace Assets.Code.EnemySpawnLogic
{
    public class EnemySpawner
    {
        private const float DelayDecreaseValue = 0.05f;

        private readonly EnemyFactory _enemyFactory;
        private readonly Transform _hero;
        private readonly SpawnTypeByTime[] _spawnTypeByTime;
        private readonly EnemySpawnerSettings _settings;
        private readonly GameAreaSettings _gameAreaSettings;

        private int _spawnTypeIndex = -1;
        private float _delay;

        private float _goldEnemySpawnDelay;

        public EnemySpawner(
            EnemyFactory enemyFactory,
            Transform hero,
            SpawnTypeByTime[] spawnTypeByTime,
            EnemySpawnerSettings settings,
            GameAreaSettings gameAreaSettings)
        {
            _enemyFactory = enemyFactory.ThrowIfNull();
            _hero = hero.ThrowIfNull();
            _spawnTypeByTime = spawnTypeByTime.ThrowIfNullOrEmpty();
            _settings = settings;
            _gameAreaSettings = gameAreaSettings;
        }

        public void Run()
        {
            SetSpawnType();
            UpdateService.RegisterUpdate(SpawnEnemy);
            _goldEnemySpawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);
        }

        public void Pause()
        {
            _enemyFactory.StopAll();

            TimerService.PauseTimer(this, SetSpawnType);
            UpdateService.UnregisterUpdate(SpawnEnemy);
        }

        public void Continue()
        {
            _enemyFactory.ContinueAll();

            TimerService.ResumeTimer(this, SetSpawnType);
            UpdateService.RegisterUpdate(SpawnEnemy);
        }

        public void Reset()
        {
            UpdateService.UnregisterUpdate(SpawnEnemy);
            TimerService.StopTimer(this, SetSpawnType);

            _spawnTypeIndex = -Constants.One;
            _enemyFactory.DisableAll();
        }

        private void SpawnEnemy(float deltaTime)
        {
            if (_enemyFactory.ActiveCount >= _settings.SpawnLimit)
            {
                return;
            }

            _delay += deltaTime;
            _goldEnemySpawnDelay -= deltaTime;

            if (_delay < _settings.Delay - DelayDecreaseValue * _spawnTypeIndex)
            {
                return;
            }

            TrySpawnGoldEnemy();
            EnemyComponents enemy = _enemyFactory.Create(_spawnTypeByTime[_spawnTypeIndex].Type);
            SetTransform(enemy.transform);

            _delay = Constants.Zero;
        }

        private void SetSpawnType()
        {
            int nextIndex = _spawnTypeIndex + Constants.One;

            if (_spawnTypeByTime.Length == nextIndex)
            {
                TimerService.StopTimer(this, SetSpawnType);

                return;
            }

            int time = _spawnTypeByTime[nextIndex].Time;
            _spawnTypeIndex = nextIndex;

            TimerService.StartTimer(time, SetSpawnType, this, true);
        }

        private void TrySpawnGoldEnemy()
        {
            if (_goldEnemySpawnDelay > Constants.Zero)
            {
                return;
            }

            _goldEnemySpawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);
            EnemyComponents enemy = _enemyFactory.Create(CharacterType.GoldEnemy);
            SetTransform(enemy.transform);
        }

        private void SetTransform(Transform enemy)
        {
            Vector3 position = GenerateRandomPoint();
            Vector3 direction = _hero.position - position;

            direction.y = Constants.Zero;
            Quaternion rotation = Quaternion.LookRotation(direction);

            enemy.transform.SetPositionAndRotation(position, rotation);
        }

        private Vector3 GenerateRandomPoint()
        {
            Vector3 point;

            do
            {
                Vector3 distance = Utilities.GenerateRandomDirection() * _settings.Radius;
                point = _hero.position + distance;
            } while (IsPositionInGameArea(point) == false);

            return point;
        }

        private bool IsPositionInGameArea(Vector3 position)
        {
            float distance = Vector3.Distance(_gameAreaSettings.Center, position);

            return distance <= _gameAreaSettings.Radius;
        }
    }
}
