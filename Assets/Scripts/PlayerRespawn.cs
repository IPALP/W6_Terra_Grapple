using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerRespawn : MonoBehaviour
{
    public float fallLimit = -10f;

    Vector3 startPos;
    Rigidbody rb;
    GrappleGun grapple;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grapple = GetComponent<GrappleGun>();
    }
    void Start()
    {
        startPos = transform.position;
    }
    void Update()
    {
        if(transform.position.y < fallLimit) Respawn();
    }
    public void Respawn()
    {
        if(grapple != null) grapple.StopGrapple();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = startPos;
    }
}