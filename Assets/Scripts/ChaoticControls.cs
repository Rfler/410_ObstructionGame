using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class ChaoticControls : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Rigidbody2D rb;
    private bool isGrounded = false;

    [Header("Key Sprites (Drag All 8)")]
    public GameObject wSprite;
    public GameObject aSprite;
    public GameObject sSprite;
    public GameObject dSprite;
    public GameObject upSprite;
    public GameObject leftSprite;
    public GameObject rightSprite;
    public GameObject downSprite;

    private Dictionary<Key, GameObject> keyToSprite;

    // Current bindings
    private Key moveLeftKey;
    private Key moveRightKey;
    private Key jumpKey;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Map keys to sprites
        keyToSprite = new Dictionary<Key, GameObject>()
        {
            { Key.W, wSprite },
            { Key.A, aSprite },
            { Key.S, sSprite },
            { Key.D, dSprite },
            { Key.UpArrow, upSprite },
            { Key.LeftArrow, leftSprite },
            { Key.RightArrow, rightSprite },
            { Key.DownArrow, downSprite }
        };

        StartCoroutine(ChangeControlsRoutine());
    }

    void Update()
    {
        float moveInput = 0f;

        if (Keyboard.current[moveLeftKey].isPressed) moveInput = -1f;
        if (Keyboard.current[moveRightKey].isPressed) moveInput = 1f;

        if (Keyboard.current[jumpKey].wasPressedThisFrame && isGrounded)
            Jump();

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        isGrounded = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
            isGrounded = true;
    }

    IEnumerator ChangeControlsRoutine()
    {
        while (true)
        {
            AssignRandomControls();
            yield return new WaitForSeconds(5f); // change interval
        }
    }

    void AssignRandomControls()
    {
        // Turn off all sprites first
        foreach (var kvp in keyToSprite)
            kvp.Value.SetActive(false);

        List<Key> availableKeys = new List<Key>(keyToSprite.Keys);

        moveLeftKey = availableKeys[Random.Range(0, availableKeys.Count)];
        availableKeys.Remove(moveLeftKey);

        moveRightKey = availableKeys[Random.Range(0, availableKeys.Count)];
        availableKeys.Remove(moveRightKey);

        jumpKey = availableKeys[Random.Range(0, availableKeys.Count)];

        // Turn on chosen key sprites
        keyToSprite[moveLeftKey].SetActive(true);
        keyToSprite[moveRightKey].SetActive(true);
        keyToSprite[jumpKey].SetActive(true);

        Debug.Log($"New Controls → Left: {moveLeftKey}, Right: {moveRightKey}, Jump: {jumpKey}");
    }
}
