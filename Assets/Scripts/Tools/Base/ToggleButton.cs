using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Tools.Base
{
    public class ToggleButton : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Sprite _turnOnSprite;
        [SerializeField] private Sprite _turnOffSprite;
        [SerializeField] private Button _button;

        public event Action<bool> Clicked;

        public bool IsOn { get; private set; } = true;

        private void Awake()
        {
            _button.Subscribe(OnClick);
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.Unsubscribe(OnClick);
            }
        }

        private void OnClick()
        {
            IsOn = !IsOn;
            _icon.sprite = IsOn ? _turnOnSprite : _turnOffSprite;
            Clicked?.Invoke(IsOn);
        }
    }
}
