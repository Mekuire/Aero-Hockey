using UnityEngine.InputSystem;

namespace AeroHockey.Input
{
    public interface IInputManager
    {
        public IInputHandler CreateInputHandler(InputAction inputAction);
        public PlayerInputActions.MobileActions PlayerControls { get; }
    }
}
