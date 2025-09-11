using UnityEngine;

public class PipeFactory : MonoBehaviour
{
    public float maxTime = 1f;
    public GameObject pipePrefab;
    public float height = 2f;
    public float pipeSpeed = 3f;
    public float leftBound = -10f;

    private float timer;
    private PipePool pool;

    private void Start()
    {
        pool = new PipePool(pipePrefab, 5, 20);
        timer = 0f;
    }

    private void Update()
    {
        // Do nothing until the first input (bird start).
        if (!BirdController.started)
        {
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
        if (timer > maxTime)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    private void SpawnPipe()
    {
        var go = pool.Get();
        go.transform.position = transform.position +
                                new Vector3(0f, Random.Range(-height, height), 0f);

        var mover = go.GetComponent<MovePipe>();
        mover.speed = pipeSpeed;
        mover.leftBound = leftBound;
        mover.ReturnToPool = pool.Release; // set callback for recycling
    }
}