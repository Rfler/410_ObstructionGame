using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ProximityFadeSprite : MonoBehaviour
{
    public Transform player;        // assign player in Inspector
    public float maxDistance = 5f;  // fully visible at this distance
    public float minDistance = 1f;  // start fading when closer than this
    public bool fadeToBlack = false; // if true, fade to black instead of transparent

    private SpriteRenderer sr;
    private Color baseColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(player.position, transform.position);

        // Convert distance to a value between 0 and 1
        float t = Mathf.InverseLerp(maxDistance, minDistance, distance);

        if (fadeToBlack)
        {
            // Lerp from background color (white or whatever your sprite starts as) to black
            sr.color = Color.Lerp(baseColor, Color.black, t);
        }
        else
        {
            // Fade alpha (transparency)
            Color c = baseColor;
            c.a = Mathf.Lerp(0f, 1f, t);
            sr.color = c;
        }
    }
}
