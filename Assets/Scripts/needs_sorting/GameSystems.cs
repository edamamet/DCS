namespace DCS.Gameplay; // not sure if 'Gameplay' is the correct place for this

using UnityEngine;
using DCS.Input;

[DefaultExecutionOrder(-1)]
public class GameSystems : MonoBehaviour {
    public GameInput Input { get; private set; }

    void Awake() {
        Input = new();
        Input.Initialize();
    }

    void OnEnable() {
        Input.EnableAllLayers();
    }

    void OnDisable() {
        Input.DisableAllLayers();
    }

    void OnDestroy() {
        Input.Destroy();
    }
}
