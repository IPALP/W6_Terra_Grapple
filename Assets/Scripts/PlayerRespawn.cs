using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerRespawn : MonoBehaviour
{
   public float fallLimit = -10f;
   Vector3 startPos;
   Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
        rb.linearVelocity = Vector3.zero;
        transform.position = startPos;
    }
}
