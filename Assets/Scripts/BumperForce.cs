using UnityEngine;

public class BumperForce : MonoBehaviour
{
    public float pushForce = 6f;

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody otherRb = collision.rigidbody;

        if (otherRb != null)
        {
            Vector3 direction = collision.transform.position - transform.position;
            direction.y = 0f;
            direction.Normalize();

            otherRb.AddForce(direction * pushForce, ForceMode.Impulse);
        }
    }
}