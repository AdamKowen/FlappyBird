using UnityEngine;
using UnityEngine.Pool;

public class PipePool
{
    private ObjectPool<GameObject> _pool;

    public PipePool(GameObject prefab, int defaultSize = 5, int maxSize = 20)
    {
        _pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                var obj = Object.Instantiate(prefab);
                obj.SetActive(false); // pooled objects start disabled
                return obj;
            },
            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: Object.Destroy,
            defaultCapacity: defaultSize,
            maxSize: maxSize
        );

        // Prepopulate to avoid spikes on first spawns.
        var tmp = new GameObject[defaultSize];
        for (int i = 0; i < defaultSize; i++) tmp[i] = _pool.Get();
        for (int i = 0; i < defaultSize; i++) _pool.Release(tmp[i]);
    }

    public GameObject Get() => _pool.Get();
    public void Release(GameObject obj) => _pool.Release(obj);
}