using UnityEngine;

public class OneTimeTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only respond to the player
        if (other.CompareTag("Player"))
        {
            // Option 1: Disable the collider (so it won’t trigger again)
            GetComponent<Collider2D>().enabled = false;

            // Option 2: Destroy the entire GameObject if you want it gone
            // Destroy(gameObject);
        }
    }
}
