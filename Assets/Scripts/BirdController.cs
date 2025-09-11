using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour
{
    public GameManager gameManager;

    [Header("Tuning")]
    [SerializeField] private float velocity = 5.5f;        // jump impulse strength
    [SerializeField] private float maxFallSpeed = -12f;    // vertical speed clamp
    [SerializeField] private bool tiltWithVelocity = true; // rotate sprite based on velocity

    private Rigidbody2D rb;
    public static bool started = false;                    // global "run started" flag (used by spawner)
    public static Transform Bird;                          // quick access to the bird transform

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;              // until first click don't move
        started = false;                   // reset on scene load/restart
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        Bird = transform;
    }

    private void Update()
    {
        // Input: space, mouse click, or touch.
        bool pressed =
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetMouseButtonDown(0) ||
            (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

        if (pressed)
        {
            if (!started)
            {
                rb.simulated = true;
                started = true; // unblocks pipe spawning
            }

            // "Flap": cancel downward speed and apply an upward impulse.
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * velocity, ForceMode2D.Impulse);
        }

        if (tiltWithVelocity)
        {
            float angle = Mathf.Clamp(rb.linearVelocity.y * 5f, -60f, 35f);
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    private void FixedUpdate()
    {
        // Hard-limit the fall speed for nicer feel.
        if (rb.simulated && rb.linearVelocity.y < maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Any collision means game over in this simple clone.
        gameManager.GameOver();
    }
}