using System;
using System.Collections.Generic;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.LevelUp;
using Assets.Scripts.Ui.Windows;
using Unity.VisualScripting;

namespace Assets.Scripts.Ui.Base
{
    public class UiFactory
    {
        private readonly Dictionary<Type, BaseWindow> _windows = new();
        private readonly Dictionary<Type, Func<BaseWindow>> _createMethods;
        private readonly UiCanvas _canvas;
        private readonly UIConfig _uIConfig;
        private readonly AbilityConfig[] _abilityConfigs;
        private readonly HeroLevel _heroLevel;
        private readonly PlayerData _playerData;
        private readonly LootCollector _lootCollector;
        private readonly IWalletService _walletService;

        public UiFactory(
            UIConfig uIConfig,
            AbilityConfig[] abilityConfigs,
            HeroLevel heroLevel,
            PlayerData playerData,
            LootCollector lootCollector,
            IWalletService walletService)
        {
            _uIConfig = uIConfig.ThrowIfNull();
            _abilityConfigs = abilityConfigs.ThrowIfNullOrEmpty();
            _canvas = _uIConfig.UiCanvas.Instantiate();
            _heroLevel = heroLevel.ThrowIfNull();
            _playerData = playerData.ThrowIfNull();
            _lootCollector = lootCollector.ThrowIfNull();
            _walletService = walletService.ThrowIfNull();

            _createMethods = new()
            {
                [typeof(DeathWindow)] = CreateDeathWindow,
                [typeof(FadeWindow)] = CreateFadeWindow,
                [typeof(FPSWindow)] = CreateFPSView,
                [typeof(MenuWindow)] = CreateMenuWindow,
                [typeof(LeaderboardWindow)] = CreateLeaderboardWindow,
                [typeof(PauseWindow)] = CreatePauseWindow,
                [typeof(GameWindow)] = CreateGameWindow,
                [typeof(ShopWindow)] = CreateShopWindow,
                [typeof(LevelUpWindow)] = CreateLevelUpWindow,
            };
        }

        public T Create<T>(bool isActive = true)
            where T : BaseWindow
        {
            Type windowType = typeof(T);

            if (_windows.TryGetValue(windowType, out BaseWindow window) == false)
            {
                window = _createMethods[windowType].Invoke();
                _windows.Add(windowType, window);
            }

            window.SetActive(isActive);

            return (T)window;
        }

        public bool IsActive<T>()
            where T : BaseWindow
        {
            return _windows.TryGetValue(typeof(T), out BaseWindow window) && window.IsActive();
        }

        private BaseWindow CreateFadeWindow()
        {
            return _uIConfig.FadeWindow.Instantiate(_canvas.FadeContainer, false);
        }

        private BaseWindow CreateDeathWindow()
        {
            return _uIConfig.DeathWindow.Instantiate(_canvas.DeathWindowPoint, false).Initialize();
        }

        private BaseWindow CreateFPSView()
        {
            return _uIConfig.FPSWindow.Instantiate(_canvas.Container, false);
        }

        private BaseWindow CreateMenuWindow()
        {
            return _uIConfig.MenuWindow.Instantiate(_canvas.Container, false);
        }

        private BaseWindow CreateShopWindow()
        {
            ShopWindow shopWindow = _uIConfig.ShopWindow
                .Instantiate(_canvas.Container, false)
                .Initialize(
                _abilityConfigs,
                _playerData,
                _walletService,
                _uIConfig.ShopOption,
                _uIConfig.StartAbilityOption);

            return shopWindow;
        }

        private BaseWindow CreateLeaderboardWindow()
        {
            return _uIConfig.Leaderboard.Instantiate(_canvas.Container, false);
        }

        private BaseWindow CreatePauseWindow()
        {
            return _uIConfig.PauseWindow.Instantiate(_canvas.Container, false);
        }

        private BaseWindow CreateGameWindow()
        {
            return _uIConfig.GameWindow.Instantiate(_canvas.Container, false).Initialize(_lootCollector, _heroLevel);
        }

        private BaseWindow CreateLevelUpWindow()
        {
            return _uIConfig.LevelUpWindow.Instantiate(_canvas.Container, false);
        }
    }
}