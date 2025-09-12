using UnityEngine;

public class PlayerRespawn1 : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Vector3 respawnPoint;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position; // starting point
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If player touches spikes (trigger)
        if (other.CompareTag("Spikes"))
        {
            Respawn();
        }

        // If player touches a checkpoint
        Checkpoint cp = other.GetComponent<Checkpoint>();
        if (cp != null)
        {
            respawnPoint = other.transform.position;
            Debug.Log("Activated checkpoint ID: " + cp.checkpointID);
        }
    }

    private void Respawn()
    {
        // Move player back to last respawn point
        transform.position = respawnPoint;

        // Reset velocity so the player stops moving
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}
