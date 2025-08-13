using AeroHockey.Bounds;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace AeroHockey.Input
{
    /// <summary>
    /// —читывает и выдает положение пальца на экране
    /// </summary>
    public class InputHandlerMobile : IInputHandler
    {
        private readonly Camera _camera;
        private readonly PlayerControls _playerControls;

        private Vector2? _firstTouchStartPosition;
        private Vector2? _secondTouchStartPosition;

        private Vector2? _firstPlayerTargetPosition;
        private Vector2? _secondPlayerTargetPosition;

        public bool Enabled { get; set; } = true;

        public InputHandlerMobile(PlayerControls playerControls, Camera camera)
        {
            _camera = camera;
            _playerControls = playerControls;
        }

        public void Initialize()
        {
            _playerControls.PlayerActions.TouchOne.performed += TouchOne_performed;
            _playerControls.PlayerActions.TouchTwo.performed += TouchTwo_performed;
        }

        private void TouchOne_started(Vector2 position)
        {
            Debug.Log("First touch started");
            _firstTouchStartPosition = GetWorldPosition(position);
        }

        private void TouchTwo_started(Vector2 position)
        {
            Debug.Log("Second touch started");
            _secondTouchStartPosition = GetWorldPosition(position);
        }

        private void TouchOne_performed(InputAction.CallbackContext context)
        {
            void OnTouchStarted(TouchState touchState)
            {
                TouchOne_started(touchState.position);
                _firstPlayerTargetPosition = GetWorldPosition(touchState.position);
            }

            void OnTouchPerformed(TouchState touchState) =>
            _firstPlayerTargetPosition = GetWorldPosition(touchState.position);

            void OnTouchCanceled() => TouchOne_canceled();

            HandleTouch(OnTouchStarted, OnTouchPerformed, OnTouchCanceled, context);
        }

        private void TouchTwo_performed(InputAction.CallbackContext context)
        {
            HandleTouch(OnTouchStarted, OnTouchPerformed, OnTouchCanceled, context);

            void OnTouchStarted(TouchState touchState)
            {
                TouchTwo_started(touchState.position);
                _secondPlayerTargetPosition = GetWorldPosition(touchState.position);
            }

            void OnTouchPerformed(TouchState touchState) =>
            _secondPlayerTargetPosition = GetWorldPosition(touchState.position);

            void OnTouchCanceled() => TouchTwo_canceled();
        }

        private void HandleTouch(Action<TouchState> OnTouchStarted, Action<TouchState> OnTouchPerformed, Action OnTouchCanceled, InputAction.CallbackContext context)
        {
            TouchState touchState = GetTouchState(context);

            if (touchState.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                OnTouchStarted?.Invoke(touchState);
            }

            if (touchState.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                OnTouchPerformed?.Invoke(touchState);
            }

            if (touchState.phase == UnityEngine.InputSystem.TouchPhase.Ended)
            {
                OnTouchCanceled?.Invoke();
            }
        }

        private void TouchOne_canceled()
        {
            Debug.Log("First touch canceled");

            _firstTouchStartPosition = null;
            _firstPlayerTargetPosition = null;
        }

        private void TouchTwo_canceled()
        {
            Debug.Log("Second touch canceled");

            _secondTouchStartPosition = null;
            _secondPlayerTargetPosition = null;
        }

        public Vector2? GetTargetPosition(SquareBounds batBounds)
        {
            if (Enabled && _firstTouchStartPosition.HasValue && batBounds.IsInVericalBounds(_firstTouchStartPosition.Value))
            {
                //Debug.Log("1");
                return _firstPlayerTargetPosition;
            }

            if (Enabled && _secondTouchStartPosition.HasValue && batBounds.IsInVericalBounds(_secondTouchStartPosition.Value))
            {
                //Debug.Log("2");
                return _secondPlayerTargetPosition;
            }

            //Debug.Log("null"); 
            return null;
        }

        private TouchState GetTouchState(InputAction.CallbackContext context)
        {
            return context.ReadValue<TouchState>();
        }

        private Vector2 GetWorldPosition(Vector2 screenPosition)
        {
            return _camera.ScreenToWorldPoint(screenPosition);
        }

        public void Dispose()
        {
            _playerControls.PlayerActions.TouchOne.performed -= TouchOne_performed;
            _playerControls.PlayerActions.TouchTwo.performed -= TouchTwo_performed;
        }
    }
}
