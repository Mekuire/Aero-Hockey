using UnityEngine.InputSystem;

namespace AeroHockey.Input
{
    public class PlayerControls
    {
        public PlayerInputActions InputControls { get; private set; }
        public PlayerInputActions.MobileActions PlayerActions { get; private set; }

#if UNITY_EDITOR
        public PlayerInputActions.EditorActions EditorActions { get; private set; }
#endif

        public PlayerControls()
        {
            InputControls = new PlayerInputActions();

            PlayerActions = InputControls.Mobile;

#if UNITY_EDITOR
            EditorActions = InputControls.Editor;
#endif
        }

        public void Initialize()
        {
            InputControls.Enable();
        }

        public void Dispose()
        {
            InputControls.Disable();
        }

        /// <summary>
        /// Відключення певної дії
        /// </summary>
        /// <param name="action"></param>
        public void DisableAction(InputAction action)
        {
            action.Disable();
        }

        /// <summary>
        /// Включення певної дії
        /// </summary>
        /// <param name="action"></param>
        public void EnableAction(InputAction action)
        {
            action.Enable();
        }
    }
}
