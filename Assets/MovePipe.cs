using UnityEngine;

public class MovePipe : MonoBehaviour
{
    
    public float speed;
    public float leftBound = -10f;
    
    
    public System.Action<GameObject> ReturnToPool;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update () 
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x < leftBound)
        {
            ReturnToPool?.Invoke(gameObject);
            ReturnToPool = null;
        }
    }
    
    void OnDisable()
    {
        ReturnToPool = null;
    }
}
