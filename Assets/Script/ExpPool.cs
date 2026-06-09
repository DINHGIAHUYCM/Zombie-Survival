using System.Collections.Generic;
using UnityEngine;

public class ExpPool : MonoBehaviour
{
    public static ExpPool Instance;

    [SerializeField] private ExpOrb expPrefab;
    [SerializeField] private int startAmount = 50;

    private Queue<ExpOrb> pool = new Queue<ExpOrb>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < startAmount; i++)
        {
            CreateNew();
        }
    }

    private ExpOrb CreateNew()
    {
        ExpOrb orb = Instantiate(expPrefab, transform);
        orb.gameObject.SetActive(false);
        pool.Enqueue(orb);
        return orb;
    }

    public ExpOrb Spawn(Vector3 position)
    {
        if (pool.Count == 0)
        {
            CreateNew();
        }

        ExpOrb orb = pool.Dequeue();

        orb.transform.position = position;
        orb.gameObject.SetActive(true);

        return orb;
    }

    public void ReturnToPool(ExpOrb orb)
    {
        orb.gameObject.SetActive(false);
        pool.Enqueue(orb);
    }
}