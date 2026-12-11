namespace DCS.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : InputActions.IPlayerActions {
    public Vector2 Move;
    public event Action InteractRequested = delegate {};

    Vector2 look;

    InputActions input;

    public void Initialize() {
        input = new();
        input.Player.AddCallbacks(this);
    }

    public void EnableAllLayers() {
        input.Enable();
    }

    public void DisableAllLayers() {
        input.Disable();
    }

    public void EnablePlayerLayer() {
        input.Player.Enable();
    }

    public void DisablePlayerLayer() {
        input.Player.Disable();
    }

    public void Destroy() {
        input.Dispose();
    }

    public void OnMove(InputAction.CallbackContext context) {
        Move = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context) { 
        look += context.ReadValue<Vector2>();
    }

    public Vector2 GetAndConsumeLook() {
        Vector2 val = look;
        look = Vector2.zero;
        return val;
    }

    public void OnInteract(InputAction.CallbackContext context) { 
        if (context.performed) {
            InteractRequested();
        }
    }
}
