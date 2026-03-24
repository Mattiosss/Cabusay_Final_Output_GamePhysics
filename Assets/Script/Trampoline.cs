using UnityEngine;

public class Trampoline : MonoBehaviour
{
    // Adjust the bounce force in the Unity Inspector
    public float bounceForce = 10f;

    private void OnCollisionEnter(Collision other)
    {
        // Check if the colliding object has the "Player" tag
        if (other.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRigidbody = other.gameObject.GetComponent<Rigidbody>();

            if (playerRigidbody != null)
            {
                // Reset ONLY the Y velocity so bounce is consistent
                Vector3 velocity = playerRigidbody.linearVelocity;
                velocity.y = 0f;
                playerRigidbody.linearVelocity = velocity;

                // Apply upward force
                playerRigidbody.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);
            }
        }
    }
}