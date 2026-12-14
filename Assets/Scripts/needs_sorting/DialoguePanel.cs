using System;
using System.Collections.Generic;
using DCS.Types;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialoguePanel : MonoBehaviour {
    [SerializeField] TMP_Text  lineText;
    [SerializeField] Button    button1;
    [SerializeField] Button    button2;
    [SerializeField] Button    button3;

    public bool IsOpen => gameObject.activeSelf;
    
    void Awake() {
        Hide();
    }

    public void Show (Beat beat, bool canChoose1, bool canChoose2, bool canChoose3, Action<Option> onChosen) {
        button1.onClick.RemoveAllListeners();
        button2.onClick.RemoveAllListeners();
        button3.onClick.RemoveAllListeners();

        lineText.text = beat.RayOpeningLine;

        button1.GetComponentInChildren<TMP_Text>().text = beat.Options[0].SarahLine;
        button1.interactable = canChoose1;
        button1.onClick.AddListener(() => onChosen(beat.Options[0]));

        button2.GetComponentInChildren<TMP_Text>().text = beat.Options[1].SarahLine;
        button2.interactable = canChoose2;
        button2.onClick.AddListener(() => onChosen(beat.Options[1]));

        button3.GetComponentInChildren<TMP_Text>().text = beat.Options[2].SarahLine;
        button3.interactable = canChoose3;
        button3.onClick.AddListener(() => onChosen(beat.Options[2]));

        gameObject.SetActive(true);
    }

    public void Hide () {
        gameObject.SetActive(false);
    }
}
