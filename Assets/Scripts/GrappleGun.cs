using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class GrappleGun : MonoBehaviour
{
    public Transform cam;
    public Transform gunTip;
    public LineRenderer rope;
    public LayerMask grappleMask;
    public float maxDistance = 40f;

    public float pullAcceleration = 40f;
    public float maxPullSpeed = 20f;
    public float stopDistance = 2f;

    Vector3 grapplePoint;
    bool isGrappling;
    Rigidbody rb;

    public bool IsGrappling => isGrappling;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        rope.positionCount = 0;
        rope.startWidth = 0.05f;
        rope.endWidth = 0.05f;
    }
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
            StartGrapple();
        if(Mouse.current.leftButton.wasReleasedThisFrame)
            StopGrapple();
    }
    void FixedUpdate()
    {
        if(!isGrappling) return;

        Vector3 toPoint = grapplePoint - transform.position;
        if(toPoint.magnitude < stopDistance) return;

        rb.AddForce(toPoint.normalized * pullAcceleration, ForceMode.Acceleration);
        if(rb.linearVelocity.magnitude > maxPullSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxPullSpeed;
        }
    }
    void LateUpdate()
    {
        DrawRope();
    }
    void StartGrapple()
    {
        if(Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, maxDistance, grappleMask))
        {
            grapplePoint = hit.point;
            isGrappling = true;
            rope.positionCount = 2;

        }
    }
    public void StopGrapple()
    {
        isGrappling = false;
        rope.positionCount = 0;
    }
    void DrawRope()
    {
        if(!isGrappling) return;
        rope.SetPosition(0, gunTip.position);
        rope.SetPosition(1, grapplePoint);
    }
}
