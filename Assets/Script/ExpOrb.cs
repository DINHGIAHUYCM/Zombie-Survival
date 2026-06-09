using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float acceleration = 25f;

    private Transform target;
    private float currentSpeed;

    private void OnEnable()
    {
        currentSpeed = moveSpeed;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
    }

    private void Update()
    {
        if (target == null)
            return;

        currentSpeed += acceleration * Time.deltaTime;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            currentSpeed * Time.deltaTime
        );

        float distance =
            Vector3.Distance(transform.position,
                             target.position);

        if (distance < 0.5f)
        {
            Collect();
        }
    }

    private void Collect()
    {
        int exp = PlayerPrefs.GetInt("EXP", 0);
        PlayerPrefs.SetInt("EXP", exp + 1);

        PlayerHealth playerHealth =
            target.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.HealPercent(1f);
        }

        ExpPool.Instance.ReturnToPool(this);
    }
}