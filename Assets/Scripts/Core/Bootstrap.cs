using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.BuffSystem.Base;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.CharactersLogic.Movement.DirectionSources;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Data.SettingsStructures;
using Assets.Scripts.EnemySpawnLogic;
using Assets.Scripts.InputActions;
using Assets.Scripts.LevelUpSystem;
using Assets.Scripts.LootSystem;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.StateMachineLogic.Base;
using Assets.Scripts.StateMachineLogic.States;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.Base;
using Assets.Scripts.Ui.LevelUp;
using Cinemachine;
using UnityEngine;
using YG;

namespace Assets.Scripts.Core
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private UIConfig _uIConfig;

        private void Awake()
        {
            PlayerData playerData = YG2.saves.Load();
            HeroLevel heroLevel = new(_gameConfig.CalculateExperienceForNextLevel);

            ITimeService timeService = new TimeService();
            IInputService inputService = new InputReader(_uIConfig.JoystickCanvas.Instantiate(), timeService);
            IWalletService walletService = new WalletService(playerData.Wallet);

            GameAreaSettings gameAreaSettings = _gameConfig.GameAreaSettings;
            HeroComponents hero = _gameConfig.HeroConfig
                .Prefab
                .Instantiate(gameAreaSettings.Center, Quaternion.identity)
                .GetComponentOrThrow<HeroComponents>()
                .Initialize(inputService, _gameConfig.HeroConfig, heroLevel, walletService);

            PresetCamera(hero);

            LootSpawner lootSpawner = new(_gameConfig.Loots, _gameConfig.LootSpawnSettings);
            EnemyRegistry enemyRegistry = new();

            EnemyFactory enemyFactory = new(_gameConfig.EnemiesConfigs,
                lootSpawner,
                hero.transform,
                _gameConfig.SocialConfig,
                enemyRegistry);

            BuffConfig[] buffConfigs = _gameConfig.BuffConfigs;
            AbilityConfig[] abilityConfigs = _gameConfig.AbilityConfigs;
            BuffData buffData = new(buffConfigs, hero);

            AbilityData abilityData = new(
                abilityConfigs,
                playerData.AbilityUnlockLevel,
                hero.Center,
                hero.Animator,
                playerData.BattleMetrics,
                hero.transform,
                timeService,
                enemyRegistry);

            Factory<Ability, AbilityType, AbilityData> abilityFactory = new(abilityData);
            Factory<Buff, BuffType, BuffData> buffFactory = new(buffData);

            AbilityUpgradeGenerator abilityGenerator = new(hero.AbilityContainer, playerData.AbilityUnlockLevel, abilityConfigs);
            BuffUpgradeGenerator buffGenerator = new(hero.BuffContainer, buffConfigs);

            Upgrader upgrader = new(hero.AbilityContainer, abilityFactory, hero.BuffContainer, buffFactory);
            IUpgradeGenerator upgradeGenerator = new PseudoRandomUpgradeGenerator(abilityGenerator, buffGenerator);

            UiFactory uiFactory = new(_uIConfig, abilityConfigs, heroLevel, playerData, hero.LootCollector, walletService);
            AdRewarder adRewarder = new(hero);

            LevelUpHandler levelUpHandler = new(
                heroLevel,
                uiFactory.Create<LevelUpWindow>(false),
                timeService,
                lootSpawner,
                hero.transform,
                upgrader,
                upgradeGenerator,
                _uIConfig.LevelUpButton);

            SpellBookSpawner bookSpawner = new(hero.transform, _gameConfig.Books, gameAreaSettings, _gameConfig.BooksSpawnerSettings);

            EnemySpawner enemySpawner = new(
                _gameConfig.Waves,
                _gameConfig.EnemySpawnerSettings,
                enemyFactory,
                _gameConfig.GameAreaSettings,
                hero.transform);

            StateMachine stateMachine = new();

            stateMachine
                .AddState(new MenuState(stateMachine, uiFactory, _gameConfig.MenuMusic.Instantiate(hero.transform)))
                .AddState(new GameState(
                    stateMachine,
                    hero,
                    enemySpawner,
                    abilityFactory,
                    uiFactory,
                    playerData,
                    inputService,
                    timeService,
                    levelUpHandler,
                    _gameConfig.BackgroundMusic,
                    bookSpawner,
                    adRewarder))
                .SetState<MenuState>();
        }

        private void PresetCamera(HeroComponents hero)
        {
            CinemachineVirtualCamera camera = _gameConfig.CameraPrefab.Instantiate();
            camera.Follow = hero.transform;
            camera.LookAt = hero.transform;

            new ScreenOrientationHandler(camera, _gameConfig.CameraOffsetSettings);
        }
    }
}
