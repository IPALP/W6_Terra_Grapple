using UnityEngine;

public class HeadBob : MonoBehaviour
{
   public PlayerMovement player;
   public float walkBobSpeed =12f;
   public float runBobSpeed = 16f;
   public float bobAmount = 0.05f;
   public float smoothing = 10f;

   Vector3 startPos;
   float timer;

   void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        if(player.IsMoving && player.IsGrounded)
        {
            timer += Time.deltaTime * (player.IsRunning ? runBobSpeed : walkBobSpeed);
            Vector3 target = startPos + new Vector3( Mathf.Cos(timer / 2f) * bobAmount * 0.5f, Mathf.Sin(timer) * bobAmount, 0f);
            transform.localPosition = Vector3.Lerp(transform.localPosition, target,Time.deltaTime * smoothing);
        }
        else
        {
            timer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, startPos, Time.deltaTime * smoothing);
    
        }
    }
}
