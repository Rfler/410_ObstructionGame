using UnityEngine;

public class HorizontalBouncer : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistance = 2f; // How far right it moves
    public float moveSpeed = 2f;    // How fast it moves

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingRight = true;

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + new Vector3(moveDistance, 0, 0);
    }

    void Update()
    {
        if (movingRight)
        {
            // Move towards the target position
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                movingRight = false; // reached end, go back
        }
        else
        {
            // Move back to start
            transform.position = Vector3.MoveTowards(transform.position, startPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, startPosition) < 0.01f)
                movingRight = true; // back at start, go right again
        }
    }
}
