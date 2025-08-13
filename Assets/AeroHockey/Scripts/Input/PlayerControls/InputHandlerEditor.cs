using AeroHockey.Bounds;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AeroHockey.Input
{
#if UNITY_EDITOR
    public class InputHandlerEditor : IInputHandler
    {
        private readonly Camera _camera;
        private readonly PlayerControls _playerControls;

        // Нижняя бита под управлением мыши 
        private Vector2 _secondPlayerStartPosition = new Vector2(0, -1);

        private Vector2? _secondPlayerTargetPosition;

        public bool Enabled { get; set; } = true;

        public InputHandlerEditor(PlayerControls playerControls, Camera camera)
        {
            _camera = camera;
            _playerControls = playerControls;
        }

        public void Initialize()
        {
            Debug.Log("Editor Input");
            _playerControls.EditorActions.MousePosition.performed += MouseMove_performed;
        }

        private void MouseMove_performed(InputAction.CallbackContext context)
        {
            _secondPlayerTargetPosition = GetWorldPosition(context.ReadValue<Vector2>());
        }

        public Vector2? GetTargetPosition(SquareBounds batBounds)
        {
            // 2й игрок не будет двигаться
            if (batBounds.IsInVericalBounds(_secondPlayerStartPosition) && Enabled)
            {
                return _secondPlayerTargetPosition;
            }

            return null;
        }

        private Vector2 GetWorldPosition(Vector2 screenPosition)
        {
            return _camera.ScreenToWorldPoint(screenPosition);
        }

        public void Dispose()
        {
            _playerControls.EditorActions.MousePosition.performed -= MouseMove_performed;
        }
    }
#endif
}
