using System;
using Assets.Scripts.CharactersLogic.Movement.Interfaces;

namespace Assets.Scripts.InputActions
{
    public interface IInputService : ITellDirection
    {
        public event Action BackPressed;
    }
}
