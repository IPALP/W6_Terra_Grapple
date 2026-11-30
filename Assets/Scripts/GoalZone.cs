using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public GameTimer timer;

    void OnTriggerEnter(Collider other)
    {
       
        if (other.GetComponentInParent<PlayerMovement>() == null) return;
        timer.Finish();
    }
}