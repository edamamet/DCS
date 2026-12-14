namespace DCS.Gameplay; // not sure if 'Gameplay' is the correct place for this

using UnityEngine;
using DCS.Input;
using DCS.Dialogue;
using DCS.Types;
using System;

[DefaultExecutionOrder(-1)]
public class GameSystems : MonoBehaviour {
    public GameInput  Input     { get; private set; }
    public RayState   Ray       { get; private set; }
    public SarahState Sarah     { get; private set; }
    public ChoiceLog  ChoiceLog { get; private set; }

    void Awake() {
        Input     = new();
        Ray       = new();
        Sarah     = new();
        ChoiceLog = new();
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

    public ChoiceLogEntry Choose(Beat beat, Option option) {
        if (!Sarah.CanChoose(option)) {
            throw new InvalidOperationException($"Option '{option.Id}' is locked: Sarah's stress is {Sarah.Stress}.");
        }
        var (rayBefore, rayAfter)       = Ray.Apply(option);
        var (stressBefore, stressAfter) = Sarah.Apply(option);

        return ChoiceLog.Add(new ChoiceLogEntry(
            beat.Id, option.Id,
            rayBefore, rayAfter,
            stressBefore, stressAfter,
            Time.timeSinceLevelLoad
        ));
    }
}
