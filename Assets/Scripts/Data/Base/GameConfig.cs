using System;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.Movement.Configs;
using Assets.Scripts.Data.SettingsStructures;
using Assets.Scripts.EnemySpawnLogic;
using Assets.Scripts.LootSystem;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.Tools.Base;
using Cinemachine;
using UnityEngine;

namespace Assets.Scripts.Data.Base
{
    [CreateAssetMenu(menuName = "Game/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Level Formula Settings")]
        [SerializeField][Min(1)] private int _fixedExperience = 100;
        [SerializeField][Min(1)] private int _experienceCoefficient = 50;
        [SerializeField][Min(1)] private float _degree = 1.3f;

        [field: Header("Characters Configs")]
        [field: SerializeField] public CharacterConfig[] EnemiesConfigs { get; private set; }

        [field: SerializeField] public CharacterConfig HeroConfig { get; private set; }

        [field: Header("Loot Settings")]
        [field: SerializeField] public Loot[] Loots { get; private set; }

        [field: SerializeField] public LootSpawnSettings LootSpawnSettings { get; private set; }

        [field: Header("Enemy Spawn Settings")]
        [field: SerializeField] public EnemySpawnerSettings EnemySpawnerSettings { get; private set; }

        [field: SerializeField] public SpawnTypeByTime[] SpawnTypeByTimes { get; private set; }

        [field: SerializeField] public Wave[] Waves { get; private set; }

        [field: SerializeField] public SocialDirectionTellerConfig SocialConfig { get; private set; }

        [field: Header("Book Spawn Settings")]
        [field: SerializeField] public BooksSpawnerSettings BooksSpawnerSettings { get; private set; }

        [field: SerializeField] public SpellBook[] Books { get; private set; }

        [field: Header("Game Area Settings")]
        [field: SerializeField] public GameAreaSettings GameAreaSettings { get; private set; }

        [field: Header("Abilities")]
        [field: SerializeField] public AbilityConfig[] AbilityConfigs { get; private set; }

        [field: SerializeField] public BuffConfig[] BuffConfigs { get; private set; }

        [field: Header("Music")]
        [field: SerializeField] public AudioSource BackgroundMusic { get; private set; }

        [field: SerializeField] public AudioSource MenuMusic { get; private set; }

        [field: Header("Camera Settings")]
        [field: SerializeField] public CameraOffsetSettings CameraOffsetSettings { get; private set; }

        [field: SerializeField] public CinemachineVirtualCamera CameraPrefab { get; private set; }

        public int CalculateExperienceForNextLevel(int current)
        {
            current.ThrowIfZeroOrLess();

            return (int)((_fixedExperience * current) + (_experienceCoefficient * MathF.Pow(current, _degree)));
        }
    }
}
