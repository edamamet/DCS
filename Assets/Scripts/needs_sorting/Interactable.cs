using System;
using UnityEngine;

public class Interactable : MonoBehaviour {
    public event Action InteractRequested = delegate {};
    public void Interact() {
        InteractRequested();
    }
}
