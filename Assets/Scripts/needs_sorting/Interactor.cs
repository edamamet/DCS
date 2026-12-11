using DCS.Gameplay;
using TMPro;
using UnityEngine;

public class Interactor : MonoBehaviour {
    [SerializeField] GameSystems game;
    [SerializeField] TMP_Text text; // this is TEMPORARY
        
    [SerializeField] float maxInteractDistance;
    [SerializeField] LayerMask layerMask;

    RaycastHit[] hitResults = new RaycastHit[8];

    Interactable currentTarget;

    void Update() {
        PollInteraction();
        if (currentTarget) {
            float distance = (currentTarget.transform.position - transform.position).magnitude;
            text.text = $"{currentTarget.name} ({distance})";
        } else {
            text.text = "";
        }
    }

    void OnEnable() {
        game.Input.InteractRequested += Interact;
    }

    void OnDisable() {
        game.Input.InteractRequested -= Interact;
    }

    void PollInteraction() {
        int hitCount = Physics.RaycastNonAlloc(
            transform.position,
            transform.forward,
            hitResults,
            maxInteractDistance,
            layerMask,
            QueryTriggerInteraction.Ignore
        );

        if (hitCount == 0) {
            currentTarget = null;
            return;
        }

        Interactable closest = null;
        float        closestDistance = float.MaxValue;
        for (int i = 0; i < hitCount; i++) {
            if (hitResults[i].distance >= closestDistance) {
                continue;
            }
            closestDistance = hitResults[i].distance;

            Interactable interactable = hitResults[i].transform.GetComponentInParent<Interactable>();
            closest = interactable;
        }
        currentTarget = closest;
    }

    void Interact() {
        if (currentTarget) {
            Debug.Log(currentTarget.name);
            currentTarget.Interact();
        }
    }
}
