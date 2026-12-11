using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeToQuit : MonoBehaviour {
    void Update() {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
