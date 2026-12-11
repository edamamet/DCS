using UnityEngine;
using DCS.Gameplay;

public class SpawnTeleporter : MonoBehaviour {
    [SerializeField] Transform spawn;
    public Vector3    SpawnPosition {get; private set;}
    public Quaternion SpawnRotation {get; private set;}

    void Awake() {
        SpawnPosition = spawn.transform.position;
        SpawnRotation = spawn.transform.rotation;
    }
}
