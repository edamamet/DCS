using UnityEngine;
using DCS.Gameplay;

public class FirstPersonController : MonoBehaviour {
    [SerializeField] GameSystems game;
    [SerializeField] CharacterController characterController;
    [SerializeField] SpawnTeleporter spawn;

    [SerializeField] float moveSpeed;
    [SerializeField] float mouseSensitivity;

    [SerializeField] Transform head;

    Vector2 cameraRotation;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (spawn) {
            Teleport(spawn.SpawnPosition, spawn.SpawnRotation);
        }
    }

    public void Teleport(Vector3 position, Quaternion rotation) {
        // CharacterController overwrites direct position changes while enabled
        characterController.enabled = false;
        transform.position = position;
        characterController.enabled = true;

        cameraRotation = new(0, rotation.eulerAngles.y);
    }

    void Update() {
        Vector2 look = game.Input.GetAndConsumeLook();
        look *= mouseSensitivity;
        cameraRotation += new Vector2(-look.y, look.x);
        cameraRotation.x = Mathf.Clamp(cameraRotation.x, -80, 80);
        if (cameraRotation.y > 360) {
            cameraRotation.y -= 360;
        }
        if (cameraRotation.y < 0) {
            cameraRotation.y += 360;
        }
        transform.localRotation = Quaternion.Euler(0, cameraRotation.y, 0);
        head.localRotation = Quaternion.Euler(cameraRotation.x, 0, 0);

        Vector3 input = new(game.Input.Move.x, 0, game.Input.Move.y);
        Vector3 move = transform.TransformDirection(input);
        move *= moveSpeed;
        characterController.SimpleMove(move);
    }
}
