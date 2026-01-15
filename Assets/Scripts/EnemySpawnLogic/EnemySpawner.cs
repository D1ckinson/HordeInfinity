using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.CharactersLogic.EnemyLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.SettingsStructures;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scripts.EnemySpawnLogic
{
    public class EnemySpawner
    {
        private readonly Dictionary<CharacterType, int> _weight = new();
        private readonly EnemySpawnerSettings _settings;
        private readonly Wave[] _waves;
        private readonly EnemyFactory _enemyFactory;
        private readonly GameAreaSettings _gameAreaSettings;
        private readonly Transform _hero;

        private int _waveIndesx = 0;
        private float _currentDelay;

        public EnemySpawner(
            Wave[] waves,
            EnemySpawnerSettings settings,
            EnemyFactory enemyFactory,
            GameAreaSettings gameAreaSettings,
            Transform hero)
        {
            _waves = waves.ThrowIfNullOrEmpty();
            _settings = settings.ThrowIfNull();
            _enemyFactory = enemyFactory.ThrowIfNull();
            _gameAreaSettings = gameAreaSettings;
            _hero = hero.ThrowIfNull();
            _currentDelay = _settings.Delay;
        }

        ~EnemySpawner()
        {
            TimerService.StopAllTimersForOwner(this);
        }

        public void Run()
        {
            SetWaveWeight();
            Wave wave = _waves[_waveIndesx];

            TimerService.StartTimer(_currentDelay, SpawnEnemy, this, true);
            TimerService.StartTimer(wave.Duration, UpgradeWave, this, true);

            int spawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);
            TimerService.StartTimer(spawnDelay, SpawnGoldEnemy, this, true);
        }

        public void Pause()
        {
            _enemyFactory.StopAll();

            TimerService.PauseTimer(this, SpawnEnemy);
            TimerService.PauseTimer(this, UpgradeWave);
        }

        public void Continue()
        {
            _enemyFactory.ContinueAll();

            TimerService.ResumeTimer(this, SpawnEnemy);
            TimerService.ResumeTimer(this, UpgradeWave);
        }

        public void Reset()
        {
            TimerService.StopAllTimersForOwner(this);

            _waveIndesx = Constants.Zero;
            _enemyFactory.DisableAll();

            _weight.Clear();
        }

        private void UpgradeWave()
        {
            if (_waveIndesx == _waves.LastIndex())
            {
                TimerService.StopTimer(this, UpgradeWave);

                return;
            }

            float currentDelay = _settings.Delay - (_settings.DelayDecreaseValue * _waveIndesx);
            _currentDelay = Mathf.Max(currentDelay, _settings.MinDelay);
            _waveIndesx++;

            TimerService.StartTimer(_waves[_waveIndesx].Duration, UpgradeWave, this, true);
            TimerService.StartTimer(_currentDelay, SpawnEnemy, this, true);

            SetWaveWeight();
        }

        private void SetWaveWeight()
        {
            _weight.Clear();
            _waves[_waveIndesx].Weight.ForEach(pair => _weight[pair.Key] = pair.Value);
        }

        private void SpawnEnemy()
        {
            if (_enemyFactory.ActiveCount >= _settings.SpawnLimit)
            {
                return;
            }

            int maxWeight = _weight.Sum(pair => pair.Value);
            int currentWeight = Constants.Zero;
            int randomWeight = Random.Range(Constants.Zero, maxWeight + Constants.One);

            foreach (KeyValuePair<CharacterType, int> pair in _weight)
            {
                currentWeight += pair.Value;

                if (currentWeight < randomWeight)
                {
                    continue;
                }

                EnemyComponents enemy = _enemyFactory.Create(pair.Key);
                SetTransform(enemy.transform);

                return;
            }

            throw new NotImplementedException();
        }

        private void SpawnGoldEnemy()
        {
            int spawnDelay = Random.Range(_settings.GoldEnemyMinSpawnDelay, _settings.GoldEnemyMaxSpawnDelay);

            EnemyComponents enemy = _enemyFactory.Create(CharacterType.GoldEnemy);
            SetTransform(enemy.transform);

            TimerService.StartTimer(spawnDelay, SpawnGoldEnemy, this, true);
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
