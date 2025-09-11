using UnityEngine;

public class AddScore : MonoBehaviour
{
    private bool counted;

    private void OnEnable()
    {
        counted = false; // reset on reuse (pool)
    }

    private void Start() { }
    private void Update() { }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (counted) return; // already scored for this gate
        if (!other.TryGetComponent<BirdController>(out _)) return; // only the bird counts

        counted = true;
        Score.score++;
    }
}
