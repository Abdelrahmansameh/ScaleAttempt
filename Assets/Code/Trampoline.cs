using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 20f;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
         rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
        Debug.Log("Car bounced!");
    }
}
