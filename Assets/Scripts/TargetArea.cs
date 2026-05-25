using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public int points = 100;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            GameManager.Instance.AddScore(points);
            Destroy(other.gameObject);
        }
    }
}