using Assets.Scripts.Ui.Base;
using Assets.Scripts.Ui.LevelUp;
using Assets.Scripts.Ui.Windows;
using UnityEngine;

namespace Assets.Scripts.Data.Base
{
    [CreateAssetMenu(menuName = "Game/UIConfig")]
    public class UIConfig : ScriptableObject
    {
        public DeathWindow DeathWindow;
        public UiCanvas UiCanvas;
        public BaseWindow FadeWindow;
        public FPSWindow FPSWindow;
        public MenuWindow MenuWindow;
        public ShopOption ShopOption;
        public LeaderboardWindow Leaderboard;
        public PauseWindow PauseWindow;
        public GameWindow GameWindow;
        public ShopWindow ShopWindow;
        public StartAbilityOption StartAbilityOption;
        public Canvas JoystickCanvas;
        public LevelUpButton LevelUpButton;
        public LevelUpWindow LevelUpWindow;
    }
}
