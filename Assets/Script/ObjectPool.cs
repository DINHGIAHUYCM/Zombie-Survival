using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance;

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }

    [Header("Pools")]
    public List<Pool> pools;

    private Dictionary<string, Queue<GameObject>> poolDict;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        poolDict = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> queue =
                new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj =
                    Instantiate(pool.prefab);

                obj.SetActive(false);

                queue.Enqueue(obj);
            }

            poolDict.Add(pool.tag, queue);
        }
    }

    public GameObject SpawnFromPool(
        string tag,
        Vector3 position,
        Quaternion rotation)
    {
        if (!poolDict.ContainsKey(tag))
        {
            Debug.LogWarning(
                "Pool not found: " + tag);

            return null;
        }

        Queue<GameObject> pool =
            poolDict[tag];

        int count = pool.Count;

        for (int i = 0; i < count; i++)
        {
            GameObject obj =
                pool.Dequeue();

            if (!obj.activeInHierarchy)
            {
                obj.transform.SetPositionAndRotation(
                    position,
                    rotation);

                obj.SetActive(true);

                pool.Enqueue(obj);

                return obj;
            }

            pool.Enqueue(obj);
        }

        return null;
    }
}