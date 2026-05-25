using UnityEngine;

public class Bumper : MonoBehaviour
{
    public float bounceForce = 300f;
    public float radius = 2f;

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        if (rb != null)
        {
            rb.AddExplosionForce(bounceForce, transform.position, radius);
        }
    }
}