using UnityEngine;
using DCS.Gameplay;

public class SpawnTeleporter : MonoBehaviour {
    [SerializeField] Transform spawn;

    void Start() {
        transform.position = spawn.position;
        transform.rotation = spawn.rotation;
    }
}
