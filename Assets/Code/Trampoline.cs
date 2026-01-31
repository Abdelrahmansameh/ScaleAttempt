using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 20f;

    private void OnTriggerEnter(Collider other)
    {
        // Check for CharacterController (player)
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            // Access the player's velocity field using reflection since it's private
            var velocityField = typeof(PlayerController).GetField("velocity", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (velocityField != null)
            {
                Vector3 v = (Vector3)velocityField.GetValue(player);
                v.y = bounceForce;
                velocityField.SetValue(player, v);
                Debug.Log("Player bounced!");
            }
            return;
        }

        // Check for Rigidbody (other objects)
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;
        Vector3 vel = rb.linearVelocity;
        vel.y = 0f;
        rb.linearVelocity = vel;
        rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
        Debug.Log("Object bounced!");
    }
}
