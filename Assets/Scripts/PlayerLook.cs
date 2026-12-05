using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    public Transform cam;
    public float sensitivity = 0.1f;
    float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        pitch = 0;
        cam.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if(Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * sensitivity;

        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}