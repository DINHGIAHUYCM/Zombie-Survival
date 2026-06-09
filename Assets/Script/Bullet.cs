using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 20f;
    public float speed = 20f;
    public float lifetime = 3f;

    [Header("Special")]
    public bool destroyOnZombieHit = true;

    [Header("Flamethrower")]
    public bool useMaxDistance = false;
    public float maxDistance = 15f;

    Vector3 startPosition;

    readonly HashSet<int> hitTargets =
        new HashSet<int>();

    void OnEnable()
    {
        startPosition =
            transform.position;

        hitTargets.Clear();

        CancelInvoke();

        Invoke(
            nameof(DisableBullet),
            lifetime
        );
    }

    public void Setup(
        float newDamage,
        float newSpeed,
        bool destroyOnHit = true
    )
    {
        damage = newDamage;
        speed = newSpeed;
        destroyOnZombieHit =
            destroyOnHit;
    }

    void Update()
    {
        transform.Translate(
            Vector3.forward *
            speed *
            Time.deltaTime,
            Space.Self
        );

        if (useMaxDistance)
        {
            float distance =
                Vector3.Distance(
                    startPosition,
                    transform.position
                );

            if (distance >= maxDistance)
            {
                SpawnImpactEffect();

                gameObject.SetActive(
                    false
                );
            }
        }
    }

    void OnTriggerEnter(
        Collider other)
    {
        ZombieHealth zombie =
            other.GetComponent<ZombieHealth>();

        if (zombie != null)
        {
            int zombieId =
                zombie.GetInstanceID();

            if (hitTargets.Contains(
                zombieId))
            {
                return;
            }

            hitTargets.Add(
                zombieId);

            zombie.TakeDamage(
                damage
            );

            // Đạn thường
            if (destroyOnZombieHit)
            {
                SpawnImpactEffect();

                gameObject.SetActive(
                    false
                );
            }

            return;
        }

        if (
            other.CompareTag(
                "Obstacle"
            )
        )
        {
            SpawnImpactEffect();

            gameObject.SetActive(
                false
            );
        }
    }

    void SpawnImpactEffect()
    {
        if (
            HitVFXPool.Instance !=
            null
        )
        {
            HitVFXPool.Instance.Spawn(
                transform.position
            );
        }
    }

    void DisableBullet()
    {
        gameObject.SetActive(
            false
        );
    }
}