using Assets.Scripts.Data.SettingsStructures;
using Assets.Scripts.Tools.Base;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Core
{
    public class ScreenOrientationHandler
    {
        private readonly CinemachineTransposer _transposer;
        private readonly CameraOffsetSettings _offsetSettings;

        private float _aspect;
        private Tween _tween;

        public ScreenOrientationHandler(CinemachineVirtualCamera virtualCamera, CameraOffsetSettings offsetSettings)
        {
            _offsetSettings = offsetSettings;
            _transposer = virtualCamera
                .ThrowIfNull()
                .GetCinemachineComponent<CinemachineTransposer>();

            _aspect = (float)Screen.width / Screen.height;
            _transposer.m_FollowOffset = GetOffset();
            UpdateService.RegisterUpdate(TrackOrientation);
        }

        ~ScreenOrientationHandler()
        {
            UpdateService.UnregisterUpdate(TrackOrientation);
            _tween?.Kill();
        }

        private void TrackOrientation()
        {
            float aspect = (float)Screen.width / Screen.height;

            if (_aspect.Approximately(aspect))
            {
                return;
            }

            _aspect = aspect;
            SetOffset(GetOffset());
        }

        private void SetOffset(Vector3 offset)
        {
            _tween?.Kill();

            _tween = DOTween.To(
                () => _transposer.m_FollowOffset,
                value => _transposer.m_FollowOffset = value,
                offset, _offsetSettings.TransitionDuration);
        }

        private Vector3 GetOffset()
        {
            bool isPortrait = _aspect > Constants.One;

            return isPortrait switch
            {
                true => _offsetSettings.Horizontal,
                false => _offsetSettings.Vertical
            };
        }
    }
}
