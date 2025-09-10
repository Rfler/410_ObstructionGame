using UnityEngine;

public class VerticalBouncer : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistance = 2f; // How far up it moves
    public float moveSpeed = 2f;    // How fast it moves

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingUp = true;

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + new Vector3(0, moveDistance, 0);
    }

    void Update()
    {
        if (movingUp)
        {
            // Move towards the target position
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                movingUp = false; // reached top, go back
        }
        else
        {
            // Move back to start
            transform.position = Vector3.MoveTowards(transform.position, startPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, startPosition) < 0.01f)
                movingUp = true; // back at start, go up again
        }
    }
}
