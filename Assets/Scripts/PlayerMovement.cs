using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 6f;
    public float runSpeed = 10f;
    public float jumpSpeed = 7f;
    public float groundCheckDistance = 1.1f;
    public float airControl = 10f;

    Rigidbody rb;
    Vector3 input;
    bool wantsToRun;
    bool jumpRequested;
    GrappleGun grapple;

    public bool IsGrounded {get; private set;}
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
        
        float x= 0f, z= 0f;
        if(k.dKey.isPressed) x+=1f;
        if(k.aKey.isPressed) x-=1f;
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
            rb.AddForce(dir*15f, ForceMode.Acceleration);
            jumpRequested = false;
            return;
        }
        if(IsGrounded)
        {
            Vector3 v = dir*speed;
            v.y = rb.linearVelocity.y;
            if(jumpRequested) v.y = jumpSpeed;
            rb.linearVelocity = v;
        }
        else
        {
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            float speedInDir = Vector3.Dot(flatVel, dir);
            if(speedInDir < runSpeed)
                rb.AddForce(dir * airControl, ForceMode.Acceleration);
        }
        jumpRequested = false;
    }
}