using System;

namespace Assets.Scripts.Core
{
    public interface ITimeService
    {
        public event Action TimeChanged;

        public event Action<bool> TimeChanging;

        public float TimeScale { get; }

        public void Pause();

        public void Continue();
    }
}