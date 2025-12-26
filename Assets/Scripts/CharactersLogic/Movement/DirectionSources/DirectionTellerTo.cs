using System;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.Movement.DirectionSources
{
    public class DirectionTellerTo : ITellDirection
    {
        private const float CalculateDelay = 0.15f;

        private readonly Transform _owner;
        private readonly Transform _target;

        private Vector3 _moveDirection;

        public DirectionTellerTo(Transform owner, Transform target)
        {
            _owner = owner.ThrowIfNull();
            _target = target.ThrowIfNull();
        }

        ~DirectionTellerTo()
        {
            TimerService.StopAllTimersForOwner(this);
        }

        public event Action<Vector3> DirectionChanged;

        public void Enable()
        {
            TimerService.StartTimer(CalculateDelay, CalculateDirection, this, true);
        }

        public void Disable()
        {
            TimerService.StopTimer(this, CalculateDirection);

            _moveDirection = Vector3.zero;
            DirectionChanged?.Invoke(_moveDirection);
        }

        private void CalculateDirection()
        {
            if (_owner.IsActive() == false || _target.IsNull() || _target.IsActive() == false)
            {
                Disable();

                return;
            }

            Vector3 moveDirection = (_target.position - _owner.position).normalized;

            if (_moveDirection.Compare(moveDirection, Constants.CompareAccuracy))
            {
                return;
            }

            _moveDirection = moveDirection;
            DirectionChanged?.Invoke(_moveDirection);
        }
    }
}
