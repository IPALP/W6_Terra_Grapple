using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 6f;
    public float runSpeed = 10f;
    public float jumpSpeed = 7f;
    public float groundCheckDistance = 1.1f;

    Rigidbody rb;
    Vector3 input;
    bool wantsToRun;
    bool jumpRequested;
    GrappleGun grapple;

    public bool IsGrounded{get; private set;}
    public bool IsMoving => input.sqrMagnitude > 0.1f;
    public bool IsRunning => IsMoving && wantsToRun;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grapple = GetComponent<GrappleGun>();
    }
    void Update()
    {
        var k = Keyboard.current;
        if(k == null) return;

        float x= 0f, z =0f;
        if(k.dKey.isPressed) x+= 1f;
        if(k.aKey.isPressed) x-= 1f;
        if(k.wKey.isPressed) z+=1f;
        if(k.sKey.isPressed) z-=1f;
        input = new Vector3(x,0f,z).normalized;

        wantsToRun = k.leftShiftKey.isPressed;
        if(k.spaceKey.wasPressedThisFrame) jumpRequested = true;
    }
    void FixedUpdate()
    {
        IsGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
        float speed = wantsToRun ? runSpeed : walkSpeed;
        Vector3 dir = transform.right * input.x + transform.forward * input.z;

        if(grapple != null && grapple.IsGrappling)
        {
            rb.AddForce(dir * 15f, ForceMode.Acceleration);
            jumpRequested = false;
            return;
        }
        Vector3 v= dir*speed;
        v.y = rb.linearVelocity.y;

        if(jumpRequested && IsGrounded) v.y = jumpSpeed;
        jumpRequested = false;

        rb.linearVelocity = v;

    } 
}