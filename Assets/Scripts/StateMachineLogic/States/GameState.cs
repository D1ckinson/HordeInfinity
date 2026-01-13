using System.Collections;
using Assets.Scripts.AbilitySystem.Base;
using Assets.Scripts.CharactersLogic.GeneralLogic;
using Assets.Scripts.CharactersLogic.HeroLogic;
using Assets.Scripts.Core;
using Assets.Scripts.Data.Base;
using Assets.Scripts.EnemySpawnLogic;
using Assets.Scripts.InputActions;
using Assets.Scripts.LevelUpSystem;
using Assets.Scripts.SpellBooks.Base;
using Assets.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using Assets.Scripts.Ui.Base;
using Assets.Scripts.Ui.Windows;
using UnityEngine;
using YG;

namespace Assets.Scripts.StateMachineLogic.States
{
    public class GameState : State
    {
        private const float ToggleMusicDuration = 5f;

        private readonly HeroComponents _hero;
        private readonly Factory<Ability, AbilityType, AbilityData> _abilityFactory;
        private readonly EnemySpawner _enemySpawner;
        private readonly UiFactory _uiFactory;
        private readonly string _resurrectRewardId = "resurrect";
        private readonly PlayerData _playerData;
        private readonly IInputService _inputService;
        private readonly ITimeService _timeService;
        private readonly LevelUpHandler _levelUpHandler;
        private readonly AudioSource _backgroundMusic;
        private readonly float _musicVolume;
        private readonly SpellBookSpawner _bookSpawner;
        private readonly AdRewarder _adRewarder;
        private readonly AdEnabler _adEnabler;

        public GameState(
            StateMachine stateMachine,
            HeroComponents heroComponents,
            EnemySpawner enemySpawner,
            Factory<Ability, AbilityType, AbilityData> abilityFactory,
            UiFactory uiFactory,
            PlayerData playerData,
            IInputService inputService,
            ITimeService timeService,
            LevelUpHandler levelUpHandler,
            AudioSource backgroundMusic,
            SpellBookSpawner bookSpawner,
            AdRewarder adRewarder)
            : base(stateMachine)
        {
            _hero = heroComponents.ThrowIfNull();
            _enemySpawner = enemySpawner.ThrowIfNull();
            _abilityFactory = abilityFactory.ThrowIfNull();
            _uiFactory = uiFactory.ThrowIfNull();
            _playerData = playerData.ThrowIfNull();
            _inputService = inputService.ThrowIfNull();
            _timeService = timeService.ThrowIfNull();
            _levelUpHandler = levelUpHandler.ThrowIfNull();
            _bookSpawner = bookSpawner.ThrowIfNull();
            _backgroundMusic = backgroundMusic.ThrowIfNull().Instantiate(_hero.transform);
            _musicVolume = _backgroundMusic.volume;
            _adRewarder = adRewarder.ThrowIfNull();

            AdBonusButton adBonusButton = _uiFactory.Create<GameWindow>(false).AdBonusButton;
            _adEnabler = new(_hero, adBonusButton);
        }

        ~GameState()
        {
            CoroutineService.StopAllCoroutines(this);
        }

        public override void Enter()
        {
            EnableGameUI();
            EnableGame();

            _inputService.BackPressed += Pause;

            CoroutineService.StopAllCoroutines(this);
            CoroutineService.StartCoroutine(TurnOnMusic(), this);
            TimerService.StartTimer(this);
        }

        public override void Exit()
        {
            DisableGameUI();
            DisableGame();

            float time = TimerService.GetElapsedTime(this);

            if (time > _playerData.ScoreRecord)
            {
                _playerData.ScoreRecord = time;
                YG2.SetLBTimeConvert(Constants.LeaderboardName, _playerData.ScoreRecord);
            }

            _inputService.BackPressed -= Pause;
            TimerService.StopTimer(this);
            _enemySpawner.Reset();
            _bookSpawner.Stop();

            YG2.saves.Save(_playerData);
        }

        private void ShowAd()
        {
            if (_playerData.IsAdOn)
            {
                YG2.InterstitialAdvShow();
            }
        }

        private void EnableGame()
        {
            _hero.AbilityContainer.Add(_abilityFactory.Create(_playerData.StartAbility));
            _hero.AbilityContainer.Run();
            _hero.Health.Died += ShowDeathWindow;
            _hero.LootCollector.Run();
            _hero.Mover.Run();
            _hero.Rotator.Run();
            _enemySpawner.Run();
            _bookSpawner.Run();
            _levelUpHandler.Run();

            _adEnabler.ResetDelay();
            _adEnabler.Run();
        }

        private void EnableGameUI()
        {
            PauseWindow pauseWindow = _uiFactory.Create<PauseWindow>(false);
            pauseWindow.ExitButton.Subscribe(OnExit);
            pauseWindow.ContinueButton.Subscribe(Continue);

            DeathWindow deathWindow = _uiFactory.Create<DeathWindow>(false);
            deathWindow.BackToMenuButton.Subscribe(OnExit);
            deathWindow.ContinueForAddButton.Subscribe(ShowAdd);

            GameWindow gameWindow = _uiFactory.Create<GameWindow>();
            gameWindow.PauseButton.Subscribe(Pause);
            gameWindow.AdBonusButton.Button.Subscribe(_adRewarder.Heal);
        }

        private void DisableGame()
        {
            _hero.Health.Died -= ShowDeathWindow;
            _hero.AbilityContainer.RemoveAll();
            _hero.BuffContainer.Reset();
            _hero.LootCollector.TransferGold();
            _hero.Health.ResetValues();
            _hero.Mover.Stop();
            _hero.Rotator.Stop();
            _hero.BuffView.Clear();
            _hero.SetDefaultPosition();
            _levelUpHandler.Stop();
        }

        private void DisableGameUI()
        {
            DeathWindow deathWindow = _uiFactory.Create<DeathWindow>(false);
            deathWindow.BackToMenuButton.Unsubscribe(OnExit);
            deathWindow.ContinueForAddButton.Unsubscribe(ShowAdd);
            deathWindow.ContinueForAddButton.interactable = true;

            PauseWindow pauseWindow = _uiFactory.Create<PauseWindow>(false);
            pauseWindow.ExitButton.Unsubscribe(OnExit);
            pauseWindow.ContinueButton.Unsubscribe(_timeService.Continue);

            GameWindow gameWindow = _uiFactory.Create<GameWindow>(false);
            gameWindow.PauseButton.Subscribe(Pause);
            gameWindow.AdBonusButton.Button.Unsubscribe(_adRewarder.Heal);
        }

        private void OnExit()
        {
            _hero.HeroLevel.Reset();
            _hero.LootCollector.Reset();

            _timeService.Continue();

            CoroutineService.StopAllCoroutines(this);
            CoroutineService.StartCoroutine(TurnOffMusic(), this);
            ShowAd();

            _uiFactory.Create<FadeWindow>().Show(SetState<MenuState>);
        }

        private void Pause()
        {
            ShowAd();

            if (_uiFactory.IsActive<DeathWindow>())
            {
                return;
            }

            _timeService.Pause();
            _uiFactory.Create<PauseWindow>();
        }

        private void Continue()
        {
            if (_levelUpHandler.IsOffering == false)
            {
                _timeService.Continue();
            }
        }

        private void ShowDeathWindow(Health health)
        {
            _hero.LootCollector.Stop();
            _hero.Mover.Stop();
            _hero.Rotator.Stop();
            _hero.AbilityContainer.Stop();

            _enemySpawner.Pause();
            _bookSpawner.Pause();
            TimerService.PauseTimer(this);

            DeathWindow deathWindow = _uiFactory.Create<DeathWindow>();
            deathWindow.CoinsQuantity.SetText(_hero.LootCollector.CollectedGold.ToString(StringFormat.WholeNumber));
            deathWindow.MinutesQuantity.SetText(TimerService.GetElapsedTime(this).ToMinutesString());

            _adEnabler.Stop();
        }

        private void ShowAdd()
        {
            YG2.RewardedAdvShow(_resurrectRewardId, Resurrect);
        }

        private void Resurrect()
        {
            _hero.LootCollector.Run();
            _hero.Mover.Run();
            _hero.Rotator.Run();
            _hero.AbilityContainer.Run();
            _hero.Health.ResetValues();

            _enemySpawner.Continue();
            _bookSpawner.Continue();
            TimerService.ResumeTimer(this);

            _uiFactory.Create<DeathWindow>(false).ContinueForAddButton.interactable = false;
            _adEnabler.Run();
        }

        private IEnumerator TurnOnMusic()
        {
            float elapsed = Constants.Zero;
            _backgroundMusic.volume = Constants.Zero;
            _backgroundMusic.Play();

            while (elapsed < ToggleMusicDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = elapsed / ToggleMusicDuration;
                _backgroundMusic.volume = Mathf.Lerp(Constants.Zero, _musicVolume, progress);

                yield return null;
            }

            _backgroundMusic.volume = _musicVolume;
        }

        private IEnumerator TurnOffMusic()
        {
            float elapsed = Constants.Zero;
            float musicVolume = _backgroundMusic.volume;

            while (elapsed < ToggleMusicDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = elapsed / ToggleMusicDuration;
                _backgroundMusic.volume = Mathf.Lerp(musicVolume, Constants.Zero, progress);

                yield return null;
            }

            _backgroundMusic.volume = Constants.Zero;
            _backgroundMusic.Stop();
        }
    }
}
