using Assets.Scripts.Data.Base;
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Assets.Scripts.Ui.Windows
{
    public class LeaderboardWindow : BaseWindow
    {
        [SerializeField] private TMP_Text _leadersText;

        [field: SerializeField] public Button ExitButton { get; private set; }

        [field: SerializeField] public LeaderboardYG Leaderboard { get; private set; }

        private void Awake()
        {
            _leadersText.SetText(UIText.Leaders);
            ExitButton.Subscribe(Disable);
        }

        private void OnDestroy()
        {
            ExitButton.Unsubscribe(Disable);
        }
    }
}