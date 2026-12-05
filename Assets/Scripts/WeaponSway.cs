using UnityEngine;
using UnityEngine.InputSystem;
public class WeaponSway : MonoBehaviour
{
    [Header("Sway")]
    public float amount = 2f;
    public float maxAmount = 6f;
    public float tiltAmount =1f;
    public float smoothness = 8f;
    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }
    void Update()
    {
        if(Mouse.current == null) return;

        Vector2 mouse = Mouse.current.delta.ReadValue() * 0.05f;

        float pitch = Mathf.Clamp(mouse.y*amount, -maxAmount, maxAmount);
        float yaw = Mathf.Clamp(-mouse.x *amount, -maxAmount, maxAmount);
        float roll = Mathf.Clamp(-mouse.x * tiltAmount, -maxAmount, maxAmount);

        Quaternion target = startRotation * Quaternion.Euler(pitch, yaw, roll);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, smoothness * Time.deltaTime);
    }
}
