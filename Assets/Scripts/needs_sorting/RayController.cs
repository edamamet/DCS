using UnityEngine;
using DCS.Dialogue;
using DCS.Types;
using DCS.Gameplay;

public class RayController : MonoBehaviour {
    [SerializeField] GameSystems game;
    [SerializeField] Interactable interactable;
    [SerializeField] DialoguePanel panel;
    [SerializeField] Animator animator;
    [SerializeField] string beatId = "greet";

    void OnEnable() {
        interactable.InteractRequested += OnInteract;
    }

    void OnDisable() {
        interactable.InteractRequested -= OnInteract;
    }

    void OnInteract() {
        game.Input.DisablePlayerLayer();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        animator.SetBool("Talking", true);

        Beat beat = BeatRegistry.GetBeat(beatId);
        panel.Show(
            beat,
            game.Sarah.CanChoose(beat.Options[0]),
            game.Sarah.CanChoose(beat.Options[1]),
            game.Sarah.CanChoose(beat.Options[2]),
            option => Choose(beat, option)
        );
    }

    void Choose(Beat beat, Option option) {
        game.Input.EnablePlayerLayer();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        animator.SetBool("Talking", false);

        var entry = game.Choose(beat, option);
        panel.Hide();
        Debug.Log($"{entry.OptionId}: Ray {entry.RayBefore} → {entry.RayAfter}, stress {entry.StressBefore} → {entry.StressAfter}");
    }
}
