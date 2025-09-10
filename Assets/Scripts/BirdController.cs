using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour
{
    public GameManager gameManager;
    
    
    [Header("Tuning")]
    [SerializeField] private float velocity = 5.5f;   // how strong the jump
    [SerializeField] private float maxFallSpeed = -12f;  // max falling speed
    [SerializeField] private bool tiltWithVelocity = true;

    private Rigidbody2D rb;
    public static bool started = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false; //until first click dont move
		started = false;  
		rb.linearVelocity = Vector2.zero;
		transform.rotation = Quaternion.identity;
    }

    private void Update()
    {
        // mouse or space
        bool pressed = Input.GetKeyDown(KeyCode.Space) ||
                       Input.GetMouseButtonDown(0) ||
                       (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

        if (pressed)
        {
            if (!started)
            {
                rb.simulated = true; 
                started = true;    
            }

           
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
        if (rb.simulated && rb.linearVelocity.y < maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameManager.GameOver();
    }
}