using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.SettingsStructures;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.EnemySpawnLogic
{
    public class EnemySpawner
    {
        private readonly EnemyFactory _enemyFactory;
        private readonly Transform _hero;
        private readonly SpawnTypeByTime[] _spawnTypeByTime;
        private readonly EnemySpawnerSettings _settings;
        private readonly GameAreaSettings _gameAreaSettings;

        private int _spawnTypeIndex = -1;
        private float _currentDelay;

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

        ~EnemySpawner()
        {
            TimerService.StopAllTimersForOwner(this);
        }

        public void Run()
        {
            SetSpawnType();
            int goldEnemySpawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);
            TimerService.StartTimer(goldEnemySpawnDelay, SpawnGoldEnemy, this, true);
        }

        public void Pause()
        {
            _enemyFactory.StopAll();

            TimerService.PauseTimer(this, SetSpawnType);
            TimerService.PauseTimer(this, SpawnEnemy);
            TimerService.PauseTimer(this, SpawnGoldEnemy);
        }

        public void Continue()
        {
            _enemyFactory.ContinueAll();

            TimerService.ResumeTimer(this, SetSpawnType);
            TimerService.ResumeTimer(this, SpawnEnemy);
            TimerService.ResumeTimer(this, SpawnGoldEnemy);
        }

        public void Reset()
        {
            TimerService.StopTimer(this, SetSpawnType);
            TimerService.StopTimer(this, SpawnEnemy);
            TimerService.StopTimer(this, SpawnGoldEnemy);

            _spawnTypeIndex = -Constants.One;
            _enemyFactory.DisableAll();
        }

        private void SpawnEnemy()
        {
            if (_enemyFactory.ActiveCount >= _settings.SpawnLimit)
            {
                return;
            }

            EnemyComponents enemy = _enemyFactory.Create(_spawnTypeByTime[_spawnTypeIndex].Type);
            SetTransform(enemy.transform);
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

            _currentDelay = Mathf.Max(_settings.Delay - (_settings.DelayDecreaseValue * _spawnTypeIndex), _settings.MinDelay);

            TimerService.StartTimer(time, SetSpawnType, this, true);
            TimerService.StartTimer(_currentDelay, SpawnEnemy, this, true);
        }

        private void SpawnGoldEnemy()
        {
            int goldEnemySpawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);

            EnemyComponents enemy = _enemyFactory.Create(CharacterType.GoldEnemy);
            SetTransform(enemy.transform);

            TimerService.StartTimer(goldEnemySpawnDelay, SpawnGoldEnemy, this, true);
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
