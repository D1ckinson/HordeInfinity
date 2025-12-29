using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Ui.Windows
{
    public class FPSWindow : BaseWindow
    {
        private readonly FPSCalculator _fpsView = new();

        [SerializeField] private TMP_Text _quantityText;

        private void Update()
        {
            _quantityText.SetText(_fpsView.Calculate(Time.unscaledDeltaTime));
        }
    }
}
