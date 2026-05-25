using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public Vector3 beltDirection = Vector3.right;
    public float beltForce = 40f;

    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;
        if (rb != null)
        {
            rb.AddForce(beltDirection.normalized * beltForce, ForceMode.Force);
        }
    }
}