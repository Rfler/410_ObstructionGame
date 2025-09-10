using UnityEngine;

public class CameraFollowX : MonoBehaviour
{
    public Transform player;   // assign the player in the inspector
    public float smoothSpeed = 5f; // how quickly camera catches up

    private float fixedY;  // camera's original Y
    private float fixedZ;  // camera's original Z

    void Start()
    {
        // Lock in the starting Y and Z so we only follow X
        fixedY = transform.position.y;
        fixedZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Target position: player's X, but fixed Y and Z
        Vector3 targetPos = new Vector3(player.position.x, fixedY, fixedZ);

        // Smoothly move camera
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
