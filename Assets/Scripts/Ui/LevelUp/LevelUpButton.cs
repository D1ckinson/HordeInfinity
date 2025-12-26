using Assets.Scripts.Data.Base;
using Assets.Scripts.LevelUpSystem;
using Assets.Scripts.Tools.Base;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Ui.LevelUp
{
    public class LevelUpButton : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text[] _stats;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _levelNumber;

        [field: SerializeField] public Button Button { get; private set; }

        public Enum AbilityType { get; private set; }

        private void Awake()
        {
            _levelText.SetText(UIText.LevelCut);
        }

        public void SetDescription(UpgradeOption upgradeOption)
        {
            _name.text = upgradeOption.Name;
            AbilityType = upgradeOption.Type;
            _icon.sprite = upgradeOption.Icon;
            _levelNumber.SetText(upgradeOption.NextLevel);

            foreach (TMP_Text text in _stats)
            {
                text.SetActive(false);
                text.text = string.Empty;
            }

            List<string> stats = upgradeOption.Stats;

            for (int i = Constants.Zero; i < stats.Count; i++)
            {
                TMP_Text text = _stats[i];

                text.SetText(stats[i]);
                text.SetActive(true);
            }
        }
    }
}
