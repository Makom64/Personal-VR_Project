using UnityEngine;

public class BallReturner : MonoBehaviour
{
    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Balls"))
        {
            BowlingManager.Instance.ResetBallPosition(col.gameObject);
        }
    }
}
