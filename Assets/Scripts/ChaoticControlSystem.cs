using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class ChaoticControlSystem : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Rigidbody2D rb;
    private bool isGrounded = false;

    [Header("Slots (empty objects around player)")]
    public Transform leftSlot;
    public Transform rightSlot;
    public Transform jumpSlot;

    [Header("Key Sprites (drag prefabs or GameObjects for all 8 keys)")]
    public GameObject wSprite;
    public GameObject aSprite;
    public GameObject sSprite;
    public GameObject dSprite;
    public GameObject upSprite;
    public GameObject downSprite;
    public GameObject leftSprite;
    public GameObject rightSprite;

    private Dictionary<Key, GameObject> keyToSprite;

    private Key moveLeftKey;
    private Key moveRightKey;
    private Key jumpKey;

    private enum ControlPhase { WAD, Arrows, Chaos }
    private ControlPhase phase = ControlPhase.WAD;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        keyToSprite = new Dictionary<Key, GameObject>()
        {
            { Key.W, wSprite },
            { Key.A, aSprite },
            { Key.S, sSprite },
            { Key.D, dSprite },
            { Key.UpArrow, upSprite },
            { Key.DownArrow, downSprite },
            { Key.LeftArrow, leftSprite },
            { Key.RightArrow, rightSprite }
        };

        SetWADControls();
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SwitchToArrows"))
        {
            phase = ControlPhase.Arrows;
            SetArrowControls();
        }
        else if (collision.CompareTag("SwitchToChaos"))
        {
            phase = ControlPhase.Chaos;
            StartCoroutine(ChaosRoutine());
        }
    }

    void SetWADControls()
    {
        moveLeftKey = Key.A;
        moveRightKey = Key.D;
        jumpKey = Key.W;
        UpdateUI();
    }

    void SetArrowControls()
    {
        moveLeftKey = Key.LeftArrow;
        moveRightKey = Key.RightArrow;
        jumpKey = Key.UpArrow;
        UpdateUI();
    }

    IEnumerator ChaosRoutine()
    {
        while (phase == ControlPhase.Chaos)
        {
            AssignRandomControls();
            yield return new WaitForSeconds(5f);
        }
    }

    void AssignRandomControls()
    {
        List<Key> available = new List<Key>(keyToSprite.Keys);

        moveLeftKey = TakeRandom(available);
        moveRightKey = TakeRandom(available);
        jumpKey = TakeRandom(available);

        UpdateUI();
    }

    Key TakeRandom(List<Key> list)
    {
        int i = Random.Range(0, list.Count);
        Key chosen = list[i];
        list.RemoveAt(i);
        return chosen;
    }

    void UpdateUI()
    {
        foreach (Transform slot in new Transform[] { leftSlot, rightSlot, jumpSlot })
        {
            foreach (Transform child in slot)
                Destroy(child.gameObject);
        }

        Instantiate(keyToSprite[moveLeftKey], leftSlot.position, Quaternion.identity, leftSlot);
        Instantiate(keyToSprite[moveRightKey], rightSlot.position, Quaternion.identity, rightSlot);
        Instantiate(keyToSprite[jumpKey], jumpSlot.position, Quaternion.identity, jumpSlot);
    }
}



