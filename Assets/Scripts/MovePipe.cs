using UnityEngine;

public class MovePipe : MonoBehaviour
{
    public float speed;
    public float leftBound = -10f;

    private bool checkedPass = false; // ensure we check at most once per pipe
    private GameManager gm;

    public System.Action<GameObject> ReturnToPool;

    private void Start()
    {
        gm = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        // Constant leftward motion.
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Recycle when far left.
        if (transform.position.x < leftBound)
        {
            ReturnToPool?.Invoke(gameObject);
            ReturnToPool = null;
        }

        // One-time check when passing the bird's X.
        if (!checkedPass && BirdController.started && BirdController.Bird)
        {
            float bx = BirdController.Bird.position.x;
            if (transform.position.x <= bx) // pipe just passed the bird
            {
                checkedPass = true;

                var cam = Camera.main;
                if (cam)
                {
                    float topY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y;
                    float botY = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y;

                    var sr = BirdController.Bird.GetComponent<SpriteRenderer>();
                    float halfH = sr ? sr.bounds.extents.y : 0f;

                    float y = BirdController.Bird.position.y;
                    bool inside = (y + halfH <= topY) && (y - halfH >= botY);

                    if (!inside && gm) gm.GameOver();
                }
            }
        }
    }

    private void OnDisable()
    {
        // clear the callback when object is disabled by the pool.
        ReturnToPool = null;
    }
}