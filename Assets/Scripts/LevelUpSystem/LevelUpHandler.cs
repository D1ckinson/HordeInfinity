using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.LootSystem;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.LevelUp;
using UnityEngine;
using YG;

namespace Assets.Scripts.LevelUpSystem
{
    public class LevelUpHandler
    {
        private const int SuggestedUpgradesCount = 3;
        private const string RefreshId = "RefreshId";
        private const string UpgradeAllId = "UpgradeAllId";

        private readonly HeroLevel _heroLevel;
        private readonly LevelUpWindow _levelUpWindow;
        private readonly ITimeService _timeService;
        private readonly LootSpawner _lootSpawner;
        private readonly Transform _hero;
        private readonly Upgrader _upgrader;
        private readonly IUpgradeGenerator _upgradeGenerator;
        private readonly LevelUpButton[] _levelUpButtons;

        public LevelUpHandler(
            HeroLevel heroLevel,
            LevelUpWindow levelUpWindow,
            ITimeService timeService,
            LootSpawner lootSpawner,
            Transform hero,
            Upgrader upgrader,
            IUpgradeGenerator upgradeGenerator,
            LevelUpButton buttonPrefab)
        {
            _heroLevel = heroLevel.ThrowIfNull();
            _levelUpWindow = levelUpWindow.ThrowIfNull();
            _timeService = timeService.ThrowIfNull();
            _lootSpawner = lootSpawner.ThrowIfNull();
            _hero = hero.ThrowIfNull();
            _upgrader = upgrader.ThrowIfNull();
            _upgradeGenerator = upgradeGenerator.ThrowIfNull();

            _levelUpButtons = FillWindow(buttonPrefab);
            _levelUpWindow.RerollButton.Subscribe(() => YG2.RewardedAdvShow(RefreshId, Refresh));
            _levelUpWindow.ClaimAllButton.Subscribe(() => YG2.RewardedAdvShow(UpgradeAllId, UpgradeAll));
        }

        ~LevelUpHandler()
        {
            if (_heroLevel.IsNotNull())
            {
                _heroLevel.LevelChanged -= GenerateUpgrades;
            }

            if (_levelUpWindow.IsNotNull())
            {
                _levelUpWindow.RerollButton.UnsubscribeAll();
                _levelUpWindow.ClaimAllButton.UnsubscribeAll();
            }

            foreach (LevelUpButton button in _levelUpButtons)
            {
                if (button.IsNotNull())
                {
                    button.Button.UnsubscribeAll();
                }
            }
        }

        public bool IsOffering => _levelUpWindow.IsActive();

        public void Run()
        {
            _heroLevel.LevelChanged += GenerateUpgrades;
        }

        public void Stop()
        {
            _levelUpWindow.SetActive(false);
            _upgradeGenerator.Reset();

            _heroLevel.LevelChanged -= GenerateUpgrades;
        }

        private LevelUpButton[] FillWindow(LevelUpButton buttonPrefab)
        {
            LevelUpButton[] buttons = new LevelUpButton[]
            {
                buttonPrefab.Instantiate(_levelUpWindow.Content, false),
                buttonPrefab.Instantiate(_levelUpWindow.Content, false),
                buttonPrefab.Instantiate(_levelUpWindow.Content, false),
            };

            foreach (LevelUpButton button in buttons)
            {
                button.SetActive(false);
                button.Button.Subscribe(() => UpgradeAbility(button.AbilityType));
            }

            return buttons;
        }

        private void GenerateUpgrades(int level)
        {
            if (IsOffering || level == Constants.One)
            {
                return;
            }

            List<UpgradeOption> upgradeOptions = _upgradeGenerator.Generate(SuggestedUpgradesCount);

            if (upgradeOptions.Count == Constants.Zero)
            {
                _lootSpawner.Spawn(LootType.Coin, _hero.position, level);
                _heroLevel.DecreaseLevelUpsCount();

                return;
            }

            _timeService.Pause();
            ActivateWindow(upgradeOptions.Count);
            FillOptions(upgradeOptions);
        }

        private void ActivateWindow(int upgradesCount)
        {
            bool canReroll = upgradesCount < SuggestedUpgradesCount == false;
            bool canClaimAll = upgradesCount == Constants.One == false;

            _levelUpWindow.SetActive(true);
            _levelUpWindow.RerollButton.SetActive(canReroll);
            _levelUpWindow.ClaimAllButton.SetActive(canClaimAll);
            _levelUpButtons.ForEach(button => button.SetActive(false));
        }

        private void Refresh()
        {
            _levelUpWindow.RerollButton.SetActive(false);

            List<UpgradeOption> upgradeOptions = _upgradeGenerator.Generate(SuggestedUpgradesCount);
            FillOptions(upgradeOptions);
        }

        private void FillOptions(List<UpgradeOption> upgradeOptions)
        {
            for (int i = Constants.Zero; i < upgradeOptions.Count; i++)
            {
                LevelUpButton button = _levelUpButtons[i];
                button.SetDescription(upgradeOptions[i]);
                button.SetActive(true);
            }
        }

        private void UpgradeAll()
        {
            IEnumerable<LevelUpButton> activeButtons = _levelUpButtons.Where(button => button.IsActive());

            foreach (LevelUpButton button in activeButtons)
            {
                _upgrader.Upgrade(button.AbilityType);
            }

            _heroLevel.DecreaseLevelUpsCount();
            Continue();
        }

        private void UpgradeAbility(Enum abilityType)
        {
            _upgrader.Upgrade(abilityType);
            _heroLevel.DecreaseLevelUpsCount();
            Continue();
        }

        private void Continue()
        {
            if (_heroLevel.LevelUpsCount > Constants.Zero)
            {
                GenerateUpgrades(_heroLevel.Level - _heroLevel.LevelUpsCount);
            }
            else
            {
                _timeService.Continue();
                _levelUpWindow.SetActive(false);
            }
        }
    }
}
