using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HitVFXPool : MonoBehaviour
{
    public static HitVFXPool Instance;

    public GameObject hitPrefab;
    public int poolSize = 20;
    public float disableTime = 1f;

    private List<GameObject> pool =
        new List<GameObject>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj =
                Instantiate(hitPrefab, transform);

            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public void Spawn(Vector3 pos)
    {
        GameObject obj = GetFreeObject();

        obj.transform.position = pos;
        obj.transform.rotation = Quaternion.identity;

        obj.SetActive(true);

        StartCoroutine(
            DisableAfterTime(obj)
        );
    }

    GameObject GetFreeObject()
    {
        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
                return obj;
        }

        GameObject newObj =
            Instantiate(hitPrefab, transform);

        newObj.SetActive(false);

        pool.Add(newObj);

        return newObj;
    }

    IEnumerator DisableAfterTime(GameObject obj)
    {
        yield return new WaitForSeconds(disableTime);

        obj.SetActive(false);
    }
}