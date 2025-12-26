using Assets.Scripts.CharactersLogic.Movement.Interfaces;
using System;

namespace Assets.Scripts.InputActions
{
    public interface IInputService : ITellDirection
    {
        public event Action BackPressed;
    }
}
