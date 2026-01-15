using System;
using Assets.Scripts.CharactersLogic.Movement.Configs;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Scripts.CharactersLogic.Movement.DirectionSources
{
    public class SocialDirectionTeller : ITellDirection
    {
        private readonly Transform _owner;
        private readonly Transform _target;
        private readonly SocialDirectionTellerConfig _config;
        private readonly Collider _collider;
        private readonly LayerMask _layer;
        private readonly Collider[] _neighbors;

        private Vector3 _direction;

        public SocialDirectionTeller(
            Transform owner,
            Transform target,
            SocialDirectionTellerConfig config,
            Collider collider,
            LayerMask layer)
        {
            _owner = owner.ThrowIfNull();
            _target = target.ThrowIfNull();
            _config = config.ThrowIfNull();
            _collider = collider.ThrowIfNull();
            _layer = layer;

            _neighbors = new Collider[_config.NeighborCount + Constants.One];
        }

        ~SocialDirectionTeller()
        {
            TimerService.StopTimer(this, UpdateDirection);
        }

        public event Action<Vector3> DirectionChanged;

        public void Enable()
        {
            TimerService.StartTimer(_config.Delay, UpdateDirection, this, true);
        }

        public void Disable()
        {
            TimerService.StopTimer(this, UpdateDirection);

            _direction = Vector3.zero;
            DirectionChanged?.Invoke(_direction);
        }

        private void UpdateDirection()
        {
            Vector3 direction = _target.position - _owner.position;
            float sqrDistance = direction.sqrMagnitude;

            if (sqrDistance > _config.StopDistance)
            {
                Vector3 socialForce = Vector3.zero;
                int count = Physics.OverlapSphereNonAlloc(_owner.position, _config.NeighborDistance, _neighbors, _layer);

                if (count > Constants.One)
                {
                    socialForce = CalculateSocialForce(count, sqrDistance);
                }

                _direction = (direction + socialForce).normalized;
            }
            else
            {
                _direction = Vector3.zero;
            }

            DirectionChanged?.Invoke(_direction);
        }

        private Vector3 CalculateSocialForce(int count, float sqrDistance)
        {
            float forceScale = CalculateSocialScale(sqrDistance);
            Vector3 result = Vector3.zero;

            if (forceScale < _config.MinForceScale)
            {
                return result;
            }

            Vector3 averagePosition = Vector3.zero;
            Vector3 alignmentForce = Vector3.zero;
            Vector3 separationForce = Vector3.zero;

            for (int i = Constants.Zero; i < count; i++)
            {
                Collider collider = _neighbors[i];
                averagePosition += collider.transform.position;
                alignmentForce += collider.transform.forward;

                if (collider == _collider)
                {
                    continue;
                }

                Vector3 direction = collider.transform.position - _owner.position;
                float distance = direction.magnitude;

                if (distance > Constants.Zero)
                {
                    separationForce += -direction.normalized / distance * _config.SeparationWeight;
                }
            }

            averagePosition /= count;
            averagePosition = (averagePosition - _owner.position).normalized * _config.CohesionWeight;
            alignmentForce = alignmentForce.normalized * _config.AlignmentWeight;

            return (averagePosition + alignmentForce + separationForce) * forceScale;
        }

        private float CalculateSocialScale(float sqrDistanceToTarget)
        {
            float stopDistanceSquared = _config.StopDistance * _config.StopDistance;
            float neighborDistanceSquared = _config.NeighborDistance * _config.NeighborDistance;
            float denominator = neighborDistanceSquared - stopDistanceSquared;

            if (denominator <= Mathf.Epsilon)
            {
                return sqrDistanceToTarget > stopDistanceSquared ? Constants.One : Constants.Zero;
            }

            float normalizedDistance = (sqrDistanceToTarget - stopDistanceSquared) / denominator;

            return Mathf.Clamp01(normalizedDistance);
        }
    }
}
