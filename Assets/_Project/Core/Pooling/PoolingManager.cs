using System;
using System.Collections.Generic;
using UnityEngine;

public class PoolService : MonoBehaviour, IPoolingService
{
    private readonly Dictionary<int, Queue<GameObject>> _poolDictionary = new Dictionary<int, Queue<GameObject>>();

    [SerializeField] private List<PoolPrewarmConfig> objectsToPrewarm;

    private void Awake()
    {
        if (GameServiceLocator.IsAvailable<IPoolingService>())
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        GameServiceLocator.Register<IPoolingService>(this, GameServiceLocator.ServiceLifecycle.Persistent);
    }

    private void Start()
    {
        if (objectsToPrewarm == null) return;

        foreach (var item in objectsToPrewarm)
        {
            if (item != null && item.prefab != null && item.amount > 0)
            {
                Prewarm(item.prefab, item.amount);
            }
        }
    }

    private Queue<GameObject> GetOrCreateQueue(GameObject prefab)
    {
        int id = prefab.GetInstanceID();
        if (!_poolDictionary.TryGetValue(id, out var queue))
        {
            queue = new Queue<GameObject>();
            _poolDictionary.Add(id, queue);
        }
        return queue;
    }

    public void Prewarm(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;

        var queue = GetOrCreateQueue(prefab);

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);

            var member = obj.GetComponent<PoolMember>() ?? obj.AddComponent<PoolMember>();
            member.myPrefab = prefab;

            queue.Enqueue(obj);
        }
    }

    public GameObject GetFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        var queue = GetOrCreateQueue(prefab);

        GameObject obj;
        if (queue.Count > 0)
        {
            obj = queue.Dequeue();
        }
        else
        {
            obj = Instantiate(prefab);
            var member = obj.GetComponent<PoolMember>() ?? obj.AddComponent<PoolMember>();
            member.myPrefab = prefab;
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnToPool(GameObject prefab, GameObject obj)
    {
        if (obj == null) return;

        obj.SetActive(false);

        if (prefab == null) return;

        var queue = GetOrCreateQueue(prefab);
        queue.Enqueue(obj);
    }
}

[Serializable]
public class PoolPrewarmConfig
{
    public GameObject prefab;
    public int amount;
}
