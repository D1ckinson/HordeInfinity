using Assets.Code.Ui.Windows;
using Assets.Scripts.Data.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Code.Ui.LevelUp
{
    public class LevelUpWindow : BaseWindow
    {
        [SerializeField] private TMP_Text _tipText;
        [SerializeField] private TMP_Text _rerollButtonText;
        [SerializeField] private TMP_Text _claimAllButtonText;

        [field: SerializeField] public Transform Content { get; private set; }
        [field: SerializeField] public Button RerollButton { get; private set; }
        [field: SerializeField] public Button ClaimAllButton { get; private set; }

        private void Awake()
        {
            _tipText.SetText(UIText.ChoseAbility);
            _rerollButtonText.SetText(UIText.Reroll);
            _claimAllButtonText.SetText(UIText.TakeAll);
        }
    }
}
