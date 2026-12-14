using System.Collections;
using DCS.Dialogue;
using DCS.Gameplay;
using DCS.Types;
using TMPro;
using UnityEngine;

public class MirrorPhase : MonoBehaviour {
    [SerializeField] GameSystems game;
    [SerializeField] FirstPersonController player;
    [SerializeField] Transform raySeat;
    [SerializeField] GameObject rayNpc;
    [SerializeField] GameObject sarahNpc;
    [SerializeField] TMP_Text subtitle;

    [SerializeField] string triggerBeatId = "greet";
    [SerializeField] float startDelay = 2;
    [SerializeField] float secondsPerLine = 5;

    void Awake() {
        sarahNpc.SetActive(false);
        subtitle.text = "";
    }

    void OnEnable() {
        game.ChoiceLog.EntryAdded += OnEntryAdded;
    }

    void OnDisable() {
        game.ChoiceLog.EntryAdded -= OnEntryAdded;
    }

    void OnEntryAdded(ChoiceLogEntry entry) {
        if (entry.BeatId != triggerBeatId) {
            return;
        }
        game.ChoiceLog.EntryAdded -= OnEntryAdded;
        StartCoroutine(Play());
    }

    IEnumerator Play() {
        yield return new WaitForSeconds(startDelay);

        rayNpc.SetActive(false);
        sarahNpc.SetActive(true);
        player.Teleport(raySeat.position, raySeat.rotation);

        foreach (var entry in game.ChoiceLog.Entries) {
            Option option = BeatRegistry.GetOption(entry.OptionId);
            subtitle.text = option.SarahLine;
            yield return new WaitForSeconds(secondsPerLine);
        }

        subtitle.text = "";
    }
}
