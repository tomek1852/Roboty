using UnityEngine;

public class VacuumPlayerController : MonoBehaviour
{
    public Rigidbody rb;

    public float moveForce = 25f;
    public float turnTorque = 8f;
    public float maxSpeed = 6f;

    public KeyCode forwardKey;
    public KeyCode backwardKey;
    public KeyCode leftKey;
    public KeyCode rightKey;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveInput = 0f;
        float turnInput = 0f;

        if (Input.GetKey(forwardKey)) moveInput += 1f;
        if (Input.GetKey(backwardKey)) moveInput -= 1f;
        if (Input.GetKey(leftKey)) turnInput -= 1f;
        if (Input.GetKey(rightKey)) turnInput += 1f;

        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(transform.forward * moveInput * moveForce);
        }

        rb.AddTorque(Vector3.up * turnInput * turnTorque);

        rb.angularVelocity = new Vector3(0f, rb.angularVelocity.y, 0f);
    }
}